using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class CategoryService : CatalogService<Category, CategoryReadDto, CategoryReadWithRelationsDto, CategoryCreateDto>, ICategoryService
{
    #region Constructors
    public CategoryService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger<CategoryService> logger)
        : base(context, mapper, currentUser, logger) { }
    #endregion

    #region Properties
    protected override string NotFoundText => Texts.CategoryNotFound;
    #endregion

    #region Private Methods & Helpers
    protected override async Task EnsureUnique(CategoryCreateDto dto)
    {
        if (await _context.Categories.AnyAsync(x => x.Name == dto.Name))
            throw new BadRequestException("Category with the same name already exists.", Texts.CategoryExists);
    }
    #endregion
}
