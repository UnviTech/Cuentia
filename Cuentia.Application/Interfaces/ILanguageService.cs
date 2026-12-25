using Cuentia.Application.DTOs.Language;

namespace Cuentia.Application.Interfaces;

public interface ILanguageService
{
    Task<IEnumerable<LanguageReadDto>> GetAll();
    Task<LanguageReadDto> GetOne(int ID);
    Task<LanguageReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<LanguageReadDto> Create(LanguageCreateDto dto);
    Task Delete(int ID);
}
