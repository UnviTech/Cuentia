using Cuentia.Shared;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.ExpensesGroup;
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
    private string partner = "", name = "";
    private bool renaming;
    private string? error;

    private int Me => Session.User!.ID;

    private IEnumerable<MovementReadDto> Timeline => group!.Expenses.Concat<MovementReadDto>(group.Transfers)
        .OrderByDescending(x => x.MovementDate.Date).ThenByDescending(x => x.CreatedAt);

    protected override void OnInitialized() => Composer.Saved += Refresh;

    protected override Task OnParametersSetAsync() => Load();

    private async Task Load()
    {
        try
        {
            group = await Api.Get<ExpensesGroupReadWithRelationsDto>($"expenses-groups/{ID}/relations");
            partner = GroupBalance.PartnerOf(group, Me);
            balances = GroupBalance.Of(group, Me);
            error = null;
        }
        catch (ApiException)
        {
            error = "Puede que se haya eliminado o que no participes en él.";
        }
    }

    /// <summary>
    /// Solo se explica si no va a medias, que es lo habitual.
    /// </summary>
    private string? SplitText(MovementReadDto x)
    {
        if (x is not ExpenseReadDto { PartnerShare: { } share } || share == ExpenseSplit.Half(x.Amount))
            return null;

        var part = Store.Money(share, x.CurrencyID);
        return x.UserID == Me ? $"{partner} pone {part}" : $"Tú pones {part}";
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
