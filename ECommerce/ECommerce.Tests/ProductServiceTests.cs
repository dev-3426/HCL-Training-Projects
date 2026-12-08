
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Implementations;
using Moq;

namespace ECommerce.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repository = new Mock<IProductRepository>();
        _service = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProducts()
    {
        var products = new List<Product>
        {
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 50000,
                StockQuantity = 10,
                CategoryId = 1
            }
        };

        _repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Laptop", result[0].ProductName);
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_ReturnsProduct()
    {
        var dto = new ProductDto
        {
            ProductName = "Keyboard",
            Price = 1200,
            StockQuantity = 20,
            CategoryId = 1,
            IsActive = true
        };

        _repository.Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        _repository.Setup(r => r.ExistsByNameAsync("Keyboard", null))
            .ReturnsAsync(false);

        _repository.Setup(r => r.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) => p);

        var result = await _service.CreateAsync(dto);

        Assert.Equal("Keyboard", result.ProductName);
        Assert.Equal(1200, result.Price);
    }

    [Fact]
    public async Task CreateAsync_InvalidCategory_ThrowsException()
    {
        var dto = new ProductDto
        {
            ProductName = "Keyboard",
            CategoryId = 99
        };

        _repository.Setup(r => r.CategoryExistsAsync(99))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_ExistingProduct_ReturnsTrue()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop"
        };

        _repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);

        _repository.Verify(
            r => r.DeleteAsync(product), Times.Once);
    }
}
