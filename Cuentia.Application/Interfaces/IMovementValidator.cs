using Cuentia.Domain.Models;
using Cuentia.Domain.Models.Common;

namespace Cuentia.Application.Interfaces;

/// <summary>
/// Reglas comunes a gastos y transferencias.
/// </summary>
public interface IMovementValidator
{
    /// <summary>
    /// Comprueba importe, fecha, catálogos, que la cuenta sea del usuario y use la misma moneda
    /// y que este sea miembro del grupo, si lo hay.
    /// </summary>
    Task Validate(Movement movement, int? expensesGroupID);

    /// <summary>
    /// Comprueba que el usuario autenticado puede consultar el movimiento: es suyo o de un grupo en el que participa.
    /// </summary>
    void EnsureCanRead(Movement movement, ExpensesGroup? group);

    /// <summary>
    /// Comprueba que el movimiento es del usuario autenticado, el único que puede modificarlo.
    /// </summary>
    void EnsureOwner(Movement movement);
}
