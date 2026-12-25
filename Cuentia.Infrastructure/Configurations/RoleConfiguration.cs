using Cuentia.Domain.Constants;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cuentia.Infrastructure.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole<int>>
{
    public void Configure(EntityTypeBuilder<IdentityRole<int>> builder)
    {
        builder.HasData(new IdentityRole<int>
        {
            Id = 1,
            Name = AppRoles.Admin,
            NormalizedName = AppRoles.Admin.ToUpperInvariant(),
            // valor fijo: si cambiara, cada migración detectaría una modificación
            ConcurrencyStamp = "7a0f4f0e-4b0b-4c39-9f1e-0d0c5f1b8a11"
        });
    }
}
