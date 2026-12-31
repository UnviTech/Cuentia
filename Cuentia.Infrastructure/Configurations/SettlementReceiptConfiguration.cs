using Cuentia.Domain.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuentia.Infrastructure.Configurations;

public class SettlementReceiptConfiguration : IEntityTypeConfiguration<SettlementReceipt>
{
    public void Configure(EntityTypeBuilder<SettlementReceipt> builder)
    {
        builder.ToTable("SettlementReceipts");

        builder.HasKey(x => x.ID);

        builder.Property(x => x.Content)
            .IsRequired();

        builder.HasOne(x => x.Settlement)
            .WithOne(x => x.Receipt)
            .HasForeignKey<SettlementReceipt>(x => x.SettlementID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
