using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.Transfer;

public class TransferReadDto : MovementReadDto
{
    /// <summary>
    /// 1 si el dinero entra en la cuenta, 2 si sale.
    /// </summary>
    public TransferDirection? Direction { get; set; }

    public string Addressee { get; set; } = null!;

    public string Sender { get; set; } = null!;

    /// <summary>
    /// Grupo cuya deuda salda. Nulo en las demás transferencias.
    /// </summary>
    public int? SettlementExpensesGroupID { get; set; }
}
