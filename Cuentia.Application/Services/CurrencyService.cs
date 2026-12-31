using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.Currency;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class CurrencyService : ICurrencyService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<CurrencyService> _logger;
    #endregion

    #region Constructors
    public CurrencyService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger<CurrencyService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<CurrencyReadDto>> GetAll()
        => _mapper.Map<IEnumerable<CurrencyReadDto>>(await _context.Currencies.AsNoTracking().ToListAsync());

    public async Task<CurrencyReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var currency = await _context.Currencies
            .Include(x => x.Expenses.Where(e => e.UserID == _currentUser.ID)).ThenInclude(e => e.Shares)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Currency with ID {ID} not found.", Texts.CurrencyNotFound);

        return _mapper.Map<CurrencyReadWithRelationsDto>(currency);
    }

    public async Task<CurrencyReadDto> GetOne(int ID)
    {
        var currency = await _context.Currencies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Currency with ID {ID} not found.", Texts.CurrencyNotFound);

        return _mapper.Map<CurrencyReadDto>(currency);
    }

    public async Task<CurrencyReadDto> Create(CurrencyCreateDto dto)
    {
        var exists = await _context.Currencies.AnyAsync(x => x.CodeISO == dto.CodeISO || x.Name == dto.Name);
        if (exists)
            throw new BadRequestException("Currency with the same code or name already exists.", Texts.CurrencyExists);

        var currency = _mapper.Map<Currency>(dto);

        _context.Currencies.Add(currency);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created Currency with ID {Id} code {Code}", currency.ID, currency.CodeISO);

        return _mapper.Map<CurrencyReadDto>(currency);
    }

    public async Task Delete(int ID)
    {
        var currency = await _context.Currencies
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Currency with ID {ID} not found.", Texts.CurrencyNotFound);

        _context.Currencies.Remove(currency);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted Currency with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers

    #endregion
}
