using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class ExpenseShare : Share
{
    #region Related Properties
    public int ExpenseID { get; set; }
    public Expense? Expense { get; set; }
    #endregion
}
