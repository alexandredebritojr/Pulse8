using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class MarketingPostConfiguration : IEntityTypeConfiguration<MarketingPost>
{
    public void Configure(EntityTypeBuilder<MarketingPost> builder)
    {
        builder.HasKey(mp => mp.Id);

        builder.Property(mp => mp.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(mp => mp.Platform)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(mp => mp.Status)
            .HasConversion<int>();

        builder.Property(mp => mp.MarketingCampaignId)
            .IsRequired();

        // Relationships
        builder.HasOne(mp => mp.MarketingCampaign)
            .WithMany(mc => mc.MarketingPosts)
            .HasForeignKey(mp => mp.MarketingCampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(mp => mp.MarketingCampaignId);
        builder.HasIndex(mp => mp.Status);
        builder.HasIndex(mp => mp.Platform);
        builder.HasIndex(mp => mp.ScheduledDate);
    }
}

