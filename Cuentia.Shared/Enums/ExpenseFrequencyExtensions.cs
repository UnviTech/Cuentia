namespace Cuentia.Shared.Enums;

public static class ExpenseFrequencyExtensions
{
    /// <summary>
    /// Fecha siguiente a <paramref name="date"/>, o null si no se repite.
    /// </summary>
    /// <param name="dayOfMonth">
    /// Día elegido al planificar. Un recibo del 31 pasa al 28 en febrero, pero en marzo vuelve al 31.
    /// </param>
    public static DateTime? Next(this ExpenseFrequency frequency, DateTime date, int dayOfMonth) => frequency switch
    {
        ExpenseFrequency.Weekly => date.AddDays(7),
        ExpenseFrequency.Monthly => OnDay(date.AddMonths(1), dayOfMonth),
        ExpenseFrequency.Yearly => OnDay(date.AddYears(1), dayOfMonth),
        _ => null
    };

    private static DateTime OnDay(DateTime date, int day)
        => new(date.Year, date.Month, Math.Min(day, DateTime.DaysInMonth(date.Year, date.Month)));
}
