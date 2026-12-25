using Cuentia.Shared.DTOs.Account;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

public partial class AccountForm
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;

    [Parameter] public AccountReadDto? Editing { get; set; }
    [Parameter] public EventCallback OnSaved { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private readonly AccountCreateDto dto = new() { AccountName = "", IBAN = "", Provider = "" };
    private string amount = "";
    private bool busy;
    private string? error;

    protected override void OnInitialized()
    {
        dto.CurrencyID = (Store.Currencies.Find(x => x.CodeISO == "EUR") ?? Store.Currencies[0]).ID;
        if (Editing is null)
            return;

        (dto.AccountName, dto.IBAN, dto.Provider, dto.CurrencyID) = (Editing.AccountName, Labels.Iban(Editing.IBAN), Editing.Provider, Editing.CurrencyID);
        amount = Labels.Editable(Editing.Amount);
    }

    private async Task Submit()
    {
        if (!Labels.TryParseMoney(amount, out var value) || (value < 0 && value != Editing?.Amount))
        {
            error = "Escribe el saldo con números, por ejemplo 1.250,00. No puede ser negativo.";
            return;
        }

        busy = true;
        error = null;
        try
        {
            // sin espacios: así la API detecta el mismo IBAN aunque se escriba de otra forma
            var iban = dto.IBAN.Replace(" ", "").ToUpperInvariant();
            if (Editing is null)
            {
                await Api.Post<AccountReadDto>("accounts", new AccountCreateDto { AccountName = dto.AccountName, IBAN = iban, Provider = dto.Provider, CurrencyID = dto.CurrencyID, Amount = value });
            }
            else
            {
                await Api.Patch<AccountReadDto>($"accounts/{Editing.ID}", new AccountUpdateDto
                {
                    AccountName = dto.AccountName,
                    IBAN = iban,
                    Provider = dto.Provider,
                    CurrencyID = dto.CurrencyID,
                    // si no cambia no se envía: no pisa un gasto que se apunte mientras tanto
                    Amount = value == Editing.Amount ? null : value
                });
            }
            await Store.LoadAccounts();
            await OnSaved.InvokeAsync();
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }
}
