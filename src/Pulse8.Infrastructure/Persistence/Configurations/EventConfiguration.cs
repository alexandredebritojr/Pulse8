using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(1000);
            
        builder.Property(e => e.Location)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Address)
            .IsRequired()
            .HasMaxLength(300);
            
        builder.Property(e => e.City)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.State)
            .IsRequired()
            .HasMaxLength(2);
            
        builder.Property(e => e.Capacity)
            .IsRequired();
            
        builder.Property(e => e.StartDate)
            .IsRequired();
            
        builder.Property(e => e.EndDate)
            .IsRequired();
            
        builder.Property(e => e.Status)
            .HasConversion<int>();
            
        builder.Property(e => e.TicketPrice)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(e => e.TotalBudget)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(e => e.TotalCost)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(e => e.ImageUrl)
            .HasMaxLength(500);
            
        builder.Property(e => e.BannerUrl)
            .HasMaxLength(500);
            
        builder.Property(e => e.Website)
            .HasMaxLength(200);
            
        builder.Property(e => e.SocialMedia)
            .HasMaxLength(200);
            
        //builder.Property(e => e.CreatedBy)
        //    .HasMaxLength(100);
            
        //builder.Property(e => e.UpdatedBy)
        //    .HasMaxLength(100);
            
        // Relationships
        builder.HasOne(e => e.Organization)
            .WithMany(o => o.Events)
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.Expenses)
            .WithOne(ex => ex.Event)
            .HasForeignKey(ex => ex.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.Revenues)
            .WithOne(r => r.Event)
            .HasForeignKey(r => r.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.Schedules)
            .WithOne(s => s.Event)
            .HasForeignKey(s => s.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.Promoters)
            .WithOne(p => p.Event)
            .HasForeignKey(p => p.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.Guests)
            .WithOne(g => g.Event)
            .HasForeignKey(g => g.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.MarketingCampaigns)
            .WithOne(mc => mc.Event)
            .HasForeignKey(mc => mc.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.MarketingAssets)
            .WithOne(ma => ma.Event)
            .HasForeignKey(ma => ma.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.People)
            .WithOne(p => p.Event)
            .HasForeignKey(p => p.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Indexes
        builder.HasIndex(e => e.OrganizationId);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.StartDate);
        builder.HasIndex(e => e.EndDate);
        builder.HasIndex(e => new { e.OrganizationId, e.Status });
    }
}

