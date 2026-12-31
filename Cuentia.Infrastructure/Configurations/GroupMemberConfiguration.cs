using Cuentia.Domain.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuentia.Infrastructure.Configurations;

public class GroupMemberConfiguration : IEntityTypeConfiguration<GroupMember>
{
    public void Configure(EntityTypeBuilder<GroupMember> builder)
    {
        builder.ToTable("GroupMembers");

        builder.HasKey(x => x.ID);

        // una sola fila por persona, aunque se vaya y vuelva
        builder.HasIndex(x => new { x.ExpensesGroupID, x.UserID })
            .IsUnique();

        // aceptar y retirar una invitación a la vez: gana la primera
        builder.Property(x => x.Status)
            .IsConcurrencyToken();

        builder.HasOne(x => x.ExpensesGroup)
            .WithMany(x => x.Members)
            .HasForeignKey(x => x.ExpensesGroupID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.GroupMemberships)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
