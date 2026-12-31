using Cuentia.Domain.Models.Common;
using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Application.Interfaces;

/// <summary>
/// Reparto de los gastos de grupo entre sus miembros.
/// </summary>
public interface IShareService
{
    /// <summary>
    /// Reparto que hay que guardar: el indicado o, si falta, el que ya tenía ajustado al importe. Sin ninguno, a partes iguales entre todos.
    /// Sin grupo no hay reparto.
    /// </summary>
    /// <param name="previous">El que tenía el gasto en ese mismo grupo.</param>
    Task<Dictionary<int, decimal>> Resolve(List<ShareDto>? requested, decimal amount, int payerID, int? expensesGroupID, IReadOnlyDictionary<int, decimal>? previous = null);

    /// <summary>
    /// Impide un cambio que altere el saldo de alguien que ya no está en el grupo: se fue en paz y no podría verlo ni pagarlo.
    /// </summary>
    /// <param name="shares">Reparto que queda en ese grupo y esa moneda. Vacío si el gasto se borra o cambia de grupo o de moneda.</param>
    Task EnsureLeftUnaffected(int? expensesGroupID, IReadOnlyDictionary<int, decimal> previous, IReadOnlyDictionary<int, decimal> shares);

    /// <summary>
    /// Deja en un gasto exactamente este reparto. Se guarda con el resto de cambios.
    /// </summary>
    void Apply<T>(List<T> current, IReadOnlyDictionary<int, decimal> shares) where T : Share, new();
}
