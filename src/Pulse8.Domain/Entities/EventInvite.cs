using Pulse8.Domain.Common;

namespace Pulse8.Domain.Entities;

public class EventInvite : SimpleEntity
{
    public Guid EventId { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid CreatedByUserId { get; set; }
    
    public string Token { get; set; } = string.Empty; // Token único para o link
    public string Email { get; set; } = string.Empty; // Email opcional do convidado
    public string? InviteMessage { get; set; } // Mensagem personalizada
    
    public InviteStatus Status { get; set; } = InviteStatus.Pending;
    public DateTime ExpiresAt { get; set; } // Data de expiração
    public DateTime? AcceptedAt { get; set; }
    public Guid? AcceptedByUserId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual Event Event { get; set; } = null!;
    public virtual Organization Organization { get; set; } = null!;
    public virtual User CreatedBy { get; set; } = null!;
    public virtual User? AcceptedBy { get; set; }
}

public enum InviteStatus
{
    Pending,    // Aguardando aceitação
    Accepted,   // Aceito
    Expired,    // Expirado
    Cancelled   // Cancelado pelo admin
}



