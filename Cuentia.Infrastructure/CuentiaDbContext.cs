using Cuentia.Domain.Models;
using Cuentia.Domain.Models.Common;
using Cuentia.Infrastructure.Configurations;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Cuentia.Infrastructure;

public class CuentiaDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    #region Constructors
    public CuentiaDbContext(DbContextOptions<CuentiaDbContext> options) : base(options) { }
    #endregion

    #region Properties
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<PlannedExpense> PlannedExpenses => Set<PlannedExpense>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<ExpensesGroup> ExpensesGroups => Set<ExpensesGroup>();
    public DbSet<Settlement> Settlements => Set<Settlement>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<LanguageResource> LanguageResources => Set<LanguageResource>();
    #endregion

    #region Public Methods
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        SetUpdatedAt();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        SetUpdatedAt();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
    #endregion

    #region Private Methods & Helpers
    /// <summary>
    /// Actualiza la fecha de modificación (UTC) de las entidades que van a cambiar.
    /// </summary>
    private void SetUpdatedAt()
    {
        foreach (var entry in ChangeTracker.Entries().Where(x => x.State == EntityState.Modified))
        {
            // User hereda de IdentityUser y no de BaseModel
            if (entry.Entity is BaseModel model)
                model.UpdatedAt = DateTime.UtcNow;
            else if (entry.Entity is User user)
                user.UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Override the OnModelCreating method to apply entity configurations for the database context.
    /// </summary>
    /// <param name="builder">The ModelBuilder instance</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // tablas de Identity con el mismo criterio de nombres que el resto
        builder.Entity<User>().ToTable("Users");
        builder.Entity<IdentityRole<int>>().ToTable("Roles");
        builder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");
        builder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");
        builder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");

        builder.ApplyConfiguration(new RoleConfiguration());
        builder.ApplyConfiguration(new UserConfiguration());
        builder.ApplyConfiguration(new ExpenseConfiguration());
        builder.ApplyConfiguration(new CurrencyConfiguration());
        builder.ApplyConfiguration(new CategoryConfiguration());
        builder.ApplyConfiguration(new PaymentMethodConfiguration());
        builder.ApplyConfiguration(new AccountConfiguration());
        builder.ApplyConfiguration(new ExpensesGroupConfiguration());
        builder.ApplyConfiguration(new LanguageConfiguration());
        builder.ApplyConfiguration(new LanguageResourceConfiguration());
        builder.ApplyConfiguration(new TransferConfiguration());
        builder.ApplyConfiguration(new PlannedExpenseConfiguration());
        builder.ApplyConfiguration(new SettlementConfiguration());
    }
    #endregion
}
