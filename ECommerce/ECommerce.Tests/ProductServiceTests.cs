
using ECommerce.API.Data;
using ECommerce.API.Models;
using ECommerce.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task GetAllProductsAsync_ReturnsProducts()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);

        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);

        context.Products.Add(new Product
        {
            ProductName = "Laptop",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = 1,
            Category = category
        });

        await context.SaveChangesAsync();

        var service = new ProductService(context);

        var result = await service.GetAllProductsAsync();

        Assert.Single(result);
        Assert.Equal("Laptop", result[0].ProductName);
        Assert.Equal("Electronics", result[0].Category?.CategoryName);
    }
}
