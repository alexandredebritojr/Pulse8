using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class UserOrganizationConfiguration : IEntityTypeConfiguration<UserOrganization>
{
    public void Configure(EntityTypeBuilder<UserOrganization> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.HasIndex(e => new { e.UserId, e.OrganizationId })
            .IsUnique()
            .HasDatabaseName("IX_UserOrganizations_UserId_OrganizationId");
        
        builder.Property(e => e.Status)
            .HasConversion<int>();
        
        // Relationships
        builder.HasOne(e => e.User)
            .WithMany(u => u.UserOrganizations)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.Organization)
            .WithMany(o => o.UserOrganizations)
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.Property(e => e.Type)
            .HasConversion<int>();
            
        builder.Property(e => e.Status)
            .HasConversion<int>();
    }
}
