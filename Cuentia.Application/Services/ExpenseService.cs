using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class ExpenseService : IExpenseService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly IMovementValidator _validator;
    private readonly IShareService _shares;
    private readonly IBalanceService _balance;
    private readonly ILogger<ExpenseService> _logger;
    #endregion

    #region Constructors
    public ExpenseService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IMovementValidator validator, IShareService shares, IBalanceService balance, ILogger<ExpenseService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _validator = validator;
        _shares = shares;
        _balance = balance;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<ExpenseReadDto>> GetAll()
        => _mapper.Map<IEnumerable<ExpenseReadDto>>(await _context.Expenses.Include(x => x.Shares).Where(x => x.UserID == _currentUser.ID).AsNoTracking().ToListAsync());

    public async Task<ExpenseReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var expense = await _context.Expenses
            .Include(x => x.User)
            .Include(x => x.Currency)
            .Include(x => x.Category)
            .Include(x => x.PaymentMethod)
            .Include(x => x.Account)
            .Include(x => x.ExpensesGroup!.Members).ThenInclude(x => x.User)
            .Include(x => x.Shares)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.", Texts.ExpenseNotFound);

        await _validator.EnsureCanRead(expense, expense.ExpensesGroupID);

        var dto = _mapper.Map<ExpenseReadWithRelationsDto>(expense);

        // el IBAN, el saldo y el correo son privados aunque el movimiento se comparta en un grupo
        if (expense.UserID != _currentUser.ID)
            (dto.Account, dto.User) = (null, null);

        return dto;
    }

    public async Task<ExpenseReadDto> GetOne(int ID)
    {
        var expense = await _context.Expenses
            .Include(x => x.Shares)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.", Texts.ExpenseNotFound);

        await _validator.EnsureCanRead(expense, expense.ExpensesGroupID);

        return _mapper.Map<ExpenseReadDto>(expense);
    }

    public async Task<ExpenseReadDto> Create(ExpenseCreateDto dto)
    {
        var expense = _mapper.Map<Expense>(dto);
        expense.UserID = _currentUser.ID;
        expense.Amount = BalanceService.RoundToCents(expense.Amount);

        await _validator.Validate(expense, expense.ExpensesGroupID);
        _shares.Apply(expense.Shares, await _shares.Resolve(dto.Shares, expense.Amount, expense.UserID, expense.ExpensesGroupID));

        // gasto y saldo se guardan juntos: si algo falla, no se aplica ninguno
        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();
        await _balance.Add(expense.AccountID, expense.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Created Expense with ID {Id} for user {UserId}", expense.ID, expense.UserID);

        return _mapper.Map<ExpenseReadDto>(expense);
    }

    public async Task<ExpenseReadDto> Update(int ID, ExpenseUpdateDto dto)
    {
        var expense = await _context.Expenses
            .Include(x => x.Shares)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.", Texts.ExpenseNotFound);

        _validator.EnsureOwner(expense);

        var previousEffect = expense.BalanceEffect;
        var previousAccountID = expense.AccountID;
        var previousGroupID = expense.ExpensesGroupID;

        // los campos que no se envían conservan su valor
        expense.Amount = BalanceService.RoundToCents(dto.Amount ?? expense.Amount);
        expense.Description = dto.Description ?? expense.Description;
        expense.MovementDate = dto.MovementDate ?? expense.MovementDate;
        expense.CurrencyID = dto.CurrencyID ?? expense.CurrencyID;
        expense.CategoryID = dto.CategoryID ?? expense.CategoryID;
        expense.PaymentMethodID = dto.PaymentMethodID ?? expense.PaymentMethodID;
        expense.AccountID = dto.AccountID ?? expense.AccountID;
        expense.ExpensesGroupID = dto.ExpensesGroupID ?? expense.ExpensesGroupID;

        await _validator.Validate(expense, expense.ExpensesGroupID);
        var previousShares = expense.ExpensesGroupID == previousGroupID ? expense.Shares.ToDictionary(x => x.UserID, x => x.Amount) : null;
        _shares.Apply(expense.Shares, await _shares.Resolve(dto.Shares, expense.Amount, expense.UserID, expense.ExpensesGroupID, previousShares));

        await using var transaction = await _context.Database.BeginTransactionAsync();

        await _context.SaveChangesAsync();
        await _balance.Replace(previousAccountID, previousEffect, expense.AccountID, expense.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Updated Expense with ID {Id}", ID);

        return _mapper.Map<ExpenseReadDto>(expense);
    }

    public async Task Delete(int ID)
    {
        var expense = await _context.Expenses
            .Include(x => x.Shares)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.", Texts.ExpenseNotFound);

        _validator.EnsureOwner(expense);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        _context.ExpenseShares.RemoveRange(expense.Shares);
        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync();
        await _balance.Add(expense.AccountID, -expense.BalanceEffect);

        await transaction.CommitAsync();

        _logger.LogInformation("Deleted Expense with ID {Id}", ID);
    }
    #endregion
}
