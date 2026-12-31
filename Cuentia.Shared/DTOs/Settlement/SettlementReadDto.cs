using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Settlement;

public class SettlementReadDto : ReadDtoBase
{
    public decimal Amount { get; set; }

    public DateTime MovementDate { get; set; }

    public int ExpensesGroupID { get; set; }

    public int CurrencyID { get; set; }

    public int PayerID { get; set; }

    public int PayeeID { get; set; }

    /// <summary>
    /// Verdadero si quien paga ya ha indicado su cuenta.
    /// </summary>
    public bool PayerConfirmed { get; set; }

    /// <summary>
    /// Verdadero si quien cobra ya ha indicado su cuenta.
    /// </summary>
    public bool PayeeConfirmed { get; set; }

    /// <summary>
    /// Null en los pagos anteriores a que se preguntara.
    /// </summary>
    public bool? InPerson { get; set; }

    /// <summary>
    /// Verdadero si hay comprobante. La imagen se pide aparte.
    /// </summary>
    public bool HasReceipt { get; set; }
}
