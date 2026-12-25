using Cuentia.Application.DTOs.ExpensesGroup;

namespace Cuentia.Application.Interfaces;

public interface IExpensesGroupService
{
    Task<IEnumerable<ExpensesGroupReadDto>> GetAll();
    Task<ExpensesGroupReadDto> GetOne(int ID);
    Task<ExpensesGroupReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<ExpensesGroupReadDto> Create(ExpensesGroupCreateDto dto);
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<ExpensesGroupReadDto> Update(int ID, ExpensesGroupUpdateDto dto);

    Task Delete(int ID);
}
