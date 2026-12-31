namespace Cuentia.Application.Interfaces;

/// <summary>
/// Quién participa en cada grupo. Una invitación sin aceptar no da acceso, y quien se va lo pierde.
/// </summary>
public interface IGroupAccessService
{
    Task<bool> IsMember(int groupID);

    /// <summary>
    /// Comprueba que el grupo existe y que el usuario autenticado participa en él.
    /// </summary>
    Task EnsureMember(int groupID);

    Task<List<int>> ActiveMembers(int groupID);

    /// <summary>
    /// Bloquea el grupo hasta el final de la transacción: quien llegue a la vez espera y ve ya el resultado.
    /// </summary>
    Task Lock(int groupID);
}
