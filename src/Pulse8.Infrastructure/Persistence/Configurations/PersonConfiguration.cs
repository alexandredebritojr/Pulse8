using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(p => p.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.Document)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.PixKey)
            .HasMaxLength(100);

        builder.Property(p => p.Address)
            .HasMaxLength(500);

        builder.Property(p => p.City)
            .HasMaxLength(100);

        builder.Property(p => p.State)
            .HasMaxLength(50);

        builder.Property(p => p.ZipCode)
            .HasMaxLength(20);

        builder.Property(p => p.ProfilePicture)
            .HasMaxLength(500);

        builder.Property(p => p.Role)
            .HasMaxLength(100);

        builder.Property(p => p.Status)
            .HasConversion<int>();

        builder.Property(p => p.OrganizationId)
            .IsRequired();

        builder.Property(p => p.EventId)
            .IsRequired();

        // Relationships
        builder.HasOne(p => p.Organization)
            .WithMany(o => o.People)
            .HasForeignKey(p => p.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Event)
            .WithMany(e => e.People)
            .HasForeignKey(p => p.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(p => p.OrganizationId);
        builder.HasIndex(p => p.EventId);
        builder.HasIndex(p => p.Status);
        builder.HasIndex(p => p.Email);
        builder.HasIndex(p => p.Document);
    }
}