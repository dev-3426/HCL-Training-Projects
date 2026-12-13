using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Data;

public static class DbSeeder
{
    public static async Task SeedUsersAsync(ApplicationDbContext context)
    {
        if (!await context.Users.AnyAsync(u => u.Email == "admin@ecommerce.com"))
        {
            context.Users.Add(new User
            {
                Name = "Admin User",
                Email = "admin@ecommerce.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "Admin",
                IsActive = true
            });
        }

        if (!await context.Users.AnyAsync(u => u.Email == "customer@ecommerce.com"))
        {
            context.Users.Add(new User
            {
                Name = "Customer User",
                Email = "customer@ecommerce.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
                Role = "Customer",
                IsActive = true
            });
        }

        await context.SaveChangesAsync();
    }
}
