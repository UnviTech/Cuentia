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
}
