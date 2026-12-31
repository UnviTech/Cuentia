using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.Transfer;
using Cuentia.Shared.Resources;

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
    private readonly IBalanceService _balance;
    private readonly ILogger<TransferService> _logger;
    #endregion

    #region Constructors
    public TransferService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IMovementValidator validator, IBalanceService balance, ILogger<TransferService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _validator = validator;
        _balance = balance;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<TransferReadDto>> GetAll()
    {
        var transfers = await _context.Transfers
            .Where(t => t.UserID == _currentUser.ID)
            .Include(t => t.Settlement)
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
            .Include(t => t.ExpensesGroup!.Members).ThenInclude(m => m.User)
            .Include(t => t.Settlement)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ID == ID)
            ?? throw new NotFoundException($"Transfer with ID {ID} not found.", Texts.TransferNotFound);

        await _validator.EnsureCanRead(transfer, transfer.ExpensesGroupID);

        var dto = _mapper.Map<TransferReadWithRelationsDto>(transfer);

        // el IBAN, el saldo y el correo son privados aunque el movimiento se comparta en un grupo
        if (transfer.UserID != _currentUser.ID)
            (dto.Account, dto.User) = (null, null);

        return dto;
    }

    public async Task<TransferReadDto> GetOne(int ID)
    {
        var transfer = await _context.Transfers
            .Include(t => t.Settlement)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ID == ID)
            ?? throw new NotFoundException($"Transfer with ID {ID} not found.", Texts.TransferNotFound);

        await _validator.EnsureCanRead(transfer, transfer.ExpensesGroupID);

        return _mapper.Map<TransferReadDto>(transfer);
    }

    public async Task<TransferReadDto> Create(TransferCreateDto dto)
    {
        var transfer = _mapper.Map<Transfer>(dto);
        transfer.UserID = _currentUser.ID;
        transfer.Amount = BalanceService.RoundToCents(transfer.Amount);

        await _validator.Validate(transfer, transfer.ExpensesGroupID);

        // transferencia y saldo se guardan juntos: si algo falla, no se aplica ninguno
        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.Transfers.Add(transfer);
        await _context.SaveChangesAsync();
        await _balance.Add(transfer.AccountID, transfer.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Created Transfer with ID {Id} for user {UserId}", transfer.ID, transfer.UserID);

        return _mapper.Map<TransferReadDto>(transfer);
    }

    public async Task<TransferReadDto> Update(int ID, TransferUpdateDto dto)
    {
        var transfer = await _context.Transfers
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Transfer with ID {ID} not found.", Texts.TransferNotFound);

        _validator.EnsureOwner(transfer);
        EnsureNotSettlement(transfer);

        var previousEffect = transfer.BalanceEffect;
        var previousAccountID = transfer.AccountID;

        // los campos que no se envían conservan su valor
        transfer.Amount = BalanceService.RoundToCents(dto.Amount ?? transfer.Amount);
        transfer.Direction = dto.Direction ?? transfer.Direction;
        transfer.Description = dto.Description ?? transfer.Description;
        transfer.MovementDate = dto.MovementDate ?? transfer.MovementDate;
        transfer.CurrencyID = dto.CurrencyID ?? transfer.CurrencyID;
        transfer.CategoryID = dto.CategoryID ?? transfer.CategoryID;
        transfer.PaymentMethodID = dto.PaymentMethodID ?? transfer.PaymentMethodID;
        transfer.AccountID = dto.AccountID ?? transfer.AccountID;
        transfer.ExpensesGroupID = dto.ExpensesGroupID ?? transfer.ExpensesGroupID;
        transfer.Addressee = dto.Addressee ?? transfer.Addressee;
        transfer.Sender = dto.Sender ?? transfer.Sender;

        await _validator.Validate(transfer, transfer.ExpensesGroupID);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        await _context.SaveChangesAsync();
        await _balance.Replace(previousAccountID, previousEffect, transfer.AccountID, transfer.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Updated Transfer with ID {Id}", ID);

        return _mapper.Map<TransferReadDto>(transfer);
    }

    public async Task Delete(int ID)
    {
        var transfer = await _context.Transfers.FirstOrDefaultAsync(t => t.ID == ID)
            ?? throw new NotFoundException($"Transfer with ID {ID} not found.", Texts.TransferNotFound);

        _validator.EnsureOwner(transfer);
        EnsureNotSettlement(transfer);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.Transfers.Remove(transfer);
        await _context.SaveChangesAsync();
        await _balance.Add(transfer.AccountID, -transfer.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Deleted Transfer with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers
    /// <summary>
    /// Cambiar solo una de las dos transferencias de un pago lo descuadraría: se deshace entero desde el grupo.
    /// </summary>
    private static void EnsureNotSettlement(Transfer transfer)
    {
        if (transfer.SettlementID is not null)
            throw new BadRequestException("This transfer settles a group debt. Undo the settlement in the group instead.", Texts.TransferSettlesDebt);
    }
    #endregion
}
