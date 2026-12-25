using Cuentia.Application.DTOs.Account;

namespace Cuentia.Application.Interfaces;

public interface IAccountService
{
    Task<IEnumerable<AccountReadDto>> GetAll();
    Task<AccountReadDto> GetOne(int ID);
    Task<AccountReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<AccountReadDto> Create(AccountCreateDto dto);
    /// <summary>
    /// Modifica los campos enviados; los omitidos conservan su valor.
    /// </summary>
    Task<AccountReadDto> Update(int ID, AccountUpdateDto dto);

    Task Delete(int ID);
}
