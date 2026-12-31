using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class AccountService : IAccountService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<AccountService> _logger;
    #endregion

    #region Constructors
    public AccountService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger<AccountService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<AccountReadDto>> GetAll()
        => _mapper.Map<IEnumerable<AccountReadDto>>(await _context.Accounts.Where(x => x.UserID == _currentUser.ID).AsNoTracking().ToListAsync());

    public async Task<AccountReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var account = await _context.Accounts
            .Include(x => x.User)
            .Include(x => x.Currency)
            .Include(x => x.Expenses).ThenInclude(e => e.Shares)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Account with ID {ID} not found.", Texts.AccountNotFound);

        EnsureOwner(account);

        return _mapper.Map<AccountReadWithRelationsDto>(account);
    }

    public async Task<AccountReadDto> GetOne(int ID)
    {
        var account = await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Account with ID {ID} not found.", Texts.AccountNotFound);

        EnsureOwner(account);

        return _mapper.Map<AccountReadDto>(account);
    }

    public async Task<AccountReadDto> Create(AccountCreateDto dto)
    {
        if (dto.Amount < 0)
            throw new BadRequestException("Amount cannot be negative.", Texts.BalanceNegative);

        var duplicate = await _context.Accounts.AnyAsync(x => x.IBAN == dto.IBAN);
        if (duplicate)
            throw new BadRequestException("Account with the same IBAN already exists.", Texts.AccountIbanExists);

        await EnsureCurrencyExists(dto.CurrencyID);

        var account = _mapper.Map<Account>(dto);
        account.UserID = _currentUser.ID;

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created Account with ID {Id} for user {UserId}", account.ID, account.UserID);

        return _mapper.Map<AccountReadDto>(account);
    }

    public async Task<AccountReadDto> Update(int ID, AccountUpdateDto dto)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Account with ID {ID} not found.", Texts.AccountNotFound);

        EnsureOwner(account);

        if (dto.CurrencyID is not null && dto.CurrencyID != account.CurrencyID)
        {
            await EnsureCurrencyExists(dto.CurrencyID.Value);

            var hasMovements = await _context.Expenses.AnyAsync(x => x.AccountID == ID)
                || await _context.Transfers.AnyAsync(x => x.AccountID == ID)
                || await _context.PlannedExpenses.AnyAsync(x => x.AccountID == ID);
            if (hasMovements)
                throw new BadRequestException("The currency cannot be changed because the account has movements.", Texts.AccountCurrencyLocked);

            account.CurrencyID = dto.CurrencyID.Value;
        }

        // los campos que no se envían conservan su valor
        account.AccountName = dto.AccountName ?? account.AccountName;
        account.IBAN = dto.IBAN ?? account.IBAN;
        account.Amount = dto.Amount ?? account.Amount;
        account.Provider = dto.Provider ?? account.Provider;

        var duplicate = await _context.Accounts.AnyAsync(x => x.IBAN == account.IBAN && x.ID != ID);
        if (duplicate)
            throw new BadRequestException("Account with the same IBAN already exists.", Texts.AccountIbanExists);

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated Account with ID {Id}", ID);

        return _mapper.Map<AccountReadDto>(account);
    }

    public async Task Delete(int ID)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Account with ID {ID} not found.", Texts.AccountNotFound);

        EnsureOwner(account);

        _context.Accounts.Remove(account);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted Account with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers
    private async Task EnsureCurrencyExists(int currencyID)
    {
        var exists = await _context.Currencies.AnyAsync(x => x.ID == currencyID);
        if (!exists) throw new NotFoundException($"Currency with ID {currencyID} not found.", Texts.CurrencyNotFound);
    }

    private void EnsureOwner(Account account)
    {
        if (account.UserID != _currentUser.ID)
            throw new ForbiddenException("The account belongs to another user.", Texts.AccountOfAnotherUser);
    }
    #endregion
}
