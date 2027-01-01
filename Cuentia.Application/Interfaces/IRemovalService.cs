namespace Cuentia.Application.Interfaces;

/// <summary>
/// Borrados que arrastran otros datos. Necesitan una transacción abierta y no comprueban permisos: lo hace quien los llama.
/// </summary>
public interface IRemovalService
{
    /// <summary>
    /// Elimina un grupo en el que ya no queda nadie. Cada persona conserva sus movimientos como personales.
    /// </summary>
    Task RemoveGroup(int groupID);

    /// <summary>
    /// Elimina todo lo de un usuario. Lo que pagó o le tocó en un grupo que sigue existiendo se queda, sin nada que lo identifique.
    /// </summary>
    Task RemoveUser(int userID);
}
