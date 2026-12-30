using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Salda una deuda de grupo o, si el pago ya lo apuntó la otra persona, confirma en qué cuenta tuya se nota.
/// </summary>
public partial class SettleForm
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private Composer Composer { get; set; } = null!;

    [Parameter, EditorRequired] public int GroupID { get; set; }
    [Parameter, EditorRequired] public int PartnerID { get; set; }
    [Parameter, EditorRequired] public string Partner { get; set; } = "";

    /// <summary>
    /// Deuda que se salda. No hace falta al confirmar.
    /// </summary>
    [Parameter] public GroupBalance? Balance { get; set; }

    /// <summary>
    /// Pago que apuntó la otra persona. Sin él se apunta uno nuevo.
    /// </summary>
    [Parameter] public SettlementReadDto? Pending { get; set; }

    [Parameter] public EventCallback OnSaved { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private List<AccountReadDto> accounts = [];
    private string amount = "";
    private DateTime date = DateTime.Today;
    private int accountID, methodID;
    private bool busy;
    private string? error;

    private int CurrencyID => Pending?.CurrencyID ?? Balance!.CurrencyID;
    private bool IPay => Pending is null ? Balance!.Owed < 0 : Pending.PayerID == Session.User!.ID;

    private string Explanation => (IPay, Pending) switch
    {
        (true, null) => string.Format(Texts.WillSubtractPartnerConfirms, Partner),
        (false, null) => string.Format(Texts.WillAddPartnerConfirms, Partner),
        (true, _) => Texts.WillSubtract,
        _ => Texts.WillAdd
    };

    protected override void OnInitialized()
    {
        // el saldo de una cuenta solo admite su moneda
        accounts = Store.Accounts.FindAll(x => x.CurrencyID == CurrencyID);
        accountID = accounts.FirstOrDefault()?.ID ?? 0;
        methodID = (Store.PaymentMethods.Find(x => x.MethodType == "BankTransfer") ?? Store.PaymentMethods[0]).ID;
        if (Pending is null)
            amount = Labels.Editable(Math.Abs(Balance!.Owed));
    }

    private async Task Submit()
    {
        error = null;
        var value = 0m;
        if (Pending is null && (!Labels.TryParseMoney(amount, out value) || value <= 0))
        {
            error = Texts.AmountInvalid;
            return;
        }

        busy = true;
        try
        {
            if (Pending is null)
                await Api.Post<SettlementReadDto>($"expenses-groups/{GroupID}/settlements", new SettlementCreateDto
                {
                    PayerID = IPay ? Session.User!.ID : PartnerID,
                    Amount = value,
                    CurrencyID = CurrencyID,
                    MovementDate = date,
                    AccountID = accountID,
                    PaymentMethodID = methodID
                });
            else
                await Api.Post<SettlementReadDto>($"expenses-groups/{GroupID}/settlements/{Pending.ID}/confirm", new SettlementConfirmDto { AccountID = accountID, PaymentMethodID = methodID });

            await OnSaved.InvokeAsync();
            await Composer.NotifySaved();
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }
}
