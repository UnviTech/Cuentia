using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class ExpensesGroup : BaseModel
{
    #region Properties
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    #endregion

    #region Related Properties
    public int OwnerID { get; set; }
    public User? Owner { get; set; }

    public int GuestID { get; set; }
    public User? Guest { get; set; }

    public int CategoryID { get; set; }
    public Category? Category { get; set; }

    public List<GroupMember> Members { get; set; } = new List<GroupMember>();
    public List<Expense> Expenses { get; set; } = new List<Expense>();
    public List<Transfer> Transfers { get; set; } = new List<Transfer>();
    public List<Settlement> Settlements { get; set; } = new List<Settlement>();
    #endregion
}
