using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Domain.Models.Common;
using Cuentia.Infrastructure;
using Cuentia.Shared;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;

namespace Cuentia.Application.Services;

public class MovementValidator : IMovementValidator
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly ICurrentUserService _currentUser;
    #endregion

    #region Constructors
    public MovementValidator(CuentiaDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }
    #endregion

    #region Public Methods
    public async Task Validate(Movement movement, int? expensesGroupID)
    {
        // la base de datos guarda dos decimales: un importe menor que un céntimo quedaría en cero
        if (movement.Amount < 0.01m)
            throw new BadRequestException("Amount must be greater than zero.", Texts.AmountNotPositive);

        if (movement.MovementDate == default)
            throw new BadRequestException("MovementDate is required.", Texts.DateRequired);

        var currencyExists = await _context.Currencies.AnyAsync(x => x.ID == movement.CurrencyID);
        if (!currencyExists) throw new NotFoundException($"Currency with ID {movement.CurrencyID} not found.", Texts.CurrencyNotFound);

        var categoryExists = await _context.Categories.AnyAsync(x => x.ID == movement.CategoryID);
        if (!categoryExists) throw new NotFoundException($"Category with ID {movement.CategoryID} not found.", Texts.CategoryNotFound);

        var paymentMethodExists = await _context.PaymentMethods.AnyAsync(x => x.ID == movement.PaymentMethodID);
        if (!paymentMethodExists) throw new NotFoundException($"PaymentMethod with ID {movement.PaymentMethodID} not found.", Texts.PaymentMethodNotFound);

        var account = await _context.Accounts.Include(x => x.Currency).AsNoTracking().FirstOrDefaultAsync(x => x.ID == movement.AccountID)
            ?? throw new NotFoundException($"Account with ID {movement.AccountID} not found.", Texts.AccountNotFound);
        if (account.UserID != movement.UserID)
            throw new ForbiddenException("The account belongs to another user.", Texts.AccountOfAnotherUser);

        // el saldo está en la moneda de la cuenta: sumar o restar otra moneda lo falsearía
        if (account.CurrencyID != movement.CurrencyID)
            throw new BadRequestException($"The account uses {account.Currency!.CodeISO}. Enter the amount in that currency.", Texts.MovementCurrencyMismatch);

        if (expensesGroupID is null)
            return;

        var group = await _context.ExpensesGroups.AsNoTracking().FirstOrDefaultAsync(x => x.ID == expensesGroupID)
            ?? throw new NotFoundException($"Expenses group with ID {expensesGroupID} not found.", Texts.GroupNotFound);
        if (group.OwnerID != movement.UserID && group.GuestID != movement.UserID)
            throw new ForbiddenException("You are not a member of this group.", Texts.GroupNotMember);
    }

    public decimal? ResolvePartnerShare(decimal? partnerShare, decimal amount, int? expensesGroupID)
    {
        if (expensesGroupID is null)
            return null;

        var share = partnerShare is { } value ? BalanceService.RoundToCents(value) : ExpenseSplit.Half(amount);
        if (share > amount)
            throw new BadRequestException("PartnerShare cannot be greater than the amount.", Texts.PartnerShareTooHigh);

        return share;
    }

    public void EnsureCanRead(Movement movement, ExpensesGroup? group)
    {
        var userID = _currentUser.ID;

        if (movement.UserID != userID && group?.OwnerID != userID && group?.GuestID != userID)
            throw new ForbiddenException("The movement belongs to another user.", Texts.MovementOfAnotherUser);
    }

    public void EnsureOwner(Movement movement)
    {
        if (movement.UserID != _currentUser.ID)
            throw new ForbiddenException("The movement belongs to another user.", Texts.MovementOfAnotherUser);
    }
    #endregion
}
