using Cuentia.Application.DTOs.Expense;

namespace Cuentia.Application.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseReadDto>> GetAll();
    Task<ExpenseReadDto> GetOne(int ID);
    Task<ExpenseReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<ExpenseReadDto> Create(ExpenseCreateDto dto);
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<ExpenseReadDto> Update(int ID, ExpenseUpdateDto dto);

    Task Delete(int ID);
}
