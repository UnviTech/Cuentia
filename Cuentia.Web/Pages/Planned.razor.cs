using System.Globalization;

using Cuentia.Shared.DTOs.PlannedExpense;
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
            .GroupBy(x => x.MovementDate <= DateTime.Today ? "Por confirmar" : x.MovementDate <= Forecast.MonthEnd ? "Este mes" : "Más adelante")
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

    private string Describe(Forecast x)
    {
        var balance = Store.Money(x.Balance, x.CurrencyID);
        if (x.Pending == 0)
            return $"Es lo que tienes. No te queda nada previsto por pagar en {MonthName}.";

        var pending = Store.Money(x.Pending, x.CurrencyID);
        return x.Free < 0
            ? $"No te llega para lo previsto en {MonthName}: tienes {balance} y faltan {pending} por pagar."
            : $"Es lo que te queda libre: tienes {balance} y faltan {pending} por pagar en {MonthName}.";
    }

    private static string MonthName => Labels.Month(DateTime.Today).ToLower();

    private static string FreeShare(Forecast x)
        => (x.Free <= 0 ? 0 : x.Free / x.Balance).ToString("0.###", CultureInfo.InvariantCulture);

    public void Dispose() => Composer.Saved -= Refresh;
}
