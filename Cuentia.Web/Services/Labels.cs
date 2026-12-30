using System.Globalization;

using Cuentia.Shared.DTOs.Currency;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;

namespace Cuentia.Web.Services;

/// <summary>
/// Textos y formatos en el idioma elegido.
/// </summary>
public static class Labels
{
    private static CultureInfo Culture => CultureInfo.CurrentCulture;

    public static string Category(string? name) => name is null ? Texts.NoCategory : Translate(name);

    public static string Currency(CurrencyReadDto currency) => $"{Translate(currency.Name)} ({currency.Symbol})";

    public static string PaymentMethod(PaymentMethodReadDto method) => method.MethodType switch
    {
        "Cash" => Texts.MethodCash,
        "Card" or "Other" => method.ProviderName,
        "BankTransfer" => string.Format(Texts.MethodBankTransfer, method.ProviderName),
        _ => $"{method.MethodType} {method.ProviderName}"
    };

    public static string Frequency(ExpenseFrequency frequency) => frequency switch
    {
        ExpenseFrequency.Weekly => Texts.FrequencyWeekly,
        ExpenseFrequency.Monthly => Texts.FrequencyMonthly,
        ExpenseFrequency.Yearly => Texts.FrequencyYearly,
        _ => Texts.FrequencyOnce
    };

    public static string Money(decimal amount, string symbol, bool sign = false)
    {
        // signo menos tipográfico: tiene el mismo ancho que el más
        var prefix = amount < 0 ? "−" : sign && amount > 0 ? "+" : "";
        return $"{prefix}{Math.Abs(amount).ToString("N2", Culture)}\u00a0{symbol}";
    }

    /// <summary>
    /// Importe tal como se escribe en un campo: sin separador de miles ni moneda.
    /// </summary>
    public static string Editable(decimal amount) => amount.ToString("0.00", Culture);

    /// <param name="inline">Dentro de una frase: "hoy" y no "Hoy".</param>
    public static string Day(DateTime date, bool inline = false)
    {
        var name = (date.Date - DateTime.Today).Days switch
        {
            0 => Texts.Today,
            -1 => Texts.Yesterday,
            1 => Texts.Tomorrow,
            _ => null
        };
        if (name is not null)
            return inline ? name.ToLower(Culture) : name;
        return date.ToString(date.Year == DateTime.Today.Year ? "d MMM" : "d MMM yyyy", Culture);
    }

    /// <summary>
    /// Mes de tres letras: "ene".
    /// </summary>
    public static string ShortMonth(DateTime date) => date.ToString("MMM", Culture)[..3];

    /// <param name="inline">Dentro de una frase: "enero" y no "Enero". En inglés siempre va en mayúscula.</param>
    public static string Month(DateTime date, bool inline = false)
    {
        var text = date.ToString("MMMM", Culture);
        if (date.Year != DateTime.Today.Year)
            text = string.Format(Texts.MonthAndYear, text, date.Year);
        return inline ? text : char.ToUpper(text[0], Culture) + text[1..];
    }

    public static string Iban(string iban)
        => string.Join(' ', iban.Replace(" ", "").Chunk(4).Select(x => new string(x)));

    /// <summary>
    /// Entiende "24,50", "24.50" y los miles del idioma: "1.234,56" y "1.234" o, en inglés, "1,234.56" y "1,234".
    /// Si solo hay separador de miles y no le siguen tres cifras, son decimales.
    /// </summary>
    public static bool TryParseMoney(string? text, out decimal amount)
    {
        var (thousands, cents) = Culture.NumberFormat.NumberDecimalSeparator == "." ? (',', '.') : ('.', ',');
        var value = (text ?? "").Replace(" ", "");
        if (value.Contains(cents) || (value.LastIndexOf(thousands) is var mark and > 0 && value.Length - mark - 1 == 3))
            value = value.Replace(thousands.ToString(), "");

        return decimal.TryParse(value.Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out amount);
    }

    /// <summary>
    /// Los valores iniciales de la base de datos están en inglés. Los que añade la gente se dejan como los escribió.
    /// </summary>
    private static string Translate(string name) => name switch
    {
        "Food" => Texts.CategoryFood,
        "Transport" => Texts.CategoryTransport,
        "Utilities" => Texts.CategoryUtilities,
        "Entertainment" => Texts.CategoryEntertainment,
        "Health" => Texts.CategoryHealth,
        "Education" => Texts.CategoryEducation,
        "Shopping" => Texts.CategoryShopping,
        "Others" => Texts.CategoryOthers,
        "US Dollar" => Texts.CurrencyDollar,
        "Euro" => Texts.CurrencyEuro,
        "Pound Sterling" => Texts.CurrencyPound,
        "Japanese Yen" => Texts.CurrencyYen,
        _ => name
    };
}
