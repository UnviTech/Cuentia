using System.Globalization;

using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class Planned : IDisposable
{
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private Composer Composer { get; set; } = null!;

    private bool loading = true;
    private string? error;

    private int Me => Session.User!.ID;
    private List<Forecast> Forecasts => Forecast.Of(Store, Me);

    /// <summary>
    /// Los que ya han vencido, los de este mes y el resto. Las secciones vacías no salen.
    /// </summary>
    private IEnumerable<(string Title, List<PlannedExpenseReadDto> Items)> Sections
        => Store.Planned
            .GroupBy(x => x.MovementDate <= DateTime.Today ? Texts.ToConfirm : x.MovementDate <= Forecast.MonthEnd ? Texts.ThisMonth : Texts.Later)
            .Select(x => (x.Key, x.ToList()));

    protected override async Task OnInitializedAsync()
    {
        Composer.Saved += Refresh;
        await Load();
    }

    private async Task Load()
    {
        error = null;
        try
        {
            await Store.LoadPlanned();
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        loading = false;
    }

    private async Task Refresh()
    {
        await Load();
        StateHasChanged();
    }

    /// <summary>
    /// Lo que se repite se confirma cuando llega su día: al hacerlo pasa a la fecha siguiente, y se podría seguir sin fin.
    /// </summary>
    private static bool CanPay(PlannedExpenseReadDto x) => x.Frequency == ExpenseFrequency.Once || x.MovementDate <= DateTime.Today;

    private string Describe(Forecast x)
    {
        var balance = Store.Money(x.Balance, x.CurrencyID);
        if (x.Pending == 0)
            return string.Format(Texts.ForecastNothingPending, MonthName);

        var pending = Store.Money(x.Pending, x.CurrencyID);
        return x.Free < 0
            ? string.Format(Texts.ForecastShort, MonthName, balance, pending)
            : string.Format(Texts.ForecastFree, MonthName, balance, pending);
    }

    private static string MonthName => Labels.Month(DateTime.Today, inline: true);

    private static string FreeShare(Forecast x)
        => (x.Free <= 0 ? 0 : x.Free / x.Balance).ToString("0.###", CultureInfo.InvariantCulture);

    public void Dispose() => Composer.Saved -= Refresh;
}
