using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pulse8.Domain.Entities;

namespace Pulse8.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);
        
        // Configurar propriedades básicas
        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(e => e.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(e => e.Phone)
            .HasMaxLength(20);
            
        builder.Property(e => e.Document)
            .HasMaxLength(20);
            
        builder.Property(e => e.ProfilePicture)
            .HasMaxLength(500);
        
        // Configurar campos OAuth
        builder.Property(e => e.OAuthProvider)
            .HasMaxLength(100);
            
        builder.Property(e => e.OAuthId)
            .HasMaxLength(255);
            
        builder.Property(e => e.OAuthEmail)
            .HasMaxLength(255);
            
        builder.Property(e => e.Status)
            .HasConversion<int>();
            
        // Configurar índices
        builder.HasIndex(e => e.Email).IsUnique();
        // Índice único para Document (CPF/CNPJ) - permite múltiplos valores vazios, mas garante unicidade para valores não vazios
        builder.HasIndex(e => e.Document)
            .HasFilter("\"Document\" IS NOT NULL AND \"Document\" != ''")
            .IsUnique();
        
        // Índice composto para busca OAuth
        builder.HasIndex(e => new { e.OAuthProvider, e.OAuthId })
            .HasFilter("\"OAuthProvider\" IS NOT NULL AND \"OAuthId\" IS NOT NULL");
        
        // Índice para OAuthEmail
        builder.HasIndex(e => e.OAuthEmail)
            .HasFilter("\"OAuthEmail\" IS NOT NULL");
        
        // Configurar relacionamentos
        builder.HasMany(e => e.UserOrganizations)
            .WithOne(uo => uo.User)
            .HasForeignKey(uo => uo.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(e => e.Promoters)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
