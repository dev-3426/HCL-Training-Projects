using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Implementations;
using ECommerce.API.Services.Interfaces;
using Moq;

namespace ECommerce.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository;
    private readonly Mock<IJwtTokenService> _jwtTokenService;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepository = new Mock<IUserRepository>();
        _jwtTokenService = new Mock<IJwtTokenService>();
        _authService = new AuthService(_userRepository.Object, _jwtTokenService.Object);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_HashesPasswordAndReturnsToken()
    {
        var dto = new RegisterDto
        {
            Name = "Jane Doe",
            Email = "Jane@Example.com",
            Password = "Password123"
        };

        User? capturedUser = null;

        _userRepository.Setup(r => r.ExistsByEmailAsync("jane@example.com"))
            .ReturnsAsync(false);

        _userRepository.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .Callback<User>(u =>
            {
                u.UserId = 10;
                capturedUser = u;
            })
            .ReturnsAsync((User u) => u);

        var expectedExpiry = DateTime.UtcNow.AddHours(1);
        _jwtTokenService.Setup(j => j.GenerateToken(It.IsAny<User>()))
            .Returns(("mock-jwt-token", expectedExpiry));

        var result = await _authService.RegisterAsync(dto);

        Assert.NotNull(capturedUser);
        Assert.NotEqual(dto.Password, capturedUser!.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify(dto.Password, capturedUser.PasswordHash));
        Assert.Equal("Customer", capturedUser.Role);
        Assert.True(capturedUser.IsActive);
        Assert.Equal("jane@example.com", capturedUser.Email);

        Assert.Equal("mock-jwt-token", result.Token);
        Assert.Equal(10, result.UserId);
        Assert.Equal("Jane Doe", result.Name);
        Assert.Equal("Customer", result.Role);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        var dto = new RegisterDto
        {
            Name = "Jane Doe",
            Email = "existing@example.com",
            Password = "Password123"
        };

        _userRepository.Setup(r => r.ExistsByEmailAsync("existing@example.com"))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(dto));

        _userRepository.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
    {
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Secret123");
        var user = new User
        {
            UserId = 1,
            Name = "Admin User",
            Email = "admin@ecommerce.com",
            PasswordHash = passwordHash,
            Role = "Admin",
            IsActive = true
        };

        _userRepository.Setup(r => r.GetByEmailAsync("admin@ecommerce.com"))
            .ReturnsAsync(user);

        var expectedExpiry = DateTime.UtcNow.AddHours(1);
        _jwtTokenService.Setup(j => j.GenerateToken(user))
            .Returns(("admin-jwt-token", expectedExpiry));

        var result = await _authService.LoginAsync(new LoginDto
        {
            Email = "admin@ecommerce.com",
            Password = "Secret123"
        });

        Assert.Equal("admin-jwt-token", result.Token);
        Assert.Equal("Admin", result.Role);
        Assert.Equal("admin@ecommerce.com", result.Email);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedAccessException()
    {
        var user = new User
        {
            UserId = 2,
            Name = "Customer",
            Email = "customer@ecommerce.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPass1"),
            Role = "Customer",
            IsActive = true
        };

        _userRepository.Setup(r => r.GetByEmailAsync("customer@ecommerce.com"))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _authService.LoginAsync(new LoginDto
            {
                Email = "customer@ecommerce.com",
                Password = "WrongPassword1"
            }));
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsUnauthorizedAccessException()
    {
        _userRepository.Setup(r => r.GetByEmailAsync("missing@ecommerce.com"))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _authService.LoginAsync(new LoginDto
            {
                Email = "missing@ecommerce.com",
                Password = "Password123"
            }));
    }

    [Fact]
    public async Task LoginAsync_InactiveUser_ThrowsUnauthorizedAccessException()
    {
        var user = new User
        {
            UserId = 3,
            Name = "Inactive User",
            Email = "inactive@ecommerce.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
            Role = "Customer",
            IsActive = false
        };

        _userRepository.Setup(r => r.GetByEmailAsync("inactive@ecommerce.com"))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _authService.LoginAsync(new LoginDto
            {
                Email = "inactive@ecommerce.com",
                Password = "Password123"
            }));
    }
}
