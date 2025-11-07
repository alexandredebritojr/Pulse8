using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class EventInviteConfiguration : IEntityTypeConfiguration<EventInvite>
{
    public void Configure(EntityTypeBuilder<EventInvite> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Token)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(255)
            .HasDefaultValue(string.Empty);
            
        builder.Property(e => e.InviteMessage)
            .HasMaxLength(1000);
            
        builder.Property(e => e.Status)
            .HasConversion<int>()
            .IsRequired()
            .HasDefaultValue(InviteStatus.Pending);
            
        builder.Property(e => e.ExpiresAt)
            .IsRequired();
            
        // Relationships
        builder.HasOne(e => e.Event)
            .WithMany(ev => ev.EventInvites)
            .HasForeignKey(e => e.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.Organization)
            .WithMany()
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.CreatedBy)
            .WithMany()
            .HasForeignKey(e => e.CreatedByUserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.AcceptedBy)
            .WithMany()
            .HasForeignKey(e => e.AcceptedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
            
        // Indexes
        builder.HasIndex(e => e.EventId);
        builder.HasIndex(e => e.OrganizationId);
        builder.HasIndex(e => e.Token)
            .IsUnique();
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.ExpiresAt);
        builder.HasIndex(e => e.Email);
    }
}


