using Cuentia.Shared;
using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Shared.DTOs.Transfer;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

public partial class MovementForm
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;

    [Parameter] public SheetMode Mode { get; set; }
    [Parameter] public MovementReadDto? Editing { get; set; }
    [Parameter] public int? GroupID { get; set; }

    /// <summary>
    /// Recibe la frase que confirma lo que se ha hecho.
    /// </summary>
    [Parameter] public EventCallback<string> OnDone { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private static readonly (string Value, string Text)[] Kinds = [("gasto", Texts.KindSpent), ("recibo", Texts.KindReceived), ("envio", Texts.KindSent)];

    /// <summary>
    /// Cómo se reparte un gasto de grupo. Lo que es solo tuyo no va en el grupo.
    /// </summary>
    private enum SplitMode { Half, Percent, Theirs }

    private static readonly (SplitMode Value, string Text)[] Splits = [(SplitMode.Half, Texts.SplitHalf), (SplitMode.Percent, Texts.SplitPercent), (SplitMode.Theirs, Texts.SplitTheirs)];

    private ElementReference amountInput;
    private string kind = "gasto", amount = "", description = "", person = "";
    private DateTime date = DateTime.Today;
    private ExpenseFrequency frequency = ExpenseFrequency.Monthly;
    private SplitMode split;
    private int percent = 50;
    private int methodID, accountID, categoryID, groupID;
    private bool busy;
    private string? error;

    private AccountReadDto Account => Store.Accounts.First(x => x.ID == accountID);
    // al pagar manda la moneda en la que se previó
    private string Symbol => Store.CurrencyOf(Mode == SheetMode.Pay ? Editing!.CurrencyID : Account.CurrencyID)?.Symbol ?? "";
    /// <summary>
    /// Una transferencia nueva es siempre personal. Las que ya estaban en un grupo se quedan en él.
    /// </summary>
    private int? Group => kind == "gasto" ? (groupID == 0 ? null : groupID) : Editing?.ExpensesGroupID;

    private string Path => Editing switch
    {
        TransferReadDto => $"transfers/{Editing.ID}",
        PlannedExpenseReadDto => $"planned-expenses/{Editing.ID}",
        _ => $"expenses/{Editing!.ID}"
    };

    private string Title => Mode switch
    {
        SheetMode.Pay => Texts.ConfirmPayment,
        SheetMode.Plan => Editing is null ? Texts.PlanExpense : Texts.CorrectPlanned,
        _ => Editing is null ? Texts.Add : Texts.Correct
    };

    private string SubmitText => Mode switch
    {
        SheetMode.Pay => Texts.ConfirmPayment,
        _ when Editing is not null => Texts.SaveChanges,
        SheetMode.Plan => Texts.PlanVerb,
        _ => Texts.Add
    };

    private string DoneFormat => Mode switch
    {
        SheetMode.Pay => Texts.DonePaid,
        _ when Editing is not null => Texts.DoneSaved,
        SheetMode.Plan => Texts.DonePlanned,
        _ => Texts.DoneAdded
    };

    private string? ShareText => Labels.TryParseMoney(amount, out var value) && value > 0
        ? string.Format(Texts.PartnerWillOwe, Store.Money(PartnerShare(value) ?? 0, Account.CurrencyID))
        : null;

    private string DateLabel => Mode == SheetMode.Plan ? Texts.NextPayment : Texts.Date;

    private string DeleteQuestion => Mode == SheetMode.Plan
        ? string.Format(Texts.StopPlanningQuestion, Editing!.Description)
        : string.Format(Texts.DeleteQuestion, Editing!.Description);

    private string PayDetail
    {
        get
        {
            var due = Labels.Day(Editing!.MovementDate, inline: true);
            return Store.GroupName(Editing.ExpensesGroupID) is { } group ? string.Format(Texts.DueOnInGroup, due, group) : string.Format(Texts.DueOn, due);
        }
    }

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
        ChooseSplit();

        if (Editing is not PlannedExpenseReadDto planned)
            return;

        frequency = planned.Frequency;
        if (Mode != SheetMode.Pay)
            return;

        // si se confirma tarde, el banco lo cobró el día previsto; si se adelanta, es hoy
        date = planned.MovementDate < DateTime.Today ? planned.MovementDate : DateTime.Today;
        // lo pudo prever la otra persona del grupo, y paga cada uno desde lo suyo
        if (!Store.Accounts.Exists(x => x.ID == accountID))
            accountID = (Store.Accounts.Find(x => x.CurrencyID == planned.CurrencyID) ?? Store.Accounts[0]).ID;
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

    private static decimal? ShareOf(MovementReadDto? movement) => movement switch
    {
        ExpenseReadDto x => x.PartnerShare,
        PlannedExpenseReadDto x => x.PartnerShare,
        _ => null
    };

    private void ChooseSplit()
    {
        if (ShareOf(Editing) is not { } share || share == ExpenseSplit.Half(Editing!.Amount))
            return;

        split = share == Editing.Amount ? SplitMode.Theirs : SplitMode.Percent;
        percent = PercentOf(share, Editing.Amount);
    }

    private static int PercentOf(decimal share, decimal total) => (int)decimal.Round(share * 100 / total, MidpointRounding.AwayFromZero);

    private decimal? PartnerShare(decimal value)
    {
        if (groupID == 0)
            return null;

        // el porcentaje se muestra sin decimales: si no se ha tocado, se respeta el importe exacto que había
        if (split == SplitMode.Percent && ShareOf(Editing) is { } share && value == Editing!.Amount && percent == PercentOf(share, value))
            return share;

        return split switch
        {
            SplitMode.Half => ExpenseSplit.Half(value),
            SplitMode.Theirs => value,
            _ => decimal.Round(value * percent / 100, 2, MidpointRounding.AwayFromZero)
        };
    }

    private async Task Submit()
    {
        error = null;
        if (!Labels.TryParseMoney(amount, out var value) || value <= 0)
        {
            error = Texts.AmountInvalid;
            await amountInput.FocusAsync();
            return;
        }

        await Run(async () =>
        {
            var saved = await Save(value);
            return string.Format(DoneFormat, Store.Money(saved.Amount, saved.CurrencyID), saved.Description);
        });
    }

    private Task Remove() => Run(async () =>
    {
        await Api.Delete(Path);
        return string.Format(Texts.DoneDeleted, Editing!.Description);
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
        if (Mode == SheetMode.Pay)
            return await Api.Post<ExpenseReadDto>($"{Path}/pay", new PlannedExpensePayDto
            {
                DueDate = Editing!.MovementDate,
                Amount = value,
                MovementDate = date,
                PaymentMethodID = methodID,
                AccountID = accountID
            });

        var me = Session.User!.UserName;
        var direction = kind == "recibo" ? TransferDirection.Incoming : TransferDirection.Outgoing;
        var (sender, addressee) = kind == "recibo" ? (person, me) : (me, person);

        return Editing switch
        {
            null when Mode == SheetMode.Plan => await Api.Post<PlannedExpenseReadDto>("planned-expenses", Fill(new PlannedExpenseCreateDto { Frequency = frequency, PartnerShare = PartnerShare(value) }, value)),
            null when kind == "gasto" => await Api.Post<ExpenseReadDto>("expenses", Fill(new ExpenseCreateDto { PartnerShare = PartnerShare(value) }, value)),
            null => await Api.Post<TransferReadDto>("transfers", Fill(new TransferCreateDto { Direction = direction, Sender = sender, Addressee = addressee }, value)),
            PlannedExpenseReadDto => await Api.Patch<PlannedExpenseReadDto>(Path, Fill(new PlannedExpenseUpdateDto { Frequency = frequency, PartnerShare = PartnerShare(value) }, value)),
            ExpenseReadDto => await Api.Patch<ExpenseReadDto>(Path, Fill(new ExpenseUpdateDto { PartnerShare = PartnerShare(value) }, value)),
            _ => await Api.Patch<TransferReadDto>(Path, Fill(new TransferUpdateDto { Direction = direction, Sender = sender, Addressee = addressee }, value))
        };
    }

    private T Fill<T>(T dto, decimal value)
    {
        if (dto is MovementCreateDto create)
            (create.Amount, create.Description, create.MovementDate, create.CurrencyID, create.CategoryID, create.PaymentMethodID, create.AccountID, create.ExpensesGroupID)
                = (value, description, date, Account.CurrencyID, categoryID, methodID, accountID, Group);
        else if (dto is MovementUpdateDto update)
            // sin cambios no se envía la fecha: un previsto pudo pagarse, y avanzar, con la hoja abierta
            (update.Amount, update.Description, update.MovementDate, update.CurrencyID, update.CategoryID, update.PaymentMethodID, update.AccountID, update.ExpensesGroupID)
                = (value, description, date == Editing!.MovementDate.Date ? null : date, Account.CurrencyID, categoryID, methodID, accountID, Group);
        return dto;
    }
}
