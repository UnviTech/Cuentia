using Cuentia.Domain.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuentia.Infrastructure.Configurations;

public class SettlementConfiguration : IEntityTypeConfiguration<Settlement>
{
    public void Configure(EntityTypeBuilder<Settlement> builder)
    {
        builder.ToTable("Settlements");

        builder.HasKey(x => x.ID);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ReceiptContentType)
            .HasMaxLength(20);

        builder.HasOne(x => x.ExpensesGroup)
            .WithMany(x => x.Settlements)
            .HasForeignKey(x => x.ExpensesGroupID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Payer)
            .WithMany()
            .HasForeignKey(x => x.PayerID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Payee)
            .WithMany()
            .HasForeignKey(x => x.PayeeID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
