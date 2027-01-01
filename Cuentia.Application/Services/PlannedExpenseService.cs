using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.PlannedExpense;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;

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
    private readonly IShareService _shares;
    private readonly IGroupAccessService _groups;
    private readonly IExpenseService _expenses;
    private readonly ILogger<PlannedExpenseService> _logger;
    #endregion

    #region Constructors
    public PlannedExpenseService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IMovementValidator validator, IShareService shares, IGroupAccessService groups, IExpenseService expenses, ILogger<PlannedExpenseService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _validator = validator;
        _shares = shares;
        _groups = groups;
        _expenses = expenses;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<PlannedExpenseReadDto>> GetAll()
    {
        var userID = _currentUser.ID;
        var planned = await _context.PlannedExpenses
            .Where(x => x.UserID == userID || x.ExpensesGroup!.Members.Any(m => m.UserID == userID && m.Status == GroupMemberStatus.Active))
            .Include(x => x.Shares)
            .OrderBy(x => x.MovementDate).ThenBy(x => x.ID)
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<IEnumerable<PlannedExpenseReadDto>>(planned);
    }

    public async Task<PlannedExpenseReadDto> GetOne(int ID)
    {
        var planned = await Find(ID);

        await _validator.EnsureCanRead(planned, planned.ExpensesGroupID);

        return _mapper.Map<PlannedExpenseReadDto>(planned);
    }

    public async Task<PlannedExpenseReadDto> Create(PlannedExpenseCreateDto dto)
    {
        var planned = _mapper.Map<PlannedExpense>(dto);
        planned.UserID = _currentUser.ID;
        planned.Amount = BalanceService.RoundToCents(planned.Amount);
        SetDate(planned, planned.MovementDate);

        await _validator.Validate(planned, planned.ExpensesGroupID);
        _shares.Apply(planned.Shares, await _shares.Resolve(dto.Shares, planned.Amount, planned.UserID, planned.ExpensesGroupID));

        _context.PlannedExpenses.Add(planned);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created PlannedExpense with ID {Id} for user {UserId}", planned.ID, planned.UserID);

        return _mapper.Map<PlannedExpenseReadDto>(planned);
    }

    public async Task<PlannedExpenseReadDto> Update(int ID, PlannedExpenseUpdateDto dto)
    {
        var planned = await Find(ID);

        _validator.EnsureOwner(planned);

        var previousGroupID = planned.ExpensesGroupID;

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
        var previousShares = planned.ExpensesGroupID == previousGroupID ? await ActiveShares(planned) : null;
        _shares.Apply(planned.Shares, await _shares.Resolve(dto.Shares, planned.Amount, planned.UserID, planned.ExpensesGroupID, previousShares));

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated PlannedExpense with ID {Id}", ID);

        return _mapper.Map<PlannedExpenseReadDto>(planned);
    }

    public async Task Delete(int ID)
    {
        var planned = await Find(ID);

        _validator.EnsureOwner(planned);

        Remove(planned);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted PlannedExpense with ID {Id}", ID);
    }

    public async Task<ExpenseReadDto> Pay(int ID, PlannedExpensePayDto dto)
    {
        var planned = await Find(ID);

        // en un grupo paga cualquiera, aunque el previsto lo creara otro miembro
        await _validator.EnsureCanRead(planned, planned.ExpensesGroupID);

        if (dto.DueDate!.Value.Date != planned.MovementDate)
            throw new BadRequestException("This date has already been paid or rescheduled.", Texts.PlannedAlreadyPaid);

        // si no, se podría confirmar un mes tras otro. Las 14 horas son por los países que van por delante: allí ya es ese día
        if (planned.Frequency != ExpenseFrequency.Once && planned.MovementDate > DateTime.UtcNow.AddHours(14).Date)
            throw new BadRequestException("A recurring planned expense cannot be paid before its date.", Texts.PlannedNotDue);

        if (dto.AccountID is null && planned.UserID != _currentUser.ID)
            throw new BadRequestException("AccountID is required to pay another member's planned expense.", Texts.PlannedAccountRequired);

        var amount = BalanceService.RoundToCents(dto.Amount ?? planned.Amount);
        var expense = new ExpenseCreateDto
        {
            Amount = amount,
            Shares = await SharesToPay(planned, amount),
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
            Remove(planned);

        // comparten contexto: el cambio del previsto se guarda en la misma transacción que el gasto y el saldo
        var paid = await _expenses.Create(expense);

        _logger.LogInformation("Paid PlannedExpense with ID {Id} as Expense {ExpenseId}", ID, paid.ID);

        return paid;
    }
    #endregion

    #region Private Methods & Helpers
    private async Task<PlannedExpense> Find(int ID)
        => await _context.PlannedExpenses
            .Include(x => x.Shares)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Planned expense with ID {ID} not found.", Texts.PlannedNotFound);

    /// <summary>
    /// Lo previsto aún no se ha pagado: a quien ya se fue del grupo no le toca nada, y su parte se la reparten los demás.
    /// </summary>
    private async Task<Dictionary<int, decimal>> ActiveShares(PlannedExpense planned)
    {
        if (planned.ExpensesGroupID is null)
            return [];

        var members = await _groups.ActiveMembers(planned.ExpensesGroupID.Value);
        return planned.Shares.Where(x => members.Contains(x.UserID) && x.Amount > 0).ToDictionary(x => x.UserID, x => x.Amount);
    }

    private void Remove(PlannedExpense planned)
    {
        _context.PlannedExpenseShares.RemoveRange(planned.Shares);
        _context.PlannedExpenses.Remove(planned);
    }

    /// <summary>
    /// A cada uno le toca lo previsto, pague quien pague. Si se paga otro importe, se mantiene la proporción.
    /// </summary>
    private async Task<List<ShareDto>?> SharesToPay(PlannedExpense planned, decimal amount)
    {
        if (planned.ExpensesGroupID is null)
            return null;

        var shares = await ActiveShares(planned);
        if (shares.Count == 0)
            return null;

        return ExpenseSplit.Rescale(shares, planned.UserID, amount, _currentUser.ID)
            .Select(x => new ShareDto { UserID = x.Key, Amount = x.Value })
            .ToList();
    }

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
