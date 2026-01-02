using AutoMapper;
using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(q => q.Token);
        builder.Property(q => q.Token).IsRequired();
        builder.Property(q => q.JwtId).IsRequired();
        builder.Property(q => q.UserId).IsRequired();
        builder.Property(q => q.ExpiryDate).IsRequired();
        builder.Property(q => q.CreatedAtUtc).IsRequired();
        
        builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(q => q.UserId);
    }
}