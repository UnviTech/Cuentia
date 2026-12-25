namespace Cuentia.Application.Interfaces;

/// <summary>
/// Mantiene el saldo de las cuentas al día con sus movimientos.
/// Debe usarse dentro de la misma transacción que guarda el movimiento.
/// </summary>
public interface IBalanceService
{
    /// <summary>
    /// Suma un importe (negativo para descontar) al saldo de la cuenta.
    /// </summary>
    Task Add(int accountID, decimal amount);

    /// <summary>
    /// Sustituye el efecto anterior de un movimiento por el nuevo, aunque haya cambiado de cuenta.
    /// </summary>
    Task Replace(int previousAccountID, decimal previousEffect, int accountID, decimal effect);
}
