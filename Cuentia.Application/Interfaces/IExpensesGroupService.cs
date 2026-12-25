using Cuentia.Application.DTOs.ExpensesGroup;

namespace Cuentia.Application.Interfaces;

public interface IExpensesGroupService
{
    Task<IEnumerable<ExpensesGroupReadDto>> GetAll();
    Task<ExpensesGroupReadDto> GetOne(int ID);
    Task<ExpensesGroupReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<ExpensesGroupReadDto> Create(ExpensesGroupCreateDto dto);
    Task Delete(int ID);
}
