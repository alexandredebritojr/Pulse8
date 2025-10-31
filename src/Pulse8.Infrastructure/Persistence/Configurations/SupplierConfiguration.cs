using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Document)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(s => s.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(s => s.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(s => s.Address)
            .HasMaxLength(500);

        builder.Property(s => s.City)
            .HasMaxLength(100);

        builder.Property(s => s.State)
            .HasMaxLength(50);

        builder.Property(s => s.ZipCode)
            .HasMaxLength(20);

        builder.Property(s => s.PixKey)
            .HasMaxLength(100);

        builder.Property(s => s.BankAccount)
            .HasMaxLength(100);

        builder.Property(s => s.Notes)
            .HasMaxLength(1000);

        builder.Property(s => s.Status)
            .HasConversion<int>();

        builder.Property(s => s.OrganizationId)
            .IsRequired();

        // Relationships
        builder.HasOne(s => s.Organization)
            .WithMany(o => o.Suppliers)
            .HasForeignKey(s => s.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(s => s.OrganizationId);
        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => s.Document);
        builder.HasIndex(s => s.Email);
    }
}

