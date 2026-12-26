using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.PlannedExpense;

namespace Cuentia.Application.Interfaces;

public interface IPlannedExpenseService
{
    /// <summary>
    /// Los del usuario y los de los grupos en los que participa, primero el que antes vence.
    /// </summary>
    Task<IEnumerable<PlannedExpenseReadDto>> GetAll();
    Task<PlannedExpenseReadDto> GetOne(int ID);
    Task<PlannedExpenseReadDto> Create(PlannedExpenseCreateDto dto);
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<PlannedExpenseReadDto> Update(int ID, PlannedExpenseUpdateDto dto);

    Task Delete(int ID);

    /// <summary>
    /// Crea el gasto a nombre de quien paga y pasa el previsto a su siguiente fecha, o lo elimina si no se repite.
    /// </summary>
    Task<ExpenseReadDto> Pay(int ID, PlannedExpensePayDto dto);
}
