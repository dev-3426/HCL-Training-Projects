using EmployeeHub.API.Controllers;
using EmployeeHub.API.DTOs;
using EmployeeHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EmployeeHub.Tests.Controllers;

public class EmployeesControllerTests
{
    [Fact]
    public async Task GetEmployeeById_ReturnsOkWithEmployeeWhenFound()
    {
        var expected = new EmployeeResponseDto
        {
            Id = 1,
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada@example.com",
            PhoneNumber = "555-0100",
            Salary = 85000m,
            DateOfJoining = new DateTime(2024, 1, 15),
            IsActive = true
        };
        var service = new Mock<IEmployeeService>();
        service.Setup(x => x.GetEmployeeByIdAsync(1)).ReturnsAsync(expected);
        var controller = new EmployeesController(service.Object);

        var result = await controller.GetEmployeeById(1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(expected, response.Value);
        service.Verify(x => x.GetEmployeeByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetEmployeeById_ReturnsNotFoundWhenEmployeeDoesNotExist()
    {
        var service = new Mock<IEmployeeService>();
        service.Setup(x => x.GetEmployeeByIdAsync(404)).ReturnsAsync((EmployeeResponseDto?)null);
        var controller = new EmployeesController(service.Object);

        var result = await controller.GetEmployeeById(404);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateEmployee_ReturnsCreatedAtActionWithCreatedEmployee()
    {
        var dto = new CreateEmployeeDto
        {
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace@example.com",
            PhoneNumber = "555-0101",
            Salary = 95000m,
            DateOfJoining = new DateTime(2023, 5, 1),
            IsActive = true
        };
        var created = new EmployeeResponseDto
        {
            Id = 2,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Salary = dto.Salary,
            DateOfJoining = dto.DateOfJoining,
            IsActive = dto.IsActive
        };
        var service = new Mock<IEmployeeService>();
        service.Setup(x => x.CreateEmployeeAsync(dto)).ReturnsAsync(created);
        var controller = new EmployeesController(service.Object);

        var result = await controller.CreateEmployee(dto);

        var response = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(EmployeesController.GetEmployeeById), response.ActionName);
        Assert.Equal(2, response.RouteValues!["id"]);
        Assert.Same(created, response.Value);
    }

    [Fact]
    public async Task UpdateEmployee_ReturnsNoContentWhenUpdated()
    {
        var dto = new UpdateEmployeeDto();
        var service = new Mock<IEmployeeService>();
        service.Setup(x => x.UpdateEmployeeAsync(1, dto)).ReturnsAsync(true);
        var controller = new EmployeesController(service.Object);

        var result = await controller.UpdateEmployee(1, dto);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateEmployee_ReturnsNotFoundWhenEmployeeDoesNotExist()
    {
        var dto = new UpdateEmployeeDto();
        var service = new Mock<IEmployeeService>();
        service.Setup(x => x.UpdateEmployeeAsync(404, dto)).ReturnsAsync(false);
        var controller = new EmployeesController(service.Object);

        var result = await controller.UpdateEmployee(404, dto);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetEmployeesPaged_ReturnsBadRequestForInvalidPageSize()
    {
        var service = new Mock<IEmployeeService>();
        var controller = new EmployeesController(service.Object);

        var result = await controller.GetEmployeesPaged(pageNumber: 1, pageSize: 101);

        Assert.IsType<BadRequestObjectResult>(result);
        service.Verify(x => x.GetEmployeesPagedAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }
}
