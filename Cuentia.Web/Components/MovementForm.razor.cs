using Cuentia.Shared;
using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.ExpensesGroup;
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
    private enum SplitMode { Equal, Percent }

    private static readonly (SplitMode Value, string Text)[] Splits = [(SplitMode.Equal, Texts.SplitEqual), (SplitMode.Percent, Texts.SplitPercent)];

    private ElementReference amountInput;
    private string kind = "gasto", amount = "", description = "", person = "";
    private DateTime date = DateTime.Today;
    private ExpenseFrequency frequency = ExpenseFrequency.Monthly;
    private SplitMode split;
    private HashSet<int> sharing = [];
    private Dictionary<int, int> percents = [];
    /// <summary>
    /// Porcentajes que ha escrito el usuario, primero el más antiguo. El resto se calcula.
    /// </summary>
    private List<int> typed = [];
    private int? blank;
    /// <summary>
    /// Reparto del gasto que se corrige. Vacío en uno nuevo o en cuanto se cambia.
    /// </summary>
    private Dictionary<int, decimal> original = [];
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
        && SplitError is null && Shares(value) is { } shares
        ? string.Format(Texts.YouPutAndAreOwed, Store.Money(shares.GetValueOrDefault(Me), Account.CurrencyID), Store.Money(value - shares.GetValueOrDefault(Me), Account.CurrencyID))
        : null;

    private int Me => Session.User!.ID;

    /// <summary>
    /// Quien participa ahora en el grupo elegido, primero tú.
    /// </summary>
    private List<GroupMemberReadDto> Members => Store.ActiveMembers(groupID).OrderBy(x => x.UserID != Me).ToList();

    private string NameOf(GroupMemberReadDto x) => x.UserID == Me ? Texts.You : x.UserName;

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
        ChooseGroup(GroupID ?? 0);
        ChooseKind("gasto");

        if (Editing is null)
            return;

        date = Editing.MovementDate.Date;
        amount = Labels.Editable(Editing.Amount);
        description = Editing.Description;
        accountID = Editing.AccountID;
        categoryID = Editing.CategoryID;
        ChooseGroup(Editing.ExpensesGroupID ?? 0);

        if (Editing is TransferReadDto transfer)
        {
            kind = transfer.Direction == TransferDirection.Incoming ? "recibo" : "envio";
            person = kind == "recibo" ? transfer.Sender : transfer.Addressee;
        }
        methodID = Editing.PaymentMethodID;

        if (Editing is not PlannedExpenseReadDto planned)
            return;

        frequency = planned.Frequency;
        if (Mode != SheetMode.Pay)
            return;

        // si se confirma tarde, el banco lo cobró el día previsto; si se adelanta, es hoy
        date = planned.MovementDate < DateTime.Today ? planned.MovementDate : DateTime.Today;
        // lo pudo prever otra persona del grupo, y paga cada uno desde lo suyo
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

    private static List<ShareDto> SharesOf(MovementReadDto? movement) => movement switch
    {
        ExpenseReadDto x => x.Shares,
        PlannedExpenseReadDto x => x.Shares,
        _ => []
    };

    private void ChooseGroup(int id)
    {
        groupID = id;
        split = SplitMode.Equal;
        sharing = Members.Select(x => x.UserID).ToHashSet();
        // al volver al grupo que tenía, también vuelve su reparto
        original = Editing?.ExpensesGroupID == id ? SharesOf(Editing).Where(x => x.Amount > 0 && (Editing is ExpenseReadDto || Members.Exists(m => m.UserID == x.UserID))).ToDictionary(x => x.UserID, x => x.Amount) : [];
        // a partes iguales y sumando 100: entre tres, 34, 33 y 33
        percents = Members.Select((x, i) => (x.UserID, Percent: 100 / Members.Count + (i < 100 % Members.Count ? 1 : 0))).ToDictionary(x => x.UserID, x => x.Percent);
        typed = [];
        blank = null;
        if (original.Count == 0)
            return;

        sharing = original.Keys.ToHashSet();
        percents = PercentsOf(original);
        if (ExpenseSplit.IsEqual(original, Me))
            return;

        split = SplitMode.Percent;
        // cuentan como escritos: al corregir uno no se pierden todos los demás
        typed = percents.Keys.ToList();
    }

    private Dictionary<int, int> PercentsOf(Dictionary<int, decimal> shares)
    {
        var total = shares.Values.Sum();
        return Members.ToDictionary(x => x.UserID, x => (int)decimal.Round(shares.GetValueOrDefault(x.UserID) * 100 / total, MidpointRounding.AwayFromZero));
    }

    private void ChooseSplit(SplitMode value)
    {
        split = value;
        original = [];
    }

    private void Toggle(int userID)
    {
        original = [];
        if (!sharing.Remove(userID))
            sharing.Add(userID);
    }

    // al vaciar una casilla se deja vacía: un cero estorbaría al escribir
    private string PercentText(int userID) => blank == userID ? "" : percents[userID].ToString();

    /// <summary>
    /// Guarda el porcentaje escrito y reparte lo que falta hasta 100 entre quienes no tienen uno escrito. Entre dos, el otro es el resto.
    /// </summary>
    private void ChangePercent(int userID, string? text)
    {
        original = [];
        blank = string.IsNullOrWhiteSpace(text) ? userID : null;
        percents[userID] = int.TryParse(text, out var value) ? Math.Clamp(value, 0, 100) : 0;
        typed.Remove(userID);
        typed.Add(userID);

        // si no queda a quién ajustar, o se pasa de 100, se recalcula el que se escribió hace más tiempo
        while (typed.Count > 1 && (typed.Count == percents.Count || typed.Sum(x => percents[x]) > 100))
            typed.RemoveAt(0);

        var rest = percents.Keys.Except(typed).ToList();
        var left = 100 - typed.Sum(x => percents[x]);
        for (var i = 0; i < rest.Count; i++)
            percents[rest[i]] = left / rest.Count + (i < left % rest.Count ? 1 : 0);
    }

    // los porcentajes siempre suman 100: se ajustan al escribir
    private string? SplitError => groupID != 0 && split == SplitMode.Equal && sharing.Count == 0 ? Texts.ChooseWhoShares : null;

    /// <summary>
    /// Lo que le toca a cada uno. Null en un gasto personal.
    /// </summary>
    private Dictionary<int, decimal>? Shares(decimal value)
    {
        if (groupID == 0)
            return null;

        // los porcentajes se muestran sin decimales: si no se han tocado, se respeta la proporción exacta que había
        if (original.Count > 0)
            return ExpenseSplit.Rescale(original, Me, value, Me);

        return split == SplitMode.Equal
            ? ExpenseSplit.Equal(value, sharing, Me)
            : ExpenseSplit.Proportional(value, percents.ToDictionary(x => x.Key, x => (decimal)x.Value), Me);
    }

    private List<ShareDto>? ShareList(decimal value)
        => Shares(value)?.Select(x => new ShareDto { UserID = x.Key, Amount = x.Value }).ToList();

    private async Task Submit()
    {
        error = null;
        if (!Labels.TryParseMoney(amount, out var value) || value <= 0)
        {
            error = Texts.AmountInvalid;
            await amountInput.FocusAsync();
            return;
        }

        if (Mode != SheetMode.Pay && kind == "gasto" && SplitError is { } splitError)
        {
            error = splitError;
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
            null when Mode == SheetMode.Plan => await Api.Post<PlannedExpenseReadDto>("planned-expenses", Fill(new PlannedExpenseCreateDto { Frequency = frequency, Shares = ShareList(value) }, value)),
            null when kind == "gasto" => await Api.Post<ExpenseReadDto>("expenses", Fill(new ExpenseCreateDto { Shares = ShareList(value) }, value)),
            null => await Api.Post<TransferReadDto>("transfers", Fill(new TransferCreateDto { Direction = direction, Sender = sender, Addressee = addressee }, value)),
            PlannedExpenseReadDto => await Api.Patch<PlannedExpenseReadDto>(Path, Fill(new PlannedExpenseUpdateDto { Frequency = frequency, Shares = ShareList(value) }, value)),
            ExpenseReadDto => await Api.Patch<ExpenseReadDto>(Path, Fill(new ExpenseUpdateDto { Shares = ShareList(value) }, value)),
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
