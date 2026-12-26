namespace Cuentia.Shared.Enums;

/// <summary>
/// Cada cuánto se repite un gasto previsto.
/// </summary>
public enum ExpenseFrequency
{
    /// <summary>
    /// No se repite: al pagarlo deja de estar previsto.
    /// </summary>
    Once = 1,

    Weekly = 2,

    Monthly = 3,

    Yearly = 4
}
