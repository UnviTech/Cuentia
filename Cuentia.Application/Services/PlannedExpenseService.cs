using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Shared.Enums;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class PlannedExpenseService : IPlannedExpenseService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly IMovementValidator _validator;
    private readonly IExpenseService _expenses;
    private readonly ILogger<PlannedExpenseService> _logger;
    #endregion

    #region Constructors
    public PlannedExpenseService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IMovementValidator validator, IExpenseService expenses, ILogger<PlannedExpenseService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _validator = validator;
        _expenses = expenses;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<PlannedExpenseReadDto>> GetAll()
    {
        var userID = _currentUser.ID;
        var planned = await _context.PlannedExpenses
            .Where(x => x.UserID == userID || x.ExpensesGroup!.OwnerID == userID || x.ExpensesGroup.GuestID == userID)
            .OrderBy(x => x.MovementDate).ThenBy(x => x.ID)
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<IEnumerable<PlannedExpenseReadDto>>(planned);
    }

    public async Task<PlannedExpenseReadDto> GetOne(int ID)
    {
        var planned = await Find(ID);

        _validator.EnsureCanRead(planned, planned.ExpensesGroup);

        return _mapper.Map<PlannedExpenseReadDto>(planned);
    }

    public async Task<PlannedExpenseReadDto> Create(PlannedExpenseCreateDto dto)
    {
        var planned = _mapper.Map<PlannedExpense>(dto);
        planned.UserID = _currentUser.ID;
        planned.Amount = BalanceService.RoundToCents(planned.Amount);
        SetDate(planned, planned.MovementDate);

        await _validator.Validate(planned, planned.ExpensesGroupID);

        _context.PlannedExpenses.Add(planned);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created PlannedExpense with ID {Id} for user {UserId}", planned.ID, planned.UserID);

        return _mapper.Map<PlannedExpenseReadDto>(planned);
    }

    public async Task<PlannedExpenseReadDto> Update(int ID, PlannedExpenseUpdateDto dto)
    {
        var planned = await Find(ID);

        _validator.EnsureOwner(planned);

        // los campos que no se envían conservan su valor
        planned.Amount = BalanceService.RoundToCents(dto.Amount ?? planned.Amount);
        planned.Description = dto.Description ?? planned.Description;
        planned.Frequency = dto.Frequency ?? planned.Frequency;
        planned.CurrencyID = dto.CurrencyID ?? planned.CurrencyID;
        planned.CategoryID = dto.CategoryID ?? planned.CategoryID;
        planned.PaymentMethodID = dto.PaymentMethodID ?? planned.PaymentMethodID;
        planned.AccountID = dto.AccountID ?? planned.AccountID;
        planned.ExpensesGroupID = dto.ExpensesGroupID ?? planned.ExpensesGroupID;

        // con la misma fecha se conserva el día elegido: el 28 de febrero puede venir de un día 31
        if (dto.MovementDate is { } date && date.Date != planned.MovementDate)
            SetDate(planned, date);

        await _validator.Validate(planned, planned.ExpensesGroupID);

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated PlannedExpense with ID {Id}", ID);

        return _mapper.Map<PlannedExpenseReadDto>(planned);
    }

    public async Task Delete(int ID)
    {
        var planned = await Find(ID);

        _validator.EnsureOwner(planned);

        _context.PlannedExpenses.Remove(planned);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted PlannedExpense with ID {Id}", ID);
    }

    public async Task<ExpenseReadDto> Pay(int ID, PlannedExpensePayDto dto)
    {
        var planned = await Find(ID);

        // en un grupo paga cualquiera de los dos, aunque el previsto lo creara la otra persona
        _validator.EnsureCanRead(planned, planned.ExpensesGroup);

        if (dto.DueDate!.Value.Date != planned.MovementDate)
            throw new BadRequestException("This date has already been paid or rescheduled.");

        if (dto.AccountID is null && planned.UserID != _currentUser.ID)
            throw new BadRequestException("AccountID is required to pay another member's planned expense.");

        var expense = new ExpenseCreateDto
        {
            Amount = dto.Amount ?? planned.Amount,
            Description = planned.Description,
            MovementDate = dto.MovementDate ?? planned.MovementDate,
            CurrencyID = planned.CurrencyID,
            CategoryID = planned.CategoryID,
            PaymentMethodID = dto.PaymentMethodID ?? planned.PaymentMethodID,
            AccountID = dto.AccountID ?? planned.AccountID,
            ExpensesGroupID = planned.ExpensesGroupID
        };

        if (planned.Frequency.Next(planned.MovementDate, planned.DayOfMonth) is { } next)
            planned.MovementDate = next;
        else
            _context.PlannedExpenses.Remove(planned);

        // comparten contexto: el cambio del previsto se guarda en la misma transacción que el gasto y el saldo
        var paid = await _expenses.Create(expense);

        _logger.LogInformation("Paid PlannedExpense with ID {Id} as Expense {ExpenseId}", ID, paid.ID);

        return paid;
    }
    #endregion

    #region Private Methods & Helpers
    private async Task<PlannedExpense> Find(int ID)
        => await _context.PlannedExpenses
            .Include(x => x.ExpensesGroup)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Planned expense with ID {ID} not found.");

    /// <summary>
    /// Un previsto vence un día, sin hora.
    /// </summary>
    private static void SetDate(PlannedExpense planned, DateTime date)
    {
        planned.MovementDate = date.Date;
        planned.DayOfMonth = date.Day;
    }
    #endregion
}
