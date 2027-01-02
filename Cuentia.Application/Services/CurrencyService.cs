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

public class CurrencyService : CatalogService<Currency, CurrencyReadDto, CurrencyReadWithRelationsDto, CurrencyCreateDto>, ICurrencyService
{
    #region Constructors
    public CurrencyService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger<CurrencyService> logger)
        : base(context, mapper, currentUser, logger) { }
    #endregion

    #region Properties
    protected override string NotFoundText => Texts.CurrencyNotFound;
    #endregion

    #region Private Methods & Helpers
    protected override async Task EnsureUnique(CurrencyCreateDto dto)
    {
        if (await _context.Currencies.AnyAsync(x => x.CodeISO == dto.CodeISO || x.Name == dto.Name))
            throw new BadRequestException("Currency with the same code or name already exists.", Texts.CurrencyExists);
    }
    #endregion
}
