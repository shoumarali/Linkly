using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class UserOtpConfiguration : IEntityTypeConfiguration<UserOtp>
{
    public void Configure(EntityTypeBuilder<UserOtp> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).UseIdentityColumn();
        
        builder.Property(u => u.OtpHash).IsRequired();
        builder.Property(u => u.CreatedAtUtc).IsRequired();
        builder.Property(u => u.ExpiresAtUtc).IsRequired();
        builder.Property(u => u.IsUsed).IsRequired().HasDefaultValue(false);
        builder.Property(u => u.Purpose).IsRequired();
        
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(u => u.UserId).IsRequired();
        builder.HasIndex(u => new { u.UserId, u.IsUsed, u.ExpiresAtUtc });

    }
}