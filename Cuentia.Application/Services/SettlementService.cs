using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;

using AutoMapper;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class SettlementService : ISettlementService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly IMovementValidator _validator;
    private readonly IBalanceService _balance;
    private readonly ILogger<SettlementService> _logger;
    #endregion

    #region Constructors
    public SettlementService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IMovementValidator validator, IBalanceService balance, ILogger<SettlementService> logger)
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
    public async Task<SettlementReadDto> Create(int groupID, SettlementCreateDto dto)
    {
        var group = await FindGroup(groupID);

        if (dto.PayerID != group.OwnerID && dto.PayerID != group.GuestID)
            throw new BadRequestException("The payer is not a member of this group.", Texts.SettlementPayerNotMember);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        // bloquea el grupo hasta el final: si los dos saldan a la vez, el segundo ya ve la deuda pagada
        await _context.ExpensesGroups
            .Where(x => x.ID == groupID)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.UpdatedAt, DateTime.UtcNow));

        var settlement = new Settlement
        {
            Amount = BalanceService.RoundToCents(dto.Amount),
            MovementDate = dto.MovementDate,
            CurrencyID = dto.CurrencyID,
            ExpensesGroupID = groupID,
            PayerID = dto.PayerID,
            Payer = dto.PayerID == group.OwnerID ? group.Owner : group.Guest,
            PayeeID = dto.PayerID == group.OwnerID ? group.GuestID : group.OwnerID,
            Payee = dto.PayerID == group.OwnerID ? group.Guest : group.Owner
        };

        if (settlement.Amount > await DebtOf(settlement))
            throw new BadRequestException("The settlement exceeds the current debt.", Texts.SettlementExceedsDebt);

        var transfer = await AddTransfer(settlement, group, dto);

        _context.Settlements.Add(settlement);
        await _context.SaveChangesAsync();
        await _balance.Add(transfer.AccountID, transfer.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Created Settlement with ID {Id} in group {GroupId} by user {UserId}", settlement.ID, groupID, _currentUser.ID);

        return _mapper.Map<SettlementReadDto>(settlement);
    }

    public async Task<SettlementReadDto> Confirm(int groupID, int ID, SettlementConfirmDto dto)
    {
        var group = await FindGroup(groupID);
        var settlement = await Find(groupID, ID);

        if (settlement.Transfers.Exists(x => x.UserID == _currentUser.ID))
            throw new BadRequestException("You have already confirmed this settlement.", Texts.SettlementAlreadyConfirmed);

        var transfer = await AddTransfer(settlement, group, dto);

        // la transferencia y el saldo se guardan juntos: si algo falla, no se aplica ninguno
        await using var transaction = await _context.Database.BeginTransactionAsync();

        await _context.SaveChangesAsync();
        await _balance.Add(transfer.AccountID, transfer.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Confirmed Settlement with ID {Id} by user {UserId}", ID, _currentUser.ID);

        return _mapper.Map<SettlementReadDto>(settlement);
    }

    public async Task Delete(int groupID, int ID)
    {
        await FindGroup(groupID);
        var settlement = await Find(groupID, ID);
        var transfers = settlement.Transfers.ToList();

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.Transfers.RemoveRange(transfers);
        _context.Settlements.Remove(settlement);
        await _context.SaveChangesAsync();
        foreach (var x in transfers)
            await _balance.Add(x.AccountID, -x.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Deleted Settlement with ID {Id} by user {UserId}", ID, _currentUser.ID);
    }
    #endregion

    #region Private Methods & Helpers
    /// <summary>
    /// Busca el grupo y comprueba que el usuario autenticado es uno de sus dos miembros.
    /// </summary>
    private async Task<ExpensesGroup> FindGroup(int groupID)
    {
        var group = await _context.ExpensesGroups
            .Include(x => x.Owner)
            .Include(x => x.Guest)
            .FirstOrDefaultAsync(x => x.ID == groupID)
            ?? throw new NotFoundException($"Group with ID {groupID} not found.", Texts.GroupNotFound);

        if (group.OwnerID != _currentUser.ID && group.GuestID != _currentUser.ID)
            throw new ForbiddenException("You are not a member of this group.", Texts.GroupNotMember);

        return group;
    }

    private async Task<Settlement> Find(int groupID, int ID)
        => await _context.Settlements
            .Include(x => x.Transfers)
            .FirstOrDefaultAsync(x => x.ID == ID && x.ExpensesGroupID == groupID)
            ?? throw new NotFoundException($"Settlement with ID {ID} not found.", Texts.SettlementNotFound);

    /// <summary>
    /// Lo que debe quien paga a quien cobra en la moneda del pago. Negativo si es al revés.
    /// </summary>
    private async Task<decimal> DebtOf(Settlement settlement)
    {
        var expenses = _context.Expenses.Where(x => x.ExpensesGroupID == settlement.ExpensesGroupID && x.CurrencyID == settlement.CurrencyID);
        var settlements = _context.Settlements.Where(x => x.ExpensesGroupID == settlement.ExpensesGroupID && x.CurrencyID == settlement.CurrencyID);

        return await expenses.Where(x => x.UserID == settlement.PayeeID).SumAsync(x => x.PartnerShare ?? 0)
            - await expenses.Where(x => x.UserID == settlement.PayerID).SumAsync(x => x.PartnerShare ?? 0)
            - await settlements.Where(x => x.PayerID == settlement.PayerID).SumAsync(x => x.Amount)
            + await settlements.Where(x => x.PayeeID == settlement.PayerID).SumAsync(x => x.Amount);
    }

    /// <summary>
    /// Añade al pago la transferencia del usuario autenticado: sale de su cuenta si paga y entra si cobra.
    /// </summary>
    private async Task<Transfer> AddTransfer(Settlement settlement, ExpensesGroup group, SettlementConfirmDto dto)
    {
        var transfer = new Transfer
        {
            Amount = settlement.Amount,
            Description = group.Name,
            MovementDate = settlement.MovementDate,
            Direction = settlement.PayerID == _currentUser.ID ? TransferDirection.Outgoing : TransferDirection.Incoming,
            Sender = NameOf(settlement.Payer!),
            Addressee = NameOf(settlement.Payee!),
            UserID = _currentUser.ID,
            CurrencyID = settlement.CurrencyID,
            CategoryID = group.CategoryID,
            PaymentMethodID = dto.PaymentMethodID,
            AccountID = dto.AccountID
        };

        await _validator.Validate(transfer, null);

        settlement.Transfers.Add(transfer);
        return transfer;
    }

    /// <summary>
    /// Un nombre de usuario puede ser más largo que el de una transferencia.
    /// </summary>
    private static string NameOf(User user) => user.UserName!.Length > 55 ? user.UserName[..55] : user.UserName;
    #endregion
}
