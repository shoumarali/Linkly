using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = "c7daae94-f3f8-4fe2-b8f7-fd1a0b007e23",
                Name = nameof(Roles.Admin),      
                NormalizedName = nameof(Roles.Admin).ToUpper()
            },
            new IdentityRole
            {
                Id = "ebb6bdb4-0280-4f76-87aa-7c88650efcdf",
                Name = nameof(Roles.User),
                NormalizedName = nameof(Roles.User).ToUpper()
            }
        );
    }
}