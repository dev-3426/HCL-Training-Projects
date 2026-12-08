
using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests;

public class ApplicationDbContextTests
{
    [Fact]
    public async Task CanSaveAndRetrieveCategory()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var result = await context.Categories.FirstOrDefaultAsync();

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public void DbContextContainsAllFiveEntities()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        Assert.NotNull(context.Users);
        Assert.NotNull(context.Categories);
        Assert.NotNull(context.Products);
        Assert.NotNull(context.CartItems);
        Assert.NotNull(context.Orders);
    }
}
