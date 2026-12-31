namespace Cuentia.Shared.Enums;

/// <summary>
/// Situación de una persona en un grupo. Solo quien está activo ve sus movimientos y participa en ellos.
/// </summary>
public enum GroupMemberStatus
{
    /// <summary>
    /// Todavía no ha aceptado la invitación.
    /// </summary>
    Invited = 1,

    Active = 2,

    /// <summary>
    /// Se fue, pero sigue en los movimientos anteriores.
    /// </summary>
    Left = 3
}
