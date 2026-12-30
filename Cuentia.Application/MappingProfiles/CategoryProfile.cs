using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Category;

namespace Cuentia.Application.MappingProfiles;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryReadDto>().ReverseMap();
        CreateMap<Category, CategoryReadWithRelationsDto>().ReverseMap();
        CreateMap<CategoryCreateDto, Category>().ReverseMap();
        CreateMap<CategoryUpdateDto, Category>().ReverseMap();
    }
}
