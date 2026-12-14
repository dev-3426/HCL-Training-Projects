using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Interfaces;

namespace ECommerce.API.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<PagedResultDto<Product>> SearchAsync(ProductQueryDto query)
    {
        if (query.MinPrice.HasValue && query.MaxPrice.HasValue && query.MinPrice > query.MaxPrice)
        {
            throw new ArgumentException("Minimum price cannot exceed maximum price.");
        }

        return await _repository.SearchAsync(query);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Product> CreateAsync(ProductDto dto)
    {
        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new InvalidOperationException("Category not found.");

        if (await _repository.ExistsByNameAsync(dto.ProductName))
            throw new InvalidOperationException("Product name already exists.");

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            IsActive = dto.IsActive
        };

        return await _repository.CreateAsync(product);
    }

    public async Task<bool> UpdateAsync(int id, ProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        if (!await _repository.CategoryExistsAsync(dto.CategoryId))
            throw new InvalidOperationException("Category not found.");

        if (await _repository.ExistsByNameAsync(dto.ProductName.Trim(), id))
            throw new InvalidOperationException("Product name already exists.");

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        await _repository.UpdateAsync(product);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        await _repository.DeleteAsync(product);
        return true;
    }
}