using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.ExpensesGroup;

/// <summary>
/// Miembro de un grupo, sin su correo: los demás no tienen por qué conocerlo.
/// </summary>
public class GroupMemberReadDto
{
    public int UserID { get; set; }

    public string UserName { get; set; } = null!;

    /// <summary>
    /// 1 invitado, 2 activo, 3 se fue. Quien se fue sigue aquí para poner nombre a los movimientos anteriores.
    /// </summary>
    public GroupMemberStatus Status { get; set; }
}
