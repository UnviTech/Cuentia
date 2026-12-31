using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class PaymentMethodService : IPaymentMethodService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<PaymentMethodService> _logger;
    #endregion

    #region Constructors
    public PaymentMethodService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger<PaymentMethodService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<PaymentMethodReadDto>> GetAll()
        => _mapper.Map<IEnumerable<PaymentMethodReadDto>>(await _context.PaymentMethods.AsNoTracking().ToListAsync());

    public async Task<PaymentMethodReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var pm = await _context.PaymentMethods
            .Include(x => x.Expenses.Where(e => e.UserID == _currentUser.ID)).ThenInclude(e => e.Shares)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"PaymentMethod with ID {ID} not found.", Texts.PaymentMethodNotFound);

        return _mapper.Map<PaymentMethodReadWithRelationsDto>(pm);
    }

    public async Task<PaymentMethodReadDto> GetOne(int ID)
    {
        var pm = await _context.PaymentMethods
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"PaymentMethod with ID {ID} not found.", Texts.PaymentMethodNotFound);

        return _mapper.Map<PaymentMethodReadDto>(pm);
    }

    public async Task<PaymentMethodReadDto> Create(PaymentMethodCreateDto dto)
    {
        var exists = await _context.PaymentMethods.AnyAsync(x => x.MethodType == dto.MethodType && x.ProviderName == dto.ProviderName);
        if (exists)
            throw new BadRequestException("Payment method with same type and provider already exists.", Texts.PaymentMethodExists);

        var pm = _mapper.Map<PaymentMethod>(dto);

        _context.PaymentMethods.Add(pm);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created PaymentMethod with ID {Id} and provider {Provider}", pm.ID, pm.ProviderName);

        return _mapper.Map<PaymentMethodReadDto>(pm);
    }

    public async Task Delete(int ID)
    {
        var pm = await _context.PaymentMethods
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"PaymentMethod with ID {ID} not found.", Texts.PaymentMethodNotFound);

        _context.PaymentMethods.Remove(pm);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted PaymentMethod with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers

    #endregion
}
