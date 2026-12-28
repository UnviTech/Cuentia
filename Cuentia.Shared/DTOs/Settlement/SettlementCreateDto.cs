using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.Settlement;

/// <summary>
/// Pago de una deuda. Lo registra cualquiera de los dos, con su propia cuenta.
/// </summary>
public class SettlementCreateDto : SettlementConfirmDto
{
    /// <summary>
    /// Quien debe, según lo ve la persona que lo registra. Si la deuda ha cambiado de sentido, se rechaza.
    /// </summary>
    public int PayerID { get; set; }

    /// <summary>
    /// Toda la deuda o una parte.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }

    public int CurrencyID { get; set; }

    public DateTime MovementDate { get; set; }
}
