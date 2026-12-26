using System.Globalization;

using Cuentia.Shared.DTOs.Currency;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.Enums;

namespace Cuentia.Web.Services;

/// <summary>
/// Textos y formatos en español.
/// </summary>
public static class Labels
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-ES");

    // los valores iniciales de la base de datos están en inglés
    private static readonly Dictionary<string, string> Translations = new()
    {
        ["Food"] = "Comida",
        ["Transport"] = "Transporte",
        ["Utilities"] = "Casa y facturas",
        ["Entertainment"] = "Ocio",
        ["Health"] = "Salud",
        ["Education"] = "Educación",
        ["Shopping"] = "Compras",
        ["Others"] = "Otros",
        ["US Dollar"] = "Dólar",
        ["Euro"] = "Euro",
        ["Pound Sterling"] = "Libra",
        ["Japanese Yen"] = "Yen"
    };

    public static string Category(string? name) => Translate(name ?? "Sin categoría");

    public static string Currency(CurrencyReadDto currency) => $"{Translate(currency.Name)} ({currency.Symbol})";

    public static string PaymentMethod(PaymentMethodReadDto method) => method.MethodType switch
    {
        "Cash" => "efectivo",
        "Card" => method.ProviderName,
        "BankTransfer" => $"transferencia {method.ProviderName}",
        _ => $"{method.MethodType} {method.ProviderName}"
    };

    public static string Frequency(ExpenseFrequency frequency) => frequency switch
    {
        ExpenseFrequency.Weekly => "Cada semana",
        ExpenseFrequency.Monthly => "Cada mes",
        ExpenseFrequency.Yearly => "Cada año",
        _ => "Una vez"
    };

    public static string Money(decimal amount, string symbol, bool sign = false)
    {
        // signo menos tipográfico: tiene el mismo ancho que el más
        var prefix = amount < 0 ? "−" : sign && amount > 0 ? "+" : "";
        return $"{prefix}{Math.Abs(amount).ToString("N2", Spanish)}\u00a0{symbol}";
    }

    /// <summary>
    /// Importe tal como se escribe en un campo: sin separador de miles ni moneda.
    /// </summary>
    public static string Editable(decimal amount) => amount.ToString("0.00", Spanish);

    public static string Day(DateTime date)
    {
        if (date.Date == DateTime.Today) return "Hoy";
        if (date.Date == DateTime.Today.AddDays(-1)) return "Ayer";
        if (date.Date == DateTime.Today.AddDays(1)) return "Mañana";
        return date.ToString(date.Year == DateTime.Today.Year ? "d MMM" : "d MMM yyyy", Spanish);
    }

    /// <summary>
    /// Mes de tres letras: "ene".
    /// </summary>
    public static string ShortMonth(DateTime date) => date.ToString("MMM", Spanish)[..3];

    public static string Month(DateTime date)
    {
        var text = date.ToString(date.Year == DateTime.Today.Year ? "MMMM" : "MMMM 'de' yyyy", Spanish);
        return char.ToUpper(text[0], Spanish) + text[1..];
    }

    public static string Iban(string iban)
        => string.Join(' ', iban.Replace(" ", "").Chunk(4).Select(x => new string(x)));

    /// <summary>
    /// Entiende "24,50", "24.50", "1.234,56" y "1.234". Un punto seguido de tres cifras separa los miles.
    /// </summary>
    public static bool TryParseMoney(string? text, out decimal amount)
    {
        var value = (text ?? "").Replace(" ", "");
        if (value.Contains(','))
            value = value.Replace(".", "").Replace(',', '.');
        else if (value.LastIndexOf('.') is var dot and > 0 && value.Length - dot - 1 == 3)
            value = value.Replace(".", "");

        return decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out amount);
    }

    private static string Translate(string name) => Translations.GetValueOrDefault(name, name);
}
