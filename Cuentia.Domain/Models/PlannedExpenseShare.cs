using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class PlannedExpenseShare : Share
{
    #region Related Properties
    public int PlannedExpenseID { get; set; }
    public PlannedExpense? PlannedExpense { get; set; }
    #endregion
}
