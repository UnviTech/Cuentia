using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.Transfer;
using Cuentia.Shared.Enums;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

public partial class MovementForm
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;

    [Parameter] public MovementReadDto? Editing { get; set; }
    [Parameter] public int? GroupID { get; set; }

    /// <summary>
    /// Recibe la frase que confirma lo que se ha hecho.
    /// </summary>
    [Parameter] public EventCallback<string> OnDone { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private static readonly (string Value, string Text)[] Kinds = [("gasto", "Gasté"), ("recibo", "Recibí"), ("envio", "Envié")];

    private ElementReference amountInput;
    private string kind = "gasto", amount = "", description = "", person = "";
    private DateTime date = DateTime.Today;
    private int methodID, accountID, categoryID, groupID;
    private bool busy;
    private string? error;

    private AccountReadDto Account => Store.Accounts.First(x => x.ID == accountID);
    private string Symbol => Store.CurrencyOf(Account.CurrencyID)?.Symbol ?? "";
    private string Path => Editing is TransferReadDto ? $"transfers/{Editing.ID}" : $"expenses/{Editing!.ID}";

    protected override void OnInitialized()
    {
        accountID = Store.Accounts[0].ID;
        categoryID = Store.Categories[0].ID;
        groupID = GroupID ?? 0;
        ChooseKind("gasto");

        if (Editing is null)
            return;

        date = Editing.MovementDate.Date;
        amount = Labels.Editable(Editing.Amount);
        description = Editing.Description;
        accountID = Editing.AccountID;
        categoryID = Editing.CategoryID;
        groupID = Editing.ExpensesGroupID ?? 0;

        if (Editing is TransferReadDto transfer)
        {
            kind = transfer.Direction == TransferDirection.Incoming ? "recibo" : "envio";
            person = kind == "recibo" ? transfer.Sender : transfer.Addressee;
        }
        methodID = Editing.PaymentMethodID;
    }

    /// <summary>
    /// Propone tarjeta para los gastos y transferencia bancaria para lo que se envía o recibe.
    /// </summary>
    private void ChooseKind(string value)
    {
        kind = value;
        var type = kind == "gasto" ? "Card" : "BankTransfer";
        methodID = (Store.PaymentMethods.Find(x => x.MethodType == type) ?? Store.PaymentMethods[0]).ID;
    }

    private async Task Submit()
    {
        error = null;
        if (!Labels.TryParseMoney(amount, out var value) || value <= 0)
        {
            error = "Escribe un importe mayor que cero, por ejemplo 24,50.";
            await amountInput.FocusAsync();
            return;
        }

        await Run(async () =>
        {
            var saved = await Save(value);
            return $"{(Editing is null ? "Apuntado" : "Guardado")}: {Store.Money(saved.Amount, saved.CurrencyID)}, {saved.Description}";
        });
    }

    private Task Remove() => Run(async () =>
    {
        await Api.Delete(Path);
        return $"Eliminado: {Editing!.Description}";
    });

    private async Task Run(Func<Task<string>> action)
    {
        busy = true;
        error = null;
        try
        {
            await OnDone.InvokeAsync(await action());
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }

    private async Task<MovementReadDto> Save(decimal value)
    {
        var me = Session.User!.UserName;
        var direction = kind == "recibo" ? TransferDirection.Incoming : TransferDirection.Outgoing;
        var (sender, addressee) = kind == "recibo" ? (person, me) : (me, person);

        return Editing switch
        {
            null when kind == "gasto" => await Api.Post<ExpenseReadDto>("expenses", Fill(new ExpenseCreateDto(), value)),
            null => await Api.Post<TransferReadDto>("transfers", Fill(new TransferCreateDto { Direction = direction, Sender = sender, Addressee = addressee }, value)),
            ExpenseReadDto => await Api.Patch<ExpenseReadDto>(Path, Fill(new ExpenseUpdateDto(), value)),
            _ => await Api.Patch<TransferReadDto>(Path, Fill(new TransferUpdateDto { Direction = direction, Sender = sender, Addressee = addressee }, value))
        };
    }

    private T Fill<T>(T dto, decimal value)
    {
        int? group = groupID == 0 ? null : groupID;
        if (dto is MovementCreateDto create)
            (create.Amount, create.Description, create.MovementDate, create.CurrencyID, create.CategoryID, create.PaymentMethodID, create.AccountID, create.ExpensesGroupID)
                = (value, description, date, Account.CurrencyID, categoryID, methodID, accountID, group);
        else if (dto is MovementUpdateDto update)
            (update.Amount, update.Description, update.MovementDate, update.CurrencyID, update.CategoryID, update.PaymentMethodID, update.AccountID, update.ExpensesGroupID)
                = (value, description, date, Account.CurrencyID, categoryID, methodID, accountID, group);
        return dto;
    }
}
