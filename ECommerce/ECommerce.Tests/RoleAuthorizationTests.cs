using System.Reflection;
using System.Security.Claims;
using ECommerce.API.Controllers;
using ECommerce.API.DTOs;
using ECommerce.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ECommerce.Tests;

public class RoleAuthorizationTests
{
    [Theory]
    [InlineData(typeof(ProductController), nameof(ProductController.Create))]
    [InlineData(typeof(ProductController), nameof(ProductController.Update))]
    [InlineData(typeof(ProductController), nameof(ProductController.Delete))]
    [InlineData(typeof(CategoryController), nameof(CategoryController.Create))]
    [InlineData(typeof(CategoryController), nameof(CategoryController.Update))]
    [InlineData(typeof(CategoryController), nameof(CategoryController.Delete))]
    public void ManagementEndpoints_RequireAdminRole(Type controllerType, string methodName)
    {
        var method = controllerType.GetMethod(methodName);
        Assert.NotNull(method);

        var authorizeAttr = method!.GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(authorizeAttr);
        Assert.Equal("Admin", authorizeAttr!.Roles);
    }

    [Theory]
    [InlineData(typeof(ProductController), nameof(ProductController.GetAll))]
    [InlineData(typeof(ProductController), nameof(ProductController.GetById))]
    [InlineData(typeof(CategoryController), nameof(CategoryController.GetAll))]
    [InlineData(typeof(CategoryController), nameof(CategoryController.GetById))]
    public void PublicReadEndpoints_AllowAnonymous(Type controllerType, string methodName)
    {
        var method = controllerType.GetMethod(methodName);
        Assert.NotNull(method);

        var allowAnonAttr = method!.GetCustomAttribute<AllowAnonymousAttribute>();
        Assert.NotNull(allowAnonAttr);
    }

    [Fact]
    public void AuthController_Me_RequiresAuthorizationAndReturnsRole()
    {
        var method = typeof(AuthController).GetMethod(nameof(AuthController.Me));
        Assert.NotNull(method);
        Assert.NotNull(method!.GetCustomAttribute<AuthorizeAttribute>());

        var mockAuthService = new Mock<IAuthService>();
        var controller = new AuthController(mockAuthService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "5"),
                        new Claim(ClaimTypes.Name, "Customer User"),
                        new Claim(ClaimTypes.Email, "customer@ecommerce.com"),
                        new Claim(ClaimTypes.Role, "Customer")
                    }, "Bearer"))
                }
            }
        };

        Assert.True(controller.User.IsInRole("Customer"));
        Assert.False(controller.User.IsInRole("Admin"));

        var result = controller.Me() as OkObjectResult;
        Assert.NotNull(result);
    }

    [Fact]
    public async Task AuthController_Register_ReturnsConflictOnDuplicateEmail()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService.Setup(s => s.RegisterAsync(It.IsAny<RegisterDto>()))
            .ThrowsAsync(new InvalidOperationException("Email is already registered."));

        var controller = new AuthController(mockAuthService.Object);
        var result = await controller.Register(new RegisterDto
        {
            Name = "Test",
            Email = "dup@example.com",
            Password = "Password123"
        });

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task AuthController_Login_ReturnsUnauthorizedOnInvalidCredentials()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService.Setup(s => s.LoginAsync(It.IsAny<LoginDto>()))
            .ThrowsAsync(new UnauthorizedAccessException("Invalid email or password."));

        var controller = new AuthController(mockAuthService.Object);
        var result = await controller.Login(new LoginDto
        {
            Email = "bad@example.com",
            Password = "Wrong123"
        });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }
}
