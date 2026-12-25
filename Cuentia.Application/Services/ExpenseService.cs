using Cuentia.Application.DTOs.Expense;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;

using AutoMapper;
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
    private readonly ILogger<ExpenseService> _logger;
    #endregion

    #region Constructors
    public ExpenseService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IMovementValidator validator, ILogger<ExpenseService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _validator = validator;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<ExpenseReadDto>> GetAll()
        => _mapper.Map<IEnumerable<ExpenseReadDto>>(await _context.Expenses.Where(x => x.UserID == _currentUser.ID).AsNoTracking().ToListAsync());

    public async Task<ExpenseReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var expense = await _context.Expenses
            .Include(x => x.User)
            .Include(x => x.Currency)
            .Include(x => x.Category)
            .Include(x => x.PaymentMethod)
            .Include(x => x.Account)
            .Include(x => x.ExpensesGroup)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.");

        _validator.EnsureCanRead(expense, expense.ExpensesGroup);

        var dto = _mapper.Map<ExpenseReadWithRelationsDto>(expense);

        // el IBAN y el saldo son privados aunque el movimiento se comparta en un grupo
        if (expense.UserID != _currentUser.ID)
            dto.Account = null;

        return dto;
    }

    public async Task<ExpenseReadDto> GetOne(int ID)
    {
        var expense = await _context.Expenses
            .Include(x => x.ExpensesGroup)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.");

        _validator.EnsureCanRead(expense, expense.ExpensesGroup);

        return _mapper.Map<ExpenseReadDto>(expense);
    }

    public async Task<ExpenseReadDto> Create(ExpenseCreateDto dto)
    {
        var expense = _mapper.Map<Expense>(dto);
        expense.UserID = _currentUser.ID;

        await _validator.Validate(expense, expense.ExpensesGroupID);

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created Expense with ID {Id} for user {UserId}", expense.ID, expense.UserID);

        return _mapper.Map<ExpenseReadDto>(expense);
    }

    public async Task<ExpenseReadDto> Update(int ID, ExpenseUpdateDto dto)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.");

        _validator.EnsureOwner(expense);

        // los campos que no se envían conservan su valor
        expense.Amount = dto.Amount ?? expense.Amount;
        expense.Description = dto.Description ?? expense.Description;
        expense.MovementDate = dto.MovementDate ?? expense.MovementDate;
        expense.CurrencyID = dto.CurrencyID ?? expense.CurrencyID;
        expense.CategoryID = dto.CategoryID ?? expense.CategoryID;
        expense.PaymentMethodID = dto.PaymentMethodID ?? expense.PaymentMethodID;
        expense.AccountID = dto.AccountID ?? expense.AccountID;
        expense.ExpensesGroupID = dto.ExpensesGroupID ?? expense.ExpensesGroupID;

        await _validator.Validate(expense, expense.ExpensesGroupID);

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated Expense with ID {Id}", ID);

        return _mapper.Map<ExpenseReadDto>(expense);
    }

    public async Task Delete(int ID)
    {
        var expense = await _context.Expenses
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Expense with ID {ID} not found.");

        _validator.EnsureOwner(expense);

        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted Expense with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers

    #endregion
}
