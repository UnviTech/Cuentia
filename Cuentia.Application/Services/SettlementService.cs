using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class SettlementService : ISettlementService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly IGroupAccessService _groups;
    private readonly IMovementValidator _validator;
    private readonly IBalanceService _balance;
    private readonly ILogger<SettlementService> _logger;
    #endregion

    #region Constructors
    public SettlementService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IGroupAccessService groups, IMovementValidator validator, IBalanceService balance, ILogger<SettlementService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _groups = groups;
        _validator = validator;
        _balance = balance;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<Dictionary<int, decimal>> GetNet(int groupID, int currencyID)
    {
        var expenses = await _context.Expenses
            .AsNoTracking()
            .Include(x => x.Shares)
            .Where(x => x.ExpensesGroupID == groupID && x.CurrencyID == currencyID)
            .ToListAsync();
        var settlements = await _context.Settlements
            .AsNoTracking()
            .Where(x => x.ExpensesGroupID == groupID && x.CurrencyID == currencyID)
            .ToListAsync();

        return NetBalance.Of(_mapper.Map<List<ExpenseReadDto>>(expenses), _mapper.Map<List<SettlementReadDto>>(settlements));
    }

    public async Task<SettlementReceiptReadDto> GetReceipt(int groupID, int ID)
    {
        await _groups.EnsureMember(groupID);

        var receipt = await _context.SettlementReceipts
            .AsNoTracking()
            .Include(x => x.Settlement)
            .FirstOrDefaultAsync(x => x.SettlementID == ID && x.Settlement!.ExpensesGroupID == groupID)
            ?? throw new NotFoundException($"Receipt of settlement with ID {ID} not found.", Texts.ReceiptNotFound);

        // puede enseñar datos del banco: solo es para las dos personas del pago
        EnsureParty(receipt.Settlement!.PayerID, receipt.Settlement.PayeeID);

        return new SettlementReceiptReadDto { ContentType = receipt.Settlement.ReceiptContentType!, Content = receipt.Content };
    }

    public async Task<SettlementReadDto> Create(int groupID, SettlementCreateDto dto)
    {
        var group = await FindGroup(groupID);

        if (dto.PayerID == dto.PayeeID)
            throw new BadRequestException("The payer and the payee are the same user.", Texts.SettlementNotYours);
        EnsureParty(dto.PayerID, dto.PayeeID);

        var receiptType = ValidateReceipt(dto);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        // bloquea el grupo hasta el final: si dos saldan a la vez, el segundo ya ve la deuda pagada
        await _groups.Lock(groupID);

        var parties = await _context.GroupMembers
            .Include(x => x.User)
            .Where(x => x.ExpensesGroupID == groupID && x.Status == GroupMemberStatus.Active && (x.UserID == dto.PayerID || x.UserID == dto.PayeeID))
            .ToListAsync();
        if (parties.Count != 2)
            throw new BadRequestException("The payer or the payee is not a member of this group.", Texts.SettlementPersonNotMember);

        var settlement = new Settlement
        {
            Amount = BalanceService.RoundToCents(dto.Amount),
            MovementDate = dto.MovementDate,
            InPerson = dto.InPerson,
            ReceiptContentType = receiptType,
            Receipt = receiptType is null ? null : new SettlementReceipt { Content = dto.Receipt! },
            CurrencyID = dto.CurrencyID,
            ExpensesGroupID = groupID,
            PayerID = dto.PayerID,
            Payer = parties.Find(x => x.UserID == dto.PayerID)!.User,
            PayeeID = dto.PayeeID,
            Payee = parties.Find(x => x.UserID == dto.PayeeID)!.User
        };

        if (settlement.Amount > await Limit(settlement))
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
        EnsureParty(settlement.PayerID, settlement.PayeeID);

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

        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _groups.Lock(groupID);

        var settlement = await Find(groupID, ID);
        EnsureParty(settlement.PayerID, settlement.PayeeID);
        var transfers = settlement.Transfers.ToList();

        // la deuda volvería a alguien que se fue en paz y ya no puede verla
        var active = await _groups.ActiveMembers(groupID);
        if (!active.Contains(settlement.PayerID) || !active.Contains(settlement.PayeeID))
            throw new BadRequestException("The payer or the payee has left the group.", Texts.SettlementPersonNotMember);

        // sin cargar la imagen para borrarla
        await _context.SettlementReceipts.Where(x => x.SettlementID == ID).ExecuteDeleteAsync();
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
    /// Busca el grupo y comprueba que el usuario autenticado es miembro.
    /// </summary>
    private async Task<ExpensesGroup> FindGroup(int groupID)
    {
        await _groups.EnsureMember(groupID);

        return await _context.ExpensesGroups.FirstAsync(x => x.ID == groupID);
    }

    /// <summary>
    /// Un pago es cosa de quien paga y de quien cobra: el resto del grupo lo ve, pero no lo apunta, lo confirma ni lo deshace.
    /// </summary>
    private void EnsureParty(int payerID, int payeeID)
    {
        if (_currentUser.ID != payerID && _currentUser.ID != payeeID)
            throw new ForbiddenException("You are neither the payer nor the payee of this settlement.", Texts.SettlementNotYours);
    }

    /// <summary>
    /// Comprueba el comprobante, obligatorio si se pagó a distancia, y devuelve su tipo. Null si no lo hay.
    /// </summary>
    private static string? ValidateReceipt(SettlementCreateDto dto)
    {
        if (dto.Receipt is not { Length: > 0 } content)
            return dto.InPerson ? null : throw new BadRequestException("A remote settlement requires a receipt.", Texts.ReceiptRequired);

        if (content.Length > ReceiptImage.MaxBytes)
            throw new BadRequestException("The receipt is too large.", Texts.ReceiptTooLarge);

        return ReceiptImage.ContentTypeOf(content)
            ?? throw new BadRequestException("The receipt is not a JPEG, PNG or WebP image.", Texts.ReceiptInvalid);
    }

    private async Task<Settlement> Find(int groupID, int ID)
        => await _context.Settlements
            .Include(x => x.Transfers)
            .Include(x => x.Payer)
            .Include(x => x.Payee)
            .FirstOrDefaultAsync(x => x.ID == ID && x.ExpensesGroupID == groupID)
            ?? throw new NotFoundException($"Settlement with ID {ID} not found.", Texts.SettlementNotFound);

    /// <summary>
    /// Lo máximo que se puede pagar: ni más de lo que debe quien paga ni más de lo que se le debe a quien cobra.
    /// </summary>
    private async Task<decimal> Limit(Settlement settlement)
    {
        var net = await GetNet(settlement.ExpensesGroupID, settlement.CurrencyID);
        return Math.Min(-net.GetValueOrDefault(settlement.PayerID), net.GetValueOrDefault(settlement.PayeeID));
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
    private static string NameOf(User user)
    {
        var name = user.UserName ?? Texts.DeletedUser;
        return name.Length > 55 ? name[..55] : name;
    }
    #endregion
}
