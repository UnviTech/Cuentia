using Cuentia.Shared.DTOs.Category;

namespace Cuentia.Application.Interfaces;

public interface ICategoryService : ICuentiaService<CategoryReadDto, CategoryReadWithRelationsDto, CategoryCreateDto>;
