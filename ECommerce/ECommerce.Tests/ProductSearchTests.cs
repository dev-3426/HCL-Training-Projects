using ECommerce.API.Data;
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Implementations;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ECommerce.Tests;

public class ProductSearchTests
{
    [Fact]
    public async Task SearchAsync_ServiceDelegatesToRepository()
    {
        var mockRepo = new Mock<IProductRepository>();
        var service = new ProductService(mockRepo.Object);

        var query = new ProductQueryDto
        {
            Keyword = "Laptop",
            CategoryId = 1,
            MinPrice = 1000,
            MaxPrice = 80000,
            SortBy = "price",
            SortOrder = "desc",
            Page = 1,
            PageSize = 5
        };

        var expected = new PagedResultDto<Product>
        {
            Items = new List<Product>
            {
                new Product { ProductId = 1, ProductName = "Pro Laptop", Price = 75000, CategoryId = 1 }
            },
            TotalCount = 1,
            Page = 1,
            PageSize = 5,
            TotalPages = 1
        };

        mockRepo.Setup(r => r.SearchAsync(query)).ReturnsAsync(expected);

        var result = await service.SearchAsync(query);

        Assert.Single(result.Items);
        Assert.Equal("Pro Laptop", result.Items[0].ProductName);
        mockRepo.Verify(r => r.SearchAsync(query), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_MinPriceGreaterThanMaxPrice_ThrowsArgumentException()
    {
        var mockRepo = new Mock<IProductRepository>();
        var service = new ProductService(mockRepo.Object);

        var query = new ProductQueryDto { MinPrice = 5000, MaxPrice = 1000 };

        await Assert.ThrowsAsync<ArgumentException>(() => service.SearchAsync(query));
        mockRepo.Verify(r => r.SearchAsync(It.IsAny<ProductQueryDto>()), Times.Never);
    }

    [Fact]
    public async Task ProductRepository_SearchAsync_FiltersSortsAndPaginatesCorrectly()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);

        var electronics = new Category { CategoryId = 1, CategoryName = "Electronics", IsActive = true };
        var books = new Category { CategoryId = 2, CategoryName = "Books", IsActive = true };
        context.Categories.AddRange(electronics, books);

        context.Products.AddRange(
            new Product { ProductId = 1, ProductName = "Budget Phone", Description = "Android phone", Price = 10000, StockQuantity = 5, CategoryId = 1, IsActive = true },
            new Product { ProductId = 2, ProductName = "Gaming Laptop", Description = "High end laptop", Price = 90000, StockQuantity = 3, CategoryId = 1, IsActive = true },
            new Product { ProductId = 3, ProductName = "Office Laptop", Description = "Lightweight laptop", Price = 45000, StockQuantity = 8, CategoryId = 1, IsActive = true },
            new Product { ProductId = 4, ProductName = "C# Guide", Description = "Programming book", Price = 800, StockQuantity = 20, CategoryId = 2, IsActive = true }
        );
        await context.SaveChangesAsync();

        var repo = new ProductRepository(context);

        // Keyword + Category + Price range + Sort by price desc
        var filtered = await repo.SearchAsync(new ProductQueryDto
        {
            Keyword = "laptop",
            CategoryId = 1,
            MinPrice = 40000,
            MaxPrice = 95000,
            SortBy = "price",
            SortOrder = "desc",
            Page = 1,
            PageSize = 10
        });

        Assert.Equal(2, filtered.TotalCount);
        Assert.Equal("Gaming Laptop", filtered.Items[0].ProductName);
        Assert.Equal("Office Laptop", filtered.Items[1].ProductName);

        // Pagination: page 2 with pageSize 2 sorted by name asc
        var paged = await repo.SearchAsync(new ProductQueryDto
        {
            SortBy = "name",
            SortOrder = "asc",
            Page = 2,
            PageSize = 2
        });

        Assert.Equal(4, paged.TotalCount);
        Assert.Equal(2, paged.TotalPages);
        Assert.Equal(2, paged.Items.Count);
        Assert.Equal("Gaming Laptop", paged.Items[0].ProductName);
        Assert.Equal("Office Laptop", paged.Items[1].ProductName);
    }
}
