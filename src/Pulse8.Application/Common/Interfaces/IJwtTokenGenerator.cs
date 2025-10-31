using Pulse8.Application.Auth.Models;

namespace Pulse8.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(UserResponse user);
    bool ValidateToken(string token);
    Guid? GetUserIdFromToken(string token);
}







