using Cuentia.Domain.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuentia.Infrastructure.Configurations;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses");

        builder.HasKey(x => x.ID);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired()
            // si dos peticiones cambian el mismo gasto a la vez, la segunda falla en vez de descuadrar el saldo
            .IsConcurrencyToken();

        builder.Property(x => x.AccountID)
            .IsConcurrencyToken();

        builder.Property(x => x.PartnerShare)
            .HasPrecision(18, 2);

        builder.Property(x => x.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.HasOne(x => x.ExpensesGroup)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.ExpensesGroupID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Account)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.AccountID)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(x => x.Category)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.CategoryID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        // sin esta relación explícita EF aplicaba borrado en cascada: eliminar una moneda borraba sus movimientos
        builder.HasOne(x => x.Currency)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.CurrencyID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PaymentMethod)
            .WithMany(x => x.Expenses)
            .HasForeignKey(x => x.PaymentMethodID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
