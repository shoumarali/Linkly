using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class LinkConfiguration : IEntityTypeConfiguration<LinkTable>
{
    public void Configure(EntityTypeBuilder<LinkTable> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).UseIdentityColumn();
        
        builder.Property(l => l.Url).IsRequired().HasMaxLength(500);
        builder.Property(l => l.ShortUrl).IsRequired().HasMaxLength(100);
        
        builder.Property(l => l.UserId).IsRequired();
        builder.Property(l => l.CreatedAt).IsRequired();
        builder.HasIndex(l => l.ShortUrl).IsUnique();
        
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(l => l.UserId);
    }
}