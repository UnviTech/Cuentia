using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Shared.Enums;

namespace Cuentia.Web.Services;

/// <summary>
/// Lo que tienes en una moneda y lo que te falta por pagar hasta fin de mes.
/// </summary>
public record Forecast(int CurrencyID, decimal Balance, decimal Pending)
{
    public decimal Free => Balance - Pending;

    public static DateTime MonthEnd => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1).AddDays(-1);

    /// <summary>
    /// Uno por moneda de tus cuentas. Lo que ha previsto la otra persona de un grupo saldrá de su cuenta y no cuenta aquí.
    /// </summary>
    public static List<Forecast> Of(Store store, int me)
        => store.Accounts.GroupBy(x => x.CurrencyID)
            .Select(x => new Forecast(x.Key, x.Sum(a => a.Amount),
                store.Planned.Where(p => p.UserID == me && p.CurrencyID == x.Key).Sum(p => p.Amount * TimesUntil(p, MonthEnd))))
            .ToList();

    /// <summary>
    /// Cuántas veces toca pagarlo: un gasto semanal, varias; uno atrasado, también las fechas sin confirmar.
    /// </summary>
    private static int TimesUntil(PlannedExpenseReadDto planned, DateTime end)
    {
        var times = 0;
        for (DateTime? date = planned.MovementDate; date <= end; date = planned.Frequency.Next(date.Value, planned.DayOfMonth))
            times++;
        return times;
    }
}
