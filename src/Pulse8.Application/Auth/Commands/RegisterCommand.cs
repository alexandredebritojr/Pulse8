using MediatR;
using Pulse8.Application.Common.Models;
using Pulse8.Application.Auth.Models;

namespace Pulse8.Application.Auth.Commands;

public class RegisterCommand : IRequest<Result<RegisterResponse>>
{
    // Dados do Usuário (Etapa 1)
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string UserPhone { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    
    // Dados da Organização (Etapa 2)
    public string OrganizationName { get; set; } = string.Empty;
    public string OrganizationCnpj { get; set; } = string.Empty;
    public string OrganizationAddress { get; set; } = string.Empty;
    public string OrganizationCity { get; set; } = string.Empty;
    public string OrganizationState { get; set; } = string.Empty;
    public string OrganizationZipCode { get; set; } = string.Empty;
    public string OrganizationPhone { get; set; } = string.Empty;
    public string OrganizationEmail { get; set; } = string.Empty;
    
    // Dados específicos para promoter (cadastro via invite)
    public Guid? OrganizationId { get; set; }
    public string? UserType { get; set; } // "promoter", "admin", "organizer"
    
    // Dados OAuth (opcional - usado quando usuário se cadastra via OAuth)
    public string? OAuthProvider { get; set; } // "Google", "Instagram", etc.
    public string? OAuthId { get; set; } // ID do usuário no provedor OAuth
    public string? OAuthEmail { get; set; } // Email do provedor OAuth
}

public class RegisterResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserResponse User { get; set; } = new();
}
