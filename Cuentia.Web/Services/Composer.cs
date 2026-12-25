using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Web.Services;

/// <summary>
/// Abre la hoja de apuntar desde cualquier pantalla y avisa cuando algo se ha guardado o eliminado.
/// </summary>
public class Composer(Store store)
{
    public event Action<MovementReadDto?, int?>? Opened;

    public event Func<Task>? Saved;

    /// <param name="editing">Movimiento que se corrige. Sin él se apunta uno nuevo.</param>
    /// <param name="groupID">Grupo ya elegido al apuntar.</param>
    public void Open(MovementReadDto? editing = null, int? groupID = null) => Opened?.Invoke(editing, groupID);

    public async Task NotifySaved()
    {
        // los saldos los calcula la API: se vuelven a pedir tras cada cambio
        await store.LoadAccounts();
        if (Saved is not null)
            await Saved.Invoke();
    }
}
