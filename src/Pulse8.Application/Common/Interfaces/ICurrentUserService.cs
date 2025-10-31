namespace Pulse8.Application.Common.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
    Guid? OrganizationId { get; }
    bool IsAuthenticated { get; }
}

