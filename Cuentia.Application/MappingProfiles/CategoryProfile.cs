using System;
using System.Collections.Generic;
using System.Text;

using Cuentia.Application.DTOs.Category;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class CategoryProfile: Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryReadDto>().ReverseMap();
        CreateMap<Category, CategoryReadWithRelationsDto>().ReverseMap();
        CreateMap<CategoryCreateDto, Category>().ReverseMap();
        CreateMap<CategoryUpdateDto, Category>().ReverseMap();
    }
}
