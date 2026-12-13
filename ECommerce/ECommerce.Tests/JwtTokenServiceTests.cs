using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommerce.API.Models;
using ECommerce.API.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Tests;

public class JwtTokenServiceTests
{
    private const string TestKey = "SuperSecretTestSigningKeyForJwtValidation_2026!";
    private const string TestIssuer = "ECommerce.API";
    private const string TestAudience = "ECommerce.UI";

    private static JwtTokenService CreateService(int expiryMinutes = 60)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = TestKey,
                ["Jwt:Issuer"] = TestIssuer,
                ["Jwt:Audience"] = TestAudience,
                ["Jwt:ExpiryMinutes"] = expiryMinutes.ToString()
            })
            .Build();

        return new JwtTokenService(config);
    }

    [Fact]
    public void GenerateToken_ValidUser_ContainsExpectedClaims()
    {
        var service = CreateService();
        var user = new User
        {
            UserId = 42,
            Name = "Test Admin",
            Email = "admin@ecommerce.com",
            Role = "Admin",
            IsActive = true
        };

        var (token, expiresAt) = service.GenerateToken(user);

        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.True(expiresAt > DateTime.UtcNow);

        var principal = service.ValidateToken(token);
        Assert.NotNull(principal);
        Assert.Equal("42", principal!.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal("Test Admin", principal.FindFirstValue(ClaimTypes.Name));
        Assert.Equal("admin@ecommerce.com", principal.FindFirstValue(ClaimTypes.Email));
        Assert.Equal("Admin", principal.FindFirstValue(ClaimTypes.Role));
    }

    [Fact]
    public void ValidateToken_InvalidOrTamperedToken_ReturnsNull()
    {
        var service = CreateService();

        Assert.Null(service.ValidateToken("not.a.valid.jwt"));
        Assert.Null(service.ValidateToken(string.Empty));

        var (token, _) = service.GenerateToken(new User
        {
            UserId = 1,
            Name = "User",
            Email = "user@ecommerce.com",
            Role = "Customer"
        });

        var tampered = token + "tamper";
        Assert.Null(service.ValidateToken(tampered));
    }

    [Fact]
    public void ValidateToken_ExpiredToken_ReturnsNull()
    {
        var service = CreateService();

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var expiredJwt = new JwtSecurityToken(
            issuer: TestIssuer,
            audience: TestAudience,
            claims: new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Role, "Customer")
            },
            notBefore: DateTime.UtcNow.AddMinutes(-10),
            expires: DateTime.UtcNow.AddMinutes(-1),
            signingCredentials: credentials);

        var expiredTokenString = new JwtSecurityTokenHandler().WriteToken(expiredJwt);

        var principal = service.ValidateToken(expiredTokenString);
        Assert.Null(principal);
    }
}
