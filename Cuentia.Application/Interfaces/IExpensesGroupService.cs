using Cuentia.Shared.DTOs.ExpensesGroup;

namespace Cuentia.Application.Interfaces;

public interface IExpensesGroupService : ICuentiaService<ExpensesGroupReadDto, ExpensesGroupReadWithRelationsDto, ExpensesGroupCreateDto>
{
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<ExpensesGroupReadDto> Update(int ID, ExpensesGroupUpdateDto dto);
}
