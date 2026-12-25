using Cuentia.Application.Interfaces;
using Cuentia.Infrastructure;

using Microsoft.EntityFrameworkCore;

namespace Cuentia.Application.Services;

public class BalanceService : IBalanceService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    #endregion

    #region Constructors
    public BalanceService(CuentiaDbContext context) => _context = context;
    #endregion

    #region Public Methods
    /// <remarks>
    /// Lo calcula SQL Server, no la aplicación: dos movimientos simultáneos no se pisan.
    /// El saldo puede quedar en negativo, como en una cuenta en descubierto.
    /// </remarks>
    public async Task Add(int accountID, decimal amount)
    {
        if (amount == 0)
            return;

        await _context.Accounts
            .Where(x => x.ID == accountID)
            .ExecuteUpdateAsync(set => set
                .SetProperty(x => x.Amount, x => x.Amount + amount)
                .SetProperty(x => x.UpdatedAt, DateTime.UtcNow));
    }

    public async Task Replace(int previousAccountID, decimal previousEffect, int accountID, decimal effect)
    {
        if (previousAccountID == accountID)
        {
            await Add(accountID, effect - previousEffect);
            return;
        }

        await Add(previousAccountID, -previousEffect);
        await Add(accountID, effect);
    }

    /// <summary>
    /// Redondea a los dos decimales que guarda la base de datos, para aplicar al saldo lo mismo que se registra.
    /// </summary>
    public static decimal RoundToCents(decimal amount) => decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
    #endregion
}
