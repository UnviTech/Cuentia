using System;
using System.Collections.Generic;
using System.Text;

using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.Resources;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;

using AutoMapper;
using Microsoft.Extensions.Logging;

using Microsoft.EntityFrameworkCore;

namespace Cuentia.Application.Services;

public class CategoryService : ICategoryService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<CategoryService> _logger;
    #endregion

    #region Constructors
    public CategoryService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger<CategoryService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<CategoryReadDto>> GetAll()
        => _mapper.Map<IEnumerable<CategoryReadDto>>(
            await _context.Categories
            .AsNoTracking()
            .ToListAsync());

    public async Task<CategoryReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var category = await _context.Categories
            .Include(x => x.Expenses.Where(e => e.UserID == _currentUser.ID))
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Category with ID {ID} not found.", Texts.CategoryNotFound);

        return _mapper.Map<CategoryReadWithRelationsDto>(category);
    }

    public async Task<CategoryReadDto> GetOne(int ID)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Category with ID {ID} not found.", Texts.CategoryNotFound);

        return _mapper.Map<CategoryReadDto>(category);
    }

    public async Task<CategoryReadDto> Create(CategoryCreateDto dto)
    {
        var existingCategory = await _context.Categories.AnyAsync(x => x.Name == dto.Name);

        if (existingCategory)
            throw new BadRequestException("Category with the same name already exists.", Texts.CategoryExists);

        var category = _mapper.Map<Category>(dto);

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created Category with ID {Id} name {Name}", category.ID, category.Name);

        return _mapper.Map<CategoryReadDto>(category);
    }

    public async Task Delete(int ID)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Category with ID {ID} not found.", Texts.CategoryNotFound);

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted Category with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers

    #endregion
}
