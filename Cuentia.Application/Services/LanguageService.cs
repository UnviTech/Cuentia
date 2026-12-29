using Cuentia.Shared.DTOs.Language;
using Cuentia.Shared.Resources;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class LanguageService : ILanguageService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<LanguageService> _logger;
    #endregion

    #region Constructors
    public LanguageService(CuentiaDbContext context, IMapper mapper, ILogger<LanguageService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<LanguageReadDto>> GetAll()
    {
        var languages = await _context.Languages
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<LanguageReadDto>>(languages);
    }

    public async Task<LanguageReadDto> GetOne(int ID)
    {
        var language = await _context.Languages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Language with ID {ID} not found.", Texts.LanguageNotFound);

        return _mapper.Map<LanguageReadDto>(language);
    }

    public async Task<LanguageReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var language = await _context.Languages
            .Include(x => x.Users)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Language with ID {ID} not found.", Texts.LanguageNotFound);

        return _mapper.Map<LanguageReadWithRelationsDto>(language);
    }

    public async Task<LanguageReadDto> Create(LanguageCreateDto dto)
    {
        var exists = await _context.Languages.AnyAsync(x => x.Code == dto.Code);

        if (exists)
            throw new BadRequestException($"Language with code '{dto.Code}' already exists.", Texts.LanguageExists);

        var language = _mapper.Map<Language>(dto);
        _context.Languages.Add(language);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created Language with ID {Id} code {Code}", language.ID, language.Code);

        return _mapper.Map<LanguageReadDto>(language);
    }

    public async Task Delete(int ID)
    {
        var language = await _context.Languages
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Language with ID {ID} not found.", Texts.LanguageNotFound);

        _context.Languages.Remove(language);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted Language with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers

    #endregion
}
