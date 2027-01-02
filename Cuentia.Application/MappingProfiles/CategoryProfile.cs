using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.Category;

namespace Cuentia.Application.MappingProfiles;

public class CategoryProfile : CuentiaProfile<Category, CategoryReadDto, CategoryReadWithRelationsDto, CategoryCreateDto>
{
    public CategoryProfile()
    {
        CreateMap<CategoryUpdateDto, Category>().ReverseMap();
    }
}
