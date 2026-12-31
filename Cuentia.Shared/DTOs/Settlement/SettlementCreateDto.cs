using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.Settlement;

/// <summary>
/// Pago de una deuda entre dos miembros de un grupo. Lo registra quien paga o quien cobra, con su propia cuenta.
/// </summary>
public class SettlementCreateDto : SettlementConfirmDto
{
    /// <summary>
    /// Quien paga. Su saldo en el grupo tiene que ser negativo.
    /// </summary>
    public int PayerID { get; set; }

    /// <summary>
    /// Quien cobra. Su saldo en el grupo tiene que ser positivo.
    /// </summary>
    public int PayeeID { get; set; }

    /// <summary>
    /// Como mucho, lo que debe quien paga y lo que se le debe a quien cobra. Puede ser una parte.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }

    public int CurrencyID { get; set; }

    public DateTime MovementDate { get; set; }

    /// <summary>
    /// Falso si se pagó a distancia: entonces el comprobante es obligatorio.
    /// </summary>
    public bool InPerson { get; set; }

    /// <summary>
    /// Imagen JPEG, PNG o WebP del extracto, el movimiento o el tique. En JSON, en Base64.
    /// </summary>
    public byte[]? Receipt { get; set; }
}
