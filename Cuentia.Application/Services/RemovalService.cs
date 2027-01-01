using Cuentia.Application.Interfaces;
using Cuentia.Infrastructure;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;

namespace Cuentia.Application.Services;

public class RemovalService : IRemovalService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    #endregion

    #region Constructors
    public RemovalService(CuentiaDbContext context) => _context = context;
    #endregion

    #region Public Methods
    public async Task RemoveGroup(int groupID)
    {
        var now = DateTime.UtcNow;
        var deletedUsers = await _context.GroupMembers
            .Where(x => x.ExpensesGroupID == groupID && x.User!.UserName == null)
            .Select(x => x.UserID)
            .ToListAsync();

        // el saldo no cambia: el dinero salió de la cuenta igual
        await _context.ExpenseShares.Where(x => x.Expense!.ExpensesGroupID == groupID).ExecuteDeleteAsync();
        await _context.Expenses.Where(x => x.ExpensesGroupID == groupID)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.ExpensesGroupID, (int?)null).SetProperty(x => x.UpdatedAt, now));
        await _context.PlannedExpenseShares.Where(x => x.PlannedExpense!.ExpensesGroupID == groupID).ExecuteDeleteAsync();
        await _context.PlannedExpenses.Where(x => x.ExpensesGroupID == groupID)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.ExpensesGroupID, (int?)null).SetProperty(x => x.UpdatedAt, now));
        await _context.Transfers.Where(x => x.ExpensesGroupID == groupID || x.Settlement!.ExpensesGroupID == groupID)
            .ExecuteUpdateAsync(set => set
                .SetProperty(x => x.ExpensesGroupID, (int?)null)
                .SetProperty(x => x.SettlementID, (int?)null)
                .SetProperty(x => x.UpdatedAt, now));

        await _context.SettlementReceipts.Where(x => x.Settlement!.ExpensesGroupID == groupID).ExecuteDeleteAsync();
        await _context.Settlements.Where(x => x.ExpensesGroupID == groupID).ExecuteDeleteAsync();
        await _context.GroupMembers.Where(x => x.ExpensesGroupID == groupID).ExecuteDeleteAsync();
        await _context.ExpensesGroups.Where(x => x.ID == groupID).ExecuteDeleteAsync();

        // lo que se guardaba de ellos era solo por este grupo
        foreach (var userID in deletedUsers)
            await RemoveUser(userID);
    }

    public async Task RemoveUser(int userID)
    {
        var now = DateTime.UtcNow;

        await _context.PlannedExpenseShares.Where(x => x.PlannedExpense!.UserID == userID).ExecuteDeleteAsync();
        await _context.PlannedExpenses.Where(x => x.UserID == userID).ExecuteDeleteAsync();

        // el comprobante puede enseñar su nombre y su cuenta, y la transferencia de la otra persona lleva su nombre
        await _context.SettlementReceipts.Where(x => x.Settlement!.PayerID == userID || x.Settlement.PayeeID == userID).ExecuteDeleteAsync();
        await _context.Settlements.Where(x => x.ReceiptContentType != null && (x.PayerID == userID || x.PayeeID == userID))
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.ReceiptContentType, (string?)null).SetProperty(x => x.UpdatedAt, now));
        await _context.Transfers.Where(x => x.UserID == userID).ExecuteDeleteAsync();
        await _context.Transfers.Where(x => x.Settlement!.PayerID == userID)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.Sender, Texts.DeletedUser).SetProperty(x => x.UpdatedAt, now));
        await _context.Transfers.Where(x => x.Settlement!.PayeeID == userID)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.Addressee, Texts.DeletedUser).SetProperty(x => x.UpdatedAt, now));

        // los gastos de grupo se quedan: de ellos depende el saldo de los demás
        await _context.Expenses.Where(x => x.UserID == userID && x.ExpensesGroupID == null).ExecuteDeleteAsync();
        await _context.Accounts.Where(x => x.UserID == userID && !x.Expenses.Any()).ExecuteDeleteAsync();
        await _context.Accounts.Where(x => x.UserID == userID)
            .ExecuteUpdateAsync(set => set
                .SetProperty(x => x.AccountName, "")
                // no se puede repetir
                .SetProperty(x => x.IBAN, x => "deleted-" + x.ID)
                .SetProperty(x => x.Provider, "")
                .SetProperty(x => x.Amount, 0)
                .SetProperty(x => x.UpdatedAt, now));

        await _context.GroupMembers
            .Where(x => x.UserID == userID
                && !x.ExpensesGroup!.Expenses.Any(e => e.UserID == userID || e.Shares.Any(s => s.UserID == userID))
                && !x.ExpensesGroup.Settlements.Any(s => s.PayerID == userID || s.PayeeID == userID)
                && !_context.PlannedExpenseShares.Any(s => s.UserID == userID && s.PlannedExpense!.ExpensesGroupID == x.ExpensesGroupID))
            .ExecuteDeleteAsync();

        if (!await _context.GroupMembers.AnyAsync(x => x.UserID == userID))
        {
            // las tablas de Identity van en cascada
            await _context.Users.Where(x => x.Id == userID).ExecuteDeleteAsync();
            return;
        }

        await _context.UserRoles.Where(x => x.UserId == userID).ExecuteDeleteAsync();
        await _context.UserClaims.Where(x => x.UserId == userID).ExecuteDeleteAsync();
        await _context.UserLogins.Where(x => x.UserId == userID).ExecuteDeleteAsync();
        await _context.UserTokens.Where(x => x.UserId == userID).ExecuteDeleteAsync();
        await _context.Users.Where(x => x.Id == userID)
            .ExecuteUpdateAsync(set => set
                .SetProperty(x => x.UserName, (string?)null)
                .SetProperty(x => x.NormalizedUserName, (string?)null)
                .SetProperty(x => x.Email, (string?)null)
                .SetProperty(x => x.NormalizedEmail, (string?)null)
                .SetProperty(x => x.PhoneNumber, (string?)null)
                .SetProperty(x => x.PasswordHash, (string?)null)
                .SetProperty(x => x.SecurityStamp, (string?)null)
                .SetProperty(x => x.ConcurrencyStamp, Guid.NewGuid().ToString())
                .SetProperty(x => x.UpdatedAt, now));
    }
    #endregion
}
