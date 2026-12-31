using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

/// <summary>
/// Imagen del comprobante de un pago. Va en su propia tabla para no cargarla cada vez que se abre el grupo.
/// </summary>
public class SettlementReceipt : BaseModel
{
    #region Properties
    public byte[] Content { get; set; } = null!;
    #endregion

    #region Related Properties
    public int SettlementID { get; set; }
    public Settlement? Settlement { get; set; }
    #endregion
}
