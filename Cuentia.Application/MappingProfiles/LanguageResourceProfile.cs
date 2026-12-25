using Cuentia.Application.DTOs.LanguageResource;
using Cuentia.Domain.Models;
using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class LanguageResourceProfile : Profile
{
    public LanguageResourceProfile()
    {
        CreateMap<LanguageResource, LanguageResourceReadDto>().ReverseMap();
        CreateMap<LanguageResource, LanguageResourceReadWithRelationsDto>().ReverseMap();
        CreateMap<LanguageResourceCreateDto, LanguageResource>();
        CreateMap<LanguageResourceUpdateDto, LanguageResource>();
    }
}
