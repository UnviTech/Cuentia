using Cuentia.Application.DTOs.Language;
using Cuentia.Domain.Models;
using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class LanguageProfile : Profile
{
    public LanguageProfile()
    {
        CreateMap<Language, LanguageReadDto>().ReverseMap();
        CreateMap<Language, LanguageReadWithRelationsDto>().ReverseMap();
        CreateMap<LanguageCreateDto, Language>();
        CreateMap<LanguageUpdateDto, Language>();
    }
}
