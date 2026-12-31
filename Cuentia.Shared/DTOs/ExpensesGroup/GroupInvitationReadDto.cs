namespace Cuentia.Shared.DTOs.ExpensesGroup;

/// <summary>
/// Invitación sin responder. Solo dice a qué grupo y de quién: el resto se ve al aceptarla.
/// </summary>
public class GroupInvitationReadDto
{
    public int ExpensesGroupID { get; set; }

    public string GroupName { get; set; } = null!;

    public string InvitedBy { get; set; } = null!;
}
