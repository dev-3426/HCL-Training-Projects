using EmployeeHub.API.DTOs;
using EmployeeHub.API.Models;
using EmployeeHub.API.Services;
using EmployeeHub.Tests.Infrastructure;

namespace EmployeeHub.Tests.Services;

public class EmployeeServiceTests
{
    [Fact]
    public async Task GetEmployeeByIdAsync_ReturnsCompleteEmployeeResponse()
    {
        using var database = CreateDatabase();
        var service = new EmployeeService(database.Context);

        var result = await service.GetEmployeeByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Ada", result.FirstName);
        Assert.Equal("ada@example.com", result.Email);
        Assert.Equal("555-0100", result.PhoneNumber);
        Assert.Equal(85000m, result.Salary);
        Assert.Equal(new DateTime(2024, 1, 15), result.DateOfJoining);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task GetEmployeeByIdAsync_ReturnsNullWhenEmployeeDoesNotExist()
    {
        using var database = CreateDatabase();
        var service = new EmployeeService(database.Context);

        var result = await service.GetEmployeeByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateEmployeeAsync_PersistsAndReturnsEmployee()
    {
        using var database = CreateDatabase();
        var service = new EmployeeService(database.Context);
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

        var result = await service.CreateEmployeeAsync(dto);
        var persisted = await database.Context.Employees.FindAsync(result.Id);

        Assert.NotNull(persisted);
        Assert.Equal("Grace", result.FirstName);
        Assert.Equal("555-0101", result.PhoneNumber);
        Assert.Equal(95000m, result.Salary);
        Assert.Equal(dto.DateOfJoining, result.DateOfJoining);
        Assert.Equal(dto.Email, persisted.Email);
    }

    [Fact]
    public async Task UpdateEmployeeAsync_UpdatesAllEmployeeFields()
    {
        using var database = CreateDatabase();
        var service = new EmployeeService(database.Context);
        var dto = new UpdateEmployeeDto
        {
            FirstName = "Ada Updated",
            LastName = "Lovelace",
            Email = "ada.updated@example.com",
            PhoneNumber = "555-0199",
            Salary = 100000m,
            DateOfJoining = new DateTime(2022, 2, 2),
            IsActive = false
        };

        var updated = await service.UpdateEmployeeAsync(1, dto);
        var employee = await database.Context.Employees.FindAsync(1);

        Assert.True(updated);
        Assert.NotNull(employee);
        Assert.Equal(dto.FirstName, employee.FirstName);
        Assert.Equal(dto.Email, employee.Email);
        Assert.Equal(dto.PhoneNumber, employee.PhoneNumber);
        Assert.Equal(dto.Salary, employee.Salary);
        Assert.Equal(dto.DateOfJoining, employee.DateOfJoining);
        Assert.Equal(dto.IsActive, employee.IsActive);
    }

    [Fact]
    public async Task DeleteEmployeeAsync_RemovesExistingEmployee()
    {
        using var database = CreateDatabase();
        var service = new EmployeeService(database.Context);

        var deleted = await service.DeleteEmployeeAsync(1);
        var employee = await database.Context.Employees.FindAsync(1);

        Assert.True(deleted);
        Assert.Null(employee);
    }

    [Fact]
    public async Task SearchEmployeesAsync_FiltersByNameAndActiveStatus()
    {
        using var database = CreateDatabase();
        database.Context.Employees.Add(new Employee
        {
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace@example.com",
            PhoneNumber = "555-0101",
            Salary = 95000m,
            DateOfJoining = new DateTime(2023, 5, 1),
            IsActive = false
        });
        await database.Context.SaveChangesAsync();
        var service = new EmployeeService(database.Context);

        var result = await service.SearchEmployeesAsync("Grace", false);

        var employee = Assert.Single(result);
        Assert.Equal("Grace", employee.FirstName);
        Assert.False(employee.IsActive);
    }

    [Fact]
    public async Task GetEmployeesPagedAsync_ReturnsOrderedPageMetadataAndEmployees()
    {
        using var database = CreateDatabase();
        database.Context.Employees.AddRange(
            new Employee
            {
                FirstName = "Grace",
                LastName = "Hopper",
                Email = "grace@example.com",
                PhoneNumber = "555-0101",
                Salary = 95000m,
                DateOfJoining = new DateTime(2023, 5, 1),
                IsActive = true
            },
            new Employee
            {
                FirstName = "Katherine",
                LastName = "Johnson",
                Email = "katherine@example.com",
                PhoneNumber = "555-0102",
                Salary = 90000m,
                DateOfJoining = new DateTime(2023, 6, 1),
                IsActive = true
            });
        await database.Context.SaveChangesAsync();
        var service = new EmployeeService(database.Context);

        var result = await service.GetEmployeesPagedAsync(2, 1);
        var resultType = result.GetType();
        var employees = (IReadOnlyList<EmployeeResponseDto>)resultType
            .GetProperty("Employees")!
            .GetValue(result)!;

        Assert.Equal(3, (int)resultType.GetProperty("TotalRecords")!.GetValue(result)!);
        Assert.Equal(3, (int)resultType.GetProperty("TotalPages")!.GetValue(result)!);
        Assert.Single(employees);
        Assert.Equal("Grace", employees[0].FirstName);
    }

    private static SqliteTestDatabase CreateDatabase()
    {
        var database = new SqliteTestDatabase();
        database.Context.Employees.Add(new Employee
        {
            Id = 1,
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada@example.com",
            PhoneNumber = "555-0100",
            Salary = 85000m,
            DateOfJoining = new DateTime(2024, 1, 15),
            IsActive = true
        });
        database.Context.SaveChanges();
        return database;
    }
}
