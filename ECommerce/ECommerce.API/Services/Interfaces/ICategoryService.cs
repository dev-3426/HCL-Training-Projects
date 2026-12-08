using ECommerce.API.DTOs;
using ECommerce.API.Models;

namespace ECommerce.API.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category> CreateAsync(CategoryDto dto);
    Task<bool> UpdateAsync(int id, CategoryDto dto);
    Task<bool> DeleteAsync(int id);
}