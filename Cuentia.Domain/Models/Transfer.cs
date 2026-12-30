using Cuentia.Domain.Models.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Domain.Models;

public class Transfer : Movement
{
    #region Properties
    public string Addressee { get; set; } = null!;
    public string Sender { get; set; } = null!;

    /// <summary>
    /// Indica si el dinero entra o sale de la cuenta.
    /// Solo es nulo en transferencias anteriores a este campo, que no modificaron el saldo.
    /// </summary>
    public TransferDirection? Direction { get; set; }

    public override decimal BalanceEffect => Direction switch
    {
        TransferDirection.Incoming => Amount,
        TransferDirection.Outgoing => -Amount,
        _ => 0
    };
    #endregion

    #region Related Properties
    /// <summary>
    /// Grupo compartido al que pertenece la transferencia. Sin grupo, la transferencia es personal.
    /// </summary>
    public ExpensesGroup? ExpensesGroup { get; set; }
    public int? ExpensesGroupID { get; set; }

    /// <summary>
    /// Deuda de grupo que salda. La transferencia es personal: el grupo ya muestra el pago.
    /// </summary>
    public Settlement? Settlement { get; set; }
    public int? SettlementID { get; set; }
    #endregion
}
