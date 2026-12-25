using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class Transfer : Movement
{
    #region Properties
    public string Addressee { get; set; } = null!;
    public string Sender { get; set; } = null!;

    // de momento las transferencias no modifican el saldo
    public override decimal BalanceEffect => 0;
    #endregion

    #region Related Properties
    /// <summary>
    /// Grupo compartido al que pertenece la transferencia. Sin grupo, la transferencia es personal.
    /// </summary>
    public ExpensesGroup? ExpensesGroup { get; set; }
    public int? ExpensesGroupID { get; set; }
    #endregion
}
