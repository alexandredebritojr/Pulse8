using Microsoft.AspNetCore.Http;
using Pulse8.Application.Common.Interfaces;

namespace Pulse8.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value;
    
    public string? UserName => _httpContextAccessor.HttpContext?.User?.FindFirst("name")?.Value;
    
    public Guid? OrganizationId
    {
        get
        {
            var orgId = _httpContextAccessor.HttpContext?.User?.FindFirst("organization_id")?.Value;
            return Guid.TryParse(orgId, out var id) ? id : null;
        }
    }
    
    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}

