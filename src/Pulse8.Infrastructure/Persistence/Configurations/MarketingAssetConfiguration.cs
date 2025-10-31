using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class MarketingAssetConfiguration : IEntityTypeConfiguration<MarketingAsset>
{
    public void Configure(EntityTypeBuilder<MarketingAsset> builder)
    {
        builder.HasKey(ma => ma.Id);

        builder.Property(ma => ma.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(ma => ma.Description)
            .HasMaxLength(1000);

        builder.Property(ma => ma.Type)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ma => ma.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(ma => ma.FileSize)
            .IsRequired();

        builder.Property(ma => ma.MimeType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ma => ma.OrganizationId)
            .IsRequired();

        builder.Property(ma => ma.EventId)
            .IsRequired();

        // Relationships
        builder.HasOne(ma => ma.Organization)
            .WithMany(o => o.MarketingAssets)
            .HasForeignKey(ma => ma.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ma => ma.Event)
            .WithMany(e => e.MarketingAssets)
            .HasForeignKey(ma => ma.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(ma => ma.OrganizationId);
        builder.HasIndex(ma => ma.EventId);
        builder.HasIndex(ma => ma.Type);
    }
}

