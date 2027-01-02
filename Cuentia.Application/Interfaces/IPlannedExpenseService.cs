using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.PlannedExpense;

namespace Cuentia.Application.Interfaces;

/// <summary>
/// Gastos previstos. El listado trae los del usuario y los de los grupos en los que participa, primero el que antes vence.
/// </summary>
public interface IPlannedExpenseService : ICuentiaService<PlannedExpenseReadDto, PlannedExpenseCreateDto>
{
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<PlannedExpenseReadDto> Update(int ID, PlannedExpenseUpdateDto dto);

    /// <summary>
    /// Crea el gasto a nombre de quien paga y pasa el previsto a su siguiente fecha, o lo elimina si no se repite.
    /// </summary>
    Task<ExpenseReadDto> Pay(int ID, PlannedExpensePayDto dto);
}
