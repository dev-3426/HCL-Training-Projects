
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Implementations;
using Moq;

namespace ECommerce.Tests;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repository;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _repository = new Mock<ICategoryRepository>();
        _service = new CategoryService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsCategories()
    {
        var categories = new List<Category>
        {
            new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            }
        };

        _repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(categories);

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task CreateAsync_ValidCategory_ReturnsCategory()
    {
        var dto = new CategoryDto
        {
            CategoryName = "Books",
            Description = "Books category",
            IsActive = true
        };

        _repository.Setup(r => r.ExistsByNameAsync("Books", null))
            .ReturnsAsync(false);

        _repository.Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => c);

        var result = await _service.CreateAsync(dto);

        Assert.Equal("Books", result.CategoryName);
    }

    [Fact]
    public async Task CreateAsync_DuplicateName_ThrowsException()
    {
        var dto = new CategoryDto
        {
            CategoryName = "Electronics"
        };

        _repository.Setup(r => r.ExistsByNameAsync("Electronics", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_ExistingCategory_ReturnsTrue()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        _repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);

        _repository.Verify(
            r => r.DeleteAsync(category), Times.Once);
    }
}
