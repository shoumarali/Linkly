using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class OtpRequestTokenConfiguration: IEntityTypeConfiguration<OtpRequestToken>
{
    public void Configure(EntityTypeBuilder<OtpRequestToken> builder)
    {
        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).ValueGeneratedOnAdd();
     
        builder.Property(q => q.UserId).IsRequired();
        builder.Property(q => q.ExpiresAtUtc).IsRequired();
        builder.Property(q => q.CreatedAtUtc).IsRequired();
        builder.Property(q => q.Token).IsRequired();
        
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.ExpiresAtUtc);
        builder.HasIndex(x => x.Token).IsUnique();
        
        builder.HasQueryFilter(q => q.ExpiresAtUtc > DateTime.UtcNow);
        
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}