using Cuentia.Shared.DTOs.Account;

namespace Cuentia.Application.Interfaces;

public interface IAccountService : ICuentiaService<AccountReadDto, AccountCreateDto>
{
    Task<AccountReadWithRelationsDto> GetOneWithRelations(int ID);

    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<AccountReadDto> Update(int ID, AccountUpdateDto dto);
}
