using Microsoft.AspNetCore.Identity;

namespace Cuentia.Domain.Models;

public class User : IdentityUser<int>
{
    #region Properties
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Eliminado, pero con gastos en un grupo que sigue existiendo: queda la fila, sin nombre, correo ni contraseña.
    /// En una consulta a la base de datos hay que comparar <c>UserName</c> con null.
    /// </summary>
    public bool IsDeleted => UserName is null;
    #endregion

    #region Related Properties
    public List<Account> Accounts { get; set; } = new List<Account>();
    public List<Expense> Expenses { get; set; } = new List<Expense>();
    public List<ExpensesGroup> OwnedGroups { get; set; } = new List<ExpensesGroup>();
    public List<GroupMember> GroupMemberships { get; set; } = new List<GroupMember>();
    public List<Transfer> Transfers { get; set; } = new List<Transfer>();
    #endregion
}
