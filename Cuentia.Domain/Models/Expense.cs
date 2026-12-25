using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class Expense : Movement
{
    #region Properties
    public override decimal BalanceEffect => -Amount;
    #endregion

    #region Related Properties
    /// <summary>
    /// Grupo compartido al que pertenece el gasto. Sin grupo, el gasto es personal.
    /// </summary>
    public ExpensesGroup? ExpensesGroup { get; set; }
    public int? ExpensesGroupID { get; set; }
    #endregion
}
