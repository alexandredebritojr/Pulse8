using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class MarketingCampaignConfiguration : IEntityTypeConfiguration<MarketingCampaign>
{
    public void Configure(EntityTypeBuilder<MarketingCampaign> builder)
    {
        builder.HasKey(mc => mc.Id);

        builder.Property(mc => mc.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(mc => mc.Description)
            .HasMaxLength(1000);

        builder.Property(mc => mc.Type)
            .HasConversion<int>();

        builder.Property(mc => mc.Status)
            .HasConversion<int>();

        builder.Property(mc => mc.StartDate)
            .IsRequired();

        builder.Property(mc => mc.EndDate)
            .IsRequired();

        builder.Property(mc => mc.CommissionValue)
            .HasColumnType("decimal(18,2)");

        builder.Property(mc => mc.CommissionRate)
            .HasColumnType("decimal(5,2)");

        builder.Property(mc => mc.Budget)
            .HasColumnType("decimal(18,2)");

        builder.Property(mc => mc.Notes)
            .HasMaxLength(1000);

        builder.Property(mc => mc.EventId)
            .IsRequired();

        // Relationships
        builder.HasOne(mc => mc.Event)
            .WithMany(e => e.MarketingCampaigns)
            .HasForeignKey(mc => mc.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(mc => mc.EventId);
        builder.HasIndex(mc => mc.Status);
        builder.HasIndex(mc => mc.Type);
        builder.HasIndex(mc => mc.StartDate);
    }
}

