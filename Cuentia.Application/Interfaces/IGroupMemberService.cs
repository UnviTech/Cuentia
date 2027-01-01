using Cuentia.Shared.DTOs.ExpensesGroup;

namespace Cuentia.Application.Interfaces;

/// <summary>
/// Quién entra y quién sale de un grupo. Nadie entra sin aceptar la invitación.
/// </summary>
public interface IGroupMemberService
{
    /// <summary>
    /// Invitaciones que el usuario autenticado no ha respondido.
    /// </summary>
    Task<IEnumerable<GroupInvitationReadDto>> GetInvitations();

    /// <summary>
    /// Invita a alguien que ya tiene cuenta. Solo puede hacerlo quien creó el grupo.
    /// </summary>
    Task<GroupMemberReadDto> Invite(int groupID, GroupInviteDto dto);

    /// <summary>
    /// Acepta la invitación. Los gastos anteriores no le afectan: cada uno guarda entre quiénes va.
    /// </summary>
    Task Join(int groupID);

    /// <summary>
    /// El propio usuario rechaza la invitación o sale del grupo; el propietario retira una invitación.
    /// Para salir hay que estar en paz y sin pagos por confirmar ni previstos propios. Lo ya apuntado se conserva.
    /// Si era la última persona, el grupo se elimina.
    /// </summary>
    Task Remove(int groupID, int userID);

    /// <summary>
    /// Saca de todos sus grupos a quien elimina su usuario. Solo exige estar en paz: después no podría confirmar pagos.
    /// Necesita una transacción abierta y no comprueba permisos.
    /// </summary>
    Task LeaveAll(int userID);
}
