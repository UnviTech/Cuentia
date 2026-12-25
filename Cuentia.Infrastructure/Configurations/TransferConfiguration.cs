using Cuentia.Domain.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuentia.Infrastructure.Configurations;

public class TransferConfiguration : IEntityTypeConfiguration<Transfer>
{
    public void Configure(EntityTypeBuilder<Transfer> builder)
    {
        builder.ToTable("Transfers");

        builder.HasKey(x => x.ID);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired()
            // si dos peticiones cambian la misma transferencia a la vez, la segunda falla en vez de descuadrar el saldo
            .IsConcurrencyToken();

        builder.Property(x => x.AccountID)
            .IsConcurrencyToken();

        // se guarda como texto para que se entienda al consultar la tabla
        builder.Property(x => x.Direction)
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsConcurrencyToken();

        builder.Property(x => x.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.Addressee)
            .HasMaxLength(55)
            .IsRequired();

        builder.Property(x => x.Sender)
            .HasMaxLength(55)
            .IsRequired();


        builder.HasOne(x => x.ExpensesGroup)
            .WithMany(x => x.Transfers)
            .HasForeignKey(x => x.ExpensesGroupID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Account)
            .WithMany(x => x.Transfers)
            .HasForeignKey(x => x.AccountID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Transfers)
            .HasForeignKey(x => x.CategoryID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.Transfers)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);

        // sin esta relación explícita EF aplicaba borrado en cascada: eliminar una moneda borraba sus movimientos
        builder.HasOne(x => x.Currency)
            .WithMany(x => x.Transfers)
            .HasForeignKey(x => x.CurrencyID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PaymentMethod)
            .WithMany(x => x.Transfers)
            .HasForeignKey(x => x.PaymentMethodID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
