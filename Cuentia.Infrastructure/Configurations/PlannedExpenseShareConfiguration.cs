using Cuentia.Domain.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuentia.Infrastructure.Configurations;

public class PlannedExpenseShareConfiguration : IEntityTypeConfiguration<PlannedExpenseShare>
{
    public void Configure(EntityTypeBuilder<PlannedExpenseShare> builder)
    {
        builder.ToTable("PlannedExpenseShares");

        builder.HasKey(x => x.ID);

        builder.HasIndex(x => new { x.PlannedExpenseID, x.UserID })
            .IsUnique();

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2)
            .IsRequired()
            // si dos peticiones cambian el mismo reparto a la vez, la segunda falla en vez de mezclarlos
            .IsConcurrencyToken();

        builder.HasOne(x => x.PlannedExpense)
            .WithMany(x => x.Shares)
            .HasForeignKey(x => x.PlannedExpenseID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
