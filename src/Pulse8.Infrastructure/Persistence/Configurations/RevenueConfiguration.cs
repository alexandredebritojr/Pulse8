using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class RevenueConfiguration : IEntityTypeConfiguration<Revenue>
{
    public void Configure(EntityTypeBuilder<Revenue> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Source)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Amount)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(e => e.Reference)
            .HasMaxLength(100);
            
        builder.Property(e => e.Notes)
            .HasMaxLength(1000);
        
        // Relationships
        builder.HasOne(e => e.Event)
            .WithMany(e => e.Revenues)
            .HasForeignKey(e => e.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.Organization)
            .WithMany(o => o.Revenues)
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}