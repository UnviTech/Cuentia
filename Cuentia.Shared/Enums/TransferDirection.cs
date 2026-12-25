namespace Cuentia.Shared.Enums;

/// <summary>
/// Sentido de una transferencia respecto a la cuenta en la que se registra.
/// </summary>
public enum TransferDirection
{
    /// <summary>
    /// El dinero entra: suma al saldo.
    /// </summary>
    Incoming = 1,

    /// <summary>
    /// El dinero sale: resta del saldo.
    /// </summary>
    Outgoing = 2
}
