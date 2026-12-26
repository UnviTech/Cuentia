using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.PlannedExpense;

namespace Cuentia.Web.Services;

/// <summary>
/// Para qué se abre la hoja: apuntar algo que ya ha pasado, prever un gasto o confirmar que se ha pagado.
/// </summary>
public enum SheetMode { Movement, Plan, Pay }

/// <summary>
/// Abre la hoja de apuntar desde cualquier pantalla y avisa cuando algo se ha guardado o eliminado.
/// </summary>
public class Composer(Store store)
{
    public event Action<SheetMode, MovementReadDto?, int?>? Opened;

    public event Func<Task>? Saved;

    /// <param name="editing">Movimiento que se corrige. Sin él se apunta uno nuevo.</param>
    /// <param name="groupID">Grupo ya elegido al apuntar.</param>
    public void Open(MovementReadDto? editing = null, int? groupID = null) => Opened?.Invoke(SheetMode.Movement, editing, groupID);

    /// <param name="editing">Previsto que se corrige. Sin él se prevé uno nuevo.</param>
    public void Plan(PlannedExpenseReadDto? editing = null) => Opened?.Invoke(SheetMode.Plan, editing, null);

    public void Pay(PlannedExpenseReadDto planned) => Opened?.Invoke(SheetMode.Pay, planned, null);

    public async Task NotifySaved()
    {
        // los saldos los calcula la API: se vuelven a pedir tras cada cambio
        await store.LoadAccounts();
        if (Saved is not null)
            await Saved.Invoke();
    }
}
