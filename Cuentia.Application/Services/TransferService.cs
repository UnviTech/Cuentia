using Cuentia.Application.DTOs.Transfer;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;

using AutoMapper;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

/// <summary>
/// Servicio para operaciones sobre Transfer.
/// - Valida existencia de entidades relacionadas antes de persistir.
/// - Usa consultas optimizadas (AsNoTracking) y mapeo AutoMapper.
/// </summary>
public class TransferService : ITransferService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly IMovementValidator _validator;
    private readonly ILogger<TransferService> _logger;
    #endregion

    #region Constructors
    public TransferService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IMovementValidator validator, ILogger<TransferService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _validator = validator;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<TransferReadDto>> GetAll()
    {
        var transfers = await _context.Transfers
            .Where(t => t.UserID == _currentUser.ID)
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<IEnumerable<TransferReadDto>>(transfers);
    }

    public async Task<TransferReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var transfer = await _context.Transfers
            .Include(t => t.User)
            .Include(t => t.Currency)
            .Include(t => t.Category)
            .Include(t => t.PaymentMethod)
            .Include(t => t.Account)
            .Include(t => t.ExpensesGroup)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ID == ID)
            ?? throw new NotFoundException($"Transfer with ID {ID} not found.");

        _validator.EnsureCanRead(transfer, transfer.ExpensesGroup);

        var dto = _mapper.Map<TransferReadWithRelationsDto>(transfer);

        // el IBAN y el saldo son privados aunque el movimiento se comparta en un grupo
        if (transfer.UserID != _currentUser.ID)
            dto.Account = null;

        return dto;
    }

    public async Task<TransferReadDto> GetOne(int ID)
    {
        var transfer = await _context.Transfers
            .Include(t => t.ExpensesGroup)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ID == ID)
            ?? throw new NotFoundException($"Transfer with ID {ID} not found.");

        _validator.EnsureCanRead(transfer, transfer.ExpensesGroup);

        return _mapper.Map<TransferReadDto>(transfer);
    }

    public async Task<TransferReadDto> Create(TransferCreateDto dto)
    {
        var transfer = _mapper.Map<Transfer>(dto);
        transfer.UserID = _currentUser.ID;

        await _validator.Validate(transfer, transfer.ExpensesGroupID);

        _context.Transfers.Add(transfer);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created Transfer with ID {Id} for user {UserId}", transfer.ID, transfer.UserID);

        return _mapper.Map<TransferReadDto>(transfer);
    }

    public async Task Delete(int ID)
    {
        var transfer = await _context.Transfers.FirstOrDefaultAsync(t => t.ID == ID)
            ?? throw new NotFoundException($"Transfer with ID {ID} not found.");

        _validator.EnsureOwner(transfer);

        _context.Transfers.Remove(transfer);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted Transfer with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers

    #endregion
}
