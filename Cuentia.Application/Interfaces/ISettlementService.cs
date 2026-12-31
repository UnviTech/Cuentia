using Cuentia.Shared.DTOs.Settlement;

namespace Cuentia.Application.Interfaces;

/// <summary>
/// Pagos entre dos miembros de un grupo para saldar lo que se debe. Solo los apuntan, confirman y deshacen quien paga y quien cobra.
/// </summary>
public interface ISettlementService
{
    /// <summary>
    /// Saldo de cada persona en una moneda, para las comprobaciones de la propia API. No mira los permisos.
    /// </summary>
    Task<Dictionary<int, decimal>> GetNet(int groupID, int currencyID);

    /// <summary>
    /// Registra el pago con la cuenta de quien lo apunta. La deuda baja ya; la otra persona confirma después la suya.
    /// </summary>
    Task<SettlementReadDto> Create(int groupID, SettlementCreateDto dto);

    /// <summary>
    /// Comprobante del pago. Lo ven quien paga y quien cobra, no el resto del grupo.
    /// </summary>
    Task<SettlementReceiptReadDto> GetReceipt(int groupID, int ID);

    /// <summary>
    /// Añade la cuenta de la persona que faltaba y ajusta su saldo.
    /// </summary>
    Task<SettlementReadDto> Confirm(int groupID, int ID, SettlementConfirmDto dto);

    /// <summary>
    /// Deshace el pago: vuelve la deuda y se devuelve el importe a los saldos que cambió.
    /// </summary>
    Task Delete(int groupID, int ID);
}
