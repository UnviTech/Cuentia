using Cuentia.Application.DTOs.User;

namespace Cuentia.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserReadDto>> GetAll();
    Task<UserReadDto> GetOne(int ID);
    /// <summary>
    /// Busca un usuario por su email exacto, para poder invitarlo a un grupo.
    /// </summary>
    Task<UserReadDto> GetByEmail(string email);

    Task<UserReadDto> GetCurrentUser();
    Task<UserReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<UserReadDto> Create(UserCreateDto dto);
    Task Delete(int ID);
    Task UpdateLanguage(int ID, int languageID);
}
