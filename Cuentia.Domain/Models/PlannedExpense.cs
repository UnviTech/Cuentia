using Cuentia.Domain.Models.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Domain.Models;

/// <summary>
/// Gasto que todavía no ha ocurrido. <see cref="Movement.MovementDate"/> es la próxima fecha de pago.
/// </summary>
public class PlannedExpense : Movement
{
    #region Properties
    public ExpenseFrequency Frequency { get; set; }

    /// <summary>
    /// Día del mes elegido al planificar, para no perderlo al pasar por meses más cortos.
    /// </summary>
    public int DayOfMonth { get; set; }

    /// <summary>
    /// Un previsto no toca el saldo: lo hace el gasto que se crea al pagarlo.
    /// </summary>
    public override decimal BalanceEffect => 0;
    #endregion

    #region Related Properties
    /// <summary>
    /// Grupo compartido para el que se prevé. Sin grupo, es personal.
    /// </summary>
    public ExpensesGroup? ExpensesGroup { get; set; }
    public int? ExpensesGroupID { get; set; }

    /// <summary>
    /// Lo que le toca a cada uno, incluido el autor. Vacío en un gasto personal.
    /// </summary>
    public List<PlannedExpenseShare> Shares { get; set; } = new List<PlannedExpenseShare>();
    #endregion
}
