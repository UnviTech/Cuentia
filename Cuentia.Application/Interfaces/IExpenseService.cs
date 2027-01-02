using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Application.Interfaces;

public interface IExpenseService : ICuentiaService<ExpenseReadDto, ExpenseReadWithRelationsDto, ExpenseCreateDto>
{
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<ExpenseReadDto> Update(int ID, ExpenseUpdateDto dto);
}
