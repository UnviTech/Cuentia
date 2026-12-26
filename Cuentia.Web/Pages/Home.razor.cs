using System.Globalization;

using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.Transfer;
using Cuentia.Shared.Enums;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class Home : IDisposable
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private Composer Composer { get; set; } = null!;

    private List<MovementReadDto>? movements;
    private DateTime month = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private int currencyID;
    private int? day, category;
    private string? error;

    private DateTime FirstMonth => MonthOf(movements?.Count > 0 ? movements.Min(x => x.MovementDate) : DateTime.Today);
    private DateTime LastMonth => MonthOf(movements?.Count > 0 && movements[0].MovementDate > DateTime.Today ? movements[0].MovementDate : DateTime.Today);

    private IEnumerable<MovementReadDto> InMonth => (movements ?? []).Where(x => MonthOf(x.MovementDate) == month);
    private IEnumerable<ExpenseReadDto> Expenses => InMonth.OfType<ExpenseReadDto>().Where(x => x.CurrencyID == currencyID);
    private IEnumerable<MovementReadDto> Visible => InMonth.Where(x => (day is null || x.MovementDate.Day == day) && (category is null || (x is ExpenseReadDto && x.CategoryID == category)));

    private List<int> UsedCurrencies => Store.Accounts.Select(x => x.CurrencyID).Distinct().ToList();
    private decimal Spent => Expenses.Sum(x => x.Amount);
    private decimal MaxDay => Expenses.GroupBy(x => x.MovementDate.Day).Select(x => x.Sum(e => e.Amount)).DefaultIfEmpty(1).Max();

    private List<(int ID, decimal Total)> ByCategory => Expenses.GroupBy(x => x.CategoryID)
        .Select(x => (x.Key, x.Sum(e => e.Amount))).OrderByDescending(x => x.Item2).ToList();

    /// <summary>
    /// Solo las monedas en las que queda algo previsto por pagar este mes.
    /// </summary>
    private IEnumerable<Forecast> Forecasts => Forecast.Of(Store, Session.User!.ID).Where(x => x.Pending > 0);

    private string? DueText => Store.Planned.Count(x => x.MovementDate <= DateTime.Today) switch
    {
        0 => null,
        1 => "Tienes un pago por confirmar",
        var count => $"Tienes {count} pagos por confirmar"
    };

    private string Summary
    {
        get
        {
            var shared = Expenses.Where(x => x.ExpensesGroupID is not null).Sum(x => x.Amount);
            var incoming = InMonth.OfType<TransferReadDto>().Where(x => x.CurrencyID == currencyID && x.Direction == TransferDirection.Incoming).Sum(x => x.Amount);
            var text = shared == 0 ? "Es lo que has gastado."
                : shared == Spent ? "Es lo que has gastado, todo en grupos."
                : $"Es lo que has gastado, {Store.Money(shared, currencyID)} en grupos.";
            return incoming > 0 ? $"{text} Te han entrado {Store.Money(incoming, currencyID)}." : text;
        }
    }

    private string FilterText
    {
        get
        {
            var what = category is { } id ? Store.CategoryName(id).ToLower() : "un día";
            return day is { } number ? $"Ves solo {what}, {Labels.Day(month.AddDays(number - 1)).ToLower()}." : $"Ves solo {what}.";
        }
    }

    protected override async Task OnInitializedAsync()
    {
        currencyID = Store.Accounts.FirstOrDefault()?.CurrencyID ?? 0;
        Composer.Saved += Refresh;
        await Load();
    }

    private async Task Load()
    {
        error = null;
        try
        {
            var expenses = Api.Get<List<ExpenseReadDto>>("expenses");
            var transfers = Api.Get<List<TransferReadDto>>("transfers");
            await Task.WhenAll(expenses, transfers, Store.LoadPlanned());

            movements = (await expenses).Concat<MovementReadDto>(await transfers)
                .OrderByDescending(x => x.MovementDate.Date).ThenByDescending(x => x.CreatedAt).ToList();
        }
        catch (ApiException ex)
        {
            error = ex.Message;
            movements ??= [];
        }
    }

    private async Task Refresh()
    {
        ClearFilters();
        await Load();
        StateHasChanged();
    }

    private void GoTo(int months)
    {
        month = month.AddMonths(months);
        ClearFilters();
    }

    private void ChooseCurrency(int id)
    {
        currencyID = id;
        ClearFilters();
    }

    private void ClearFilters() => day = category = null;

    private decimal DayTotal(int number, bool shared)
        => Expenses.Where(x => x.MovementDate.Day == number && x.ExpensesGroupID is not null == shared).Sum(x => x.Amount);

    private static DateTime MonthOf(DateTime date) => new(date.Year, date.Month, 1);

    private static string Share(decimal part, decimal total)
        => (part / total).ToString("0.###", CultureInfo.InvariantCulture);

    private static decimal Effect(MovementReadDto x)
        => x is TransferReadDto { Direction: TransferDirection.Incoming } ? x.Amount : -x.Amount;

    private string? IconOf(MovementReadDto x) => x switch
    {
        TransferReadDto { Direction: TransferDirection.Incoming } => "entra",
        TransferReadDto => "sale",
        _ => Store.Categories.Find(c => c.ID == x.CategoryID)?.Name
    };

    private string Detail(MovementReadDto x)
    {
        var what = x switch
        {
            TransferReadDto { Direction: TransferDirection.Incoming } t => $"De {t.Sender}",
            TransferReadDto t => $"A {t.Addressee}",
            _ => Store.CategoryName(x.CategoryID)
        };
        var group = Store.GroupName(x.ExpensesGroupID);
        return group is null ? what : $"{what}, para {group}";
    }

    public void Dispose() => Composer.Saved -= Refresh;
}
