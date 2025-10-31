using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class PromoterConfiguration : IEntityTypeConfiguration<Promoter>
{
    public void Configure(EntityTypeBuilder<Promoter> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.PromoterCode)
            .HasMaxLength(50);
            
        builder.Property(e => e.UTMCode)
            .HasMaxLength(100);
        
        builder.Property(e => e.CommissionRate)
            .HasColumnType("decimal(5,2)");
            
        builder.Property(e => e.TotalSales)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(e => e.TotalCommission)
            .HasColumnType("decimal(18,2)");
        
        builder.Property(e => e.Status)
            .HasConversion<int>();
        
        // Relationships
        builder.HasOne(e => e.Event)
            .WithMany(ev => ev.Promoters)
            .HasForeignKey(e => e.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.User)
            .WithMany(u => u.Promoters)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.MarketingCampaign)
            .WithMany(mc => mc.Promoters)
            .HasForeignKey(e => e.MarketingCampaignId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

