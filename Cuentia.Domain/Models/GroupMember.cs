using Cuentia.Domain.Models.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Domain.Models;

/// <summary>
/// Persona que participa en un grupo, ha participado o está invitada. Quien lo creó también es miembro.
/// </summary>
public class GroupMember : BaseModel
{
    #region Properties
    public GroupMemberStatus Status { get; set; }

    /// <summary>
    /// Cuándo entró por primera vez. Null si nunca ha aceptado una invitación.
    /// </summary>
    public DateTime? JoinedAt { get; set; }
    #endregion

    #region Related Properties
    public int ExpensesGroupID { get; set; }
    public ExpensesGroup? ExpensesGroup { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }
    #endregion
}
