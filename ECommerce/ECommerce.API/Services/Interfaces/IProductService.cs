using ECommerce.API.DTOs;
using ECommerce.API.Models;

namespace ECommerce.API.Services.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<PagedResultDto<Product>> SearchAsync(ProductQueryDto query);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(ProductDto dto);
    Task<bool> UpdateAsync(int id, ProductDto dto);
    Task<bool> DeleteAsync(int id);
}