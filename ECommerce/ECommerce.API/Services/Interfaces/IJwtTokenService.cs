using System.Security.Claims;
using ECommerce.API.Models;

namespace ECommerce.API.Services.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
    ClaimsPrincipal? ValidateToken(string token);
}
