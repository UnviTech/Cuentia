using Cuentia.Shared.DTOs.Settlement;

namespace Cuentia.Application.Interfaces;

/// <summary>
/// Pagos entre los dos miembros de un grupo para saldar lo que se deben.
/// </summary>
public interface ISettlementService
{
    /// <summary>
    /// Registra el pago con la cuenta de quien lo apunta. La deuda baja ya; la otra persona confirma después la suya.
    /// </summary>
    Task<SettlementReadDto> Create(int groupID, SettlementCreateDto dto);

    /// <summary>
    /// Comprobante del pago. Lo pueden ver los dos miembros.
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
