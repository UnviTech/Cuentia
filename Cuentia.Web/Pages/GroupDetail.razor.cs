using Cuentia.Shared;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class GroupDetail : IDisposable
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private Composer Composer { get; set; } = null!;
    [Inject] private NavigationManager Nav { get; set; } = null!;

    [Parameter] public int ID { get; set; }

    private ExpensesGroupReadWithRelationsDto? group;
    private List<GroupBalance> balances = [];
    private List<GroupMemberReadDto> others = [];
    private string name = "", email = "";
    private bool inviting;
    private string? inviteError;
    private bool renaming;
    private (int CurrencyID, SuggestedPayment Payment)? settling;
    private int confirming;
    private string? error;

    private int Me => Session.User!.ID;

    /// <summary>
    /// Entre dos basta con un nombre y un importe. Con más personas, o con el saldo de alguien que ya se fue, hace falta el detalle.
    /// </summary>
    private bool IsPair => others.Count == 1 && group!.Members.Count(x => x.Status != GroupMemberStatus.Invited) == 2;

    private IEnumerable<(DateTime Date, ReadDtoBase Item)> Timeline => group!.Expenses.Concat<MovementReadDto>(group.Transfers)
        .Select(x => (x.MovementDate, (ReadDtoBase)x))
        .Concat(group.Settlements.Select(x => (x.MovementDate, (ReadDtoBase)x)))
        .OrderByDescending(x => x.Item1.Date).ThenByDescending(x => x.Item2.CreatedAt);

    protected override void OnInitialized() => Composer.Saved += Refresh;

    protected override Task OnParametersSetAsync() => Load();

    private async Task Load()
    {
        try
        {
            group = await Api.Get<ExpensesGroupReadWithRelationsDto>($"expenses-groups/{ID}/relations");
            others = GroupBalance.OthersOf(group, Me);
            balances = GroupBalance.Of(group, Me);
            // el formulario de apuntar reparte entre quienes están en Store
            if (Store.Groups.Find(x => x.ID == ID) is { } known)
                known.Members = group.Members;
            error = null;
        }
        catch (ApiException)
        {
            error = Texts.GroupUnavailableDetail;
        }
    }

    /// <summary>
    /// Solo se explica si no va a partes iguales entre todos, que es lo habitual.
    /// </summary>
    private string? SplitText(MovementReadDto x)
    {
        if (x is not ExpenseReadDto expense)
            return null;

        var shares = expense.Shares.Where(s => s.Amount > 0).OrderBy(s => s.UserID != Me).ToDictionary(s => s.UserID, s => s.Amount);
        if (shares.Count == 1 || !ExpenseSplit.IsEqual(shares, x.UserID))
            return string.Join(", ", shares.Select(s => string.Format(Texts.MemberPuts, NameOf(s.Key), Store.Money(s.Value, x.CurrencyID))));

        var active = group!.Members.Where(m => m.Status == GroupMemberStatus.Active).Select(m => m.UserID);
        return active.Except(shares.Keys).Any() ? string.Format(Texts.SharedBetween, string.Join(", ", shares.Keys.Select(NameOf))) : null;
    }

    private string NameOf(int userID) => userID == Me ? Texts.You : GroupBalance.NameOf(group!, userID);

    private bool IsActive(int userID) => userID == Me || others.Exists(x => x.UserID == userID);

    private string PaymentText(SuggestedPayment x)
        => x.PayerID == Me ? string.Format(Texts.YouPayPerson, NameOf(x.PayeeID))
            : x.PayeeID == Me ? string.Format(Texts.PersonPaysYou, NameOf(x.PayerID))
            : string.Format(Texts.PersonPaysPerson, NameOf(x.PayerID), NameOf(x.PayeeID));

    private string SettledText(SettlementReadDto x)
        => x.PayerID == Me ? string.Format(Texts.YouSettledWith, NameOf(x.PayeeID))
            : x.PayeeID == Me ? string.Format(Texts.PartnerSettledWithYou, NameOf(x.PayerID))
            : string.Format(Texts.PersonSettledWithPerson, NameOf(x.PayerID), NameOf(x.PayeeID));

    /// <summary>
    /// La deuda ya ha bajado, pero falta la cuenta de una de las dos personas.
    /// </summary>
    private string? WaitingText(SettlementReadDto x)
    {
        if (x.PayerConfirmed && x.PayeeConfirmed)
            return null;

        var missing = x.PayerConfirmed ? x.PayeeID : x.PayerID;
        return missing == Me ? Texts.WaitingForYou : string.Format(Texts.WaitingForPartner, NameOf(missing));
    }

    private void CloseSettle() => (settling, confirming) = (null, 0);

    private async Task Undo(SettlementReadDto x)
    {
        try
        {
            await Api.Delete($"expenses-groups/{ID}/settlements/{x.ID}");
            await Composer.NotifySaved();
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
    }

    private async Task Refresh()
    {
        await Load();
        StateHasChanged();
    }

    private async Task Rename()
    {
        error = null;
        try
        {
            // la descripción nace igual que el nombre; si es otra, se respeta
            var description = group!.Description == group.Name ? name : null;
            await Api.Patch<ExpensesGroupReadDto>($"expenses-groups/{ID}", new ExpensesGroupUpdateDto { Name = name, Description = description });
            await Store.LoadGroups();
            group.Name = name;
            group.Description = description ?? group.Description;
            renaming = false;
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
    }

    private async Task Invite()
    {
        inviting = true;
        inviteError = null;
        try
        {
            await Api.Post<GroupMemberReadDto>($"expenses-groups/{ID}/members", new GroupInviteDto { Email = email.Trim() });
            email = "";
            await Load();
        }
        catch (ApiException ex)
        {
            inviteError = ex.Message;
        }
        inviting = false;
    }

    private async Task Withdraw(GroupMemberReadDto x)
    {
        inviteError = null;
        try
        {
            await Api.Delete($"expenses-groups/{ID}/members/{x.UserID}");
            await Load();
        }
        catch (ApiException ex)
        {
            inviteError = ex.Message;
        }
    }

    private async Task Leave()
    {
        try
        {
            await Api.Delete($"expenses-groups/{ID}/members/{Me}");
            await Store.LoadGroups();
            Nav.NavigateTo("grupos");
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
    }

    private async Task Remove()
    {
        try
        {
            await Api.Delete($"expenses-groups/{ID}");
            await Store.LoadGroups();
            Nav.NavigateTo("grupos");
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
    }

    public void Dispose() => Composer.Saved -= Refresh;
}
