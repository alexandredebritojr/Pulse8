using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(1000);
            
        builder.Property(e => e.Amount)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(e => e.InvoiceNumber)
            .HasMaxLength(50);
            
        builder.Property(e => e.Notes)
            .HasMaxLength(1000);
        
        builder.Property(e => e.Status)
            .HasConversion<int>();
            
        builder.Property(e => e.Type)
            .HasConversion<int>();
        
        // Relationships
        builder.HasOne(e => e.Event)
            .WithMany(e => e.Expenses)
            .HasForeignKey(e => e.EventId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(e => e.Supplier)
            .WithMany(s => s.Expenses)
            .HasForeignKey(e => e.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);
            
        builder.HasOne(e => e.Organization)
            .WithMany(o => o.Expenses)
            .HasForeignKey(e => e.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

