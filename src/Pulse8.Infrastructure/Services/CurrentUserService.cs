using Microsoft.AspNetCore.Http;
using Pulse8.Application.Common.Interfaces;
using System.Security.Claims;

namespace Pulse8.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId
    {
        get
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                Console.WriteLine("❌ CurrentUserService: HttpContext is null");
                return null;
            }
            
            var user = httpContext.User;
            if (user == null)
            {
                Console.WriteLine("❌ CurrentUserService: User is null");
                return null;
            }
            
            // Log todas as claims para debug
            Console.WriteLine($"🔍 CurrentUserService: Claims count: {user.Claims.Count()}");
            foreach (var claim in user.Claims)
            {
                Console.WriteLine($"  - Claim: {claim.Type} = {claim.Value}");
            }
            
            // Tentar encontrar o UserId em diferentes claims
            var subClaim = user.FindFirst("sub")?.Value;
            var nameIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var nameidClaim = user.FindFirst("nameid")?.Value;
            
            var userId = subClaim ?? nameIdClaim ?? nameidClaim;
            
            Console.WriteLine($"🔍 CurrentUserService: sub='{subClaim}', NameIdentifier='{nameIdClaim}', nameid='{nameidClaim}'");
            Console.WriteLine($"🔍 CurrentUserService: Final UserId='{userId}'");
            
            return userId;
        }
    }
    
    public string? UserName => _httpContextAccessor.HttpContext?.User?.FindFirst("name")?.Value 
        ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
    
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

