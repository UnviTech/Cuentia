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
    /// Deja en un gasto exactamente este reparto. Se guarda con el resto de cambios.
    /// </summary>
    void Apply<T>(List<T> current, IReadOnlyDictionary<int, decimal> shares) where T : Share, new();
}
