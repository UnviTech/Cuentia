using Cuentia.Shared;
using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace Cuentia.Web.Components;

/// <summary>
/// Apunta un pago que salda una deuda de grupo o, si el pago ya lo apuntó la otra persona, confirma en qué cuenta tuya se nota.
/// </summary>
public partial class SettleForm
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private Composer Composer { get; set; } = null!;

    [Parameter, EditorRequired] public int GroupID { get; set; }
    /// <summary>
    /// Nombre de la persona a la que pagas o que te paga.
    /// </summary>
    [Parameter, EditorRequired] public string Partner { get; set; } = "";

    [Parameter, EditorRequired] public int CurrencyID { get; set; }
    /// <summary>
    /// Pago propuesto. No hace falta al confirmar.
    /// </summary>
    [Parameter] public SuggestedPayment? Payment { get; set; }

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
    private string place = "distancia";
    private bool busy, reading;
    private byte[]? receipt;
    private string? error;

    private bool IPay => (Pending?.PayerID ?? Payment!.PayerID) == Session.User!.ID;

    // @bind no convierte el valor de un <select> en bool
    private bool InPerson => place == "persona";

    private string Preview => $"data:image/jpeg;base64,{Convert.ToBase64String(receipt!)}";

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
            amount = Labels.Editable(Payment!.Amount);
    }

    /// <summary>
    /// El navegador reduce la imagen y la vuelve a guardar como JPEG: pesa menos y pierde datos ocultos, como dónde se hizo la foto.
    /// </summary>
    private async Task Attach(InputFileChangeEventArgs e)
    {
        error = null;
        receipt = null;
        if (e.FileCount == 0)
            return;

        reading = true;
        try
        {
            if (!await IsImage(e.File))
            {
                error = Texts.ReceiptInvalid;
                reading = false;
                return;
            }

            // si la imagen está dañada, el navegador no responde nunca
            var image = await e.File.RequestImageFileAsync("image/jpeg", 2000, 2000).AsTask().WaitAsync(TimeSpan.FromSeconds(15));
            using var content = new MemoryStream();
            await using var stream = image.OpenReadStream(ReceiptImage.MaxBytes);
            await stream.CopyToAsync(content);
            receipt = ReceiptImage.ContentTypeOf(content.ToArray()) is null ? null : content.ToArray();
            if (receipt is null)
                error = Texts.ReceiptInvalid;
        }
        catch (Exception ex) when (ex is TimeoutException or JSException or InvalidOperationException)
        {
            error = Texts.ReceiptInvalid;
        }
        catch (IOException)
        {
            error = Texts.ReceiptTooLarge;
        }
        reading = false;
    }

    private static async Task<bool> IsImage(IBrowserFile file)
    {
        var start = new byte[12];
        await using var stream = file.OpenReadStream(file.Size);
        var read = await stream.ReadAtLeastAsync(start, start.Length, throwOnEndOfStream: false);
        return ReceiptImage.ContentTypeOf(start.AsSpan(0, read)) is not null;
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

        if (Pending is null && !InPerson && receipt is null)
        {
            error = Texts.ReceiptRequired;
            return;
        }

        busy = true;
        try
        {
            if (Pending is null)
                await Api.Post<SettlementReadDto>($"expenses-groups/{GroupID}/settlements", new SettlementCreateDto
                {
                    PayerID = Payment!.PayerID,
                    PayeeID = Payment.PayeeID,
                    Amount = value,
                    CurrencyID = CurrencyID,
                    MovementDate = date,
                    AccountID = accountID,
                    PaymentMethodID = methodID,
                    InPerson = InPerson,
                    Receipt = receipt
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
