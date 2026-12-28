using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class Expense : Movement
{
    #region Properties
    /// <summary>
    /// Lo que le toca pagar a la otra persona del grupo. Nulo en un gasto personal.
    /// </summary>
    public decimal? PartnerShare { get; set; }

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
