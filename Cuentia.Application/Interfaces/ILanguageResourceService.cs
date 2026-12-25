using Cuentia.Application.DTOs.LanguageResource;

namespace Cuentia.Application.Interfaces;

public interface ILanguageResourceService
{
    Task<IEnumerable<LanguageResourceReadDto>> GetAll();
    Task<LanguageResourceReadDto> GetOne(int ID);
    Task<LanguageResourceReadWithRelationsDto> GetOneWithRelations(int ID);
    Task<LanguageResourceReadDto> Create(LanguageResourceCreateDto dto);
    Task Delete(int ID);
    Task<IEnumerable<LanguageResourceReadDto>> GetAllWithLanguageID();
}
