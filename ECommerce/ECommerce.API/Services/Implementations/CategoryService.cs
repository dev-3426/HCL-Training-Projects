using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories.Interfaces;
using ECommerce.API.Services.Interfaces;

namespace ECommerce.API.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Category> CreateAsync(CategoryDto dto)
    {
        if (await _repository.ExistsByNameAsync(dto.CategoryName))
            throw new InvalidOperationException("Category name already exists.");

        var category = new Category
        {
            CategoryName = dto.CategoryName.Trim(),
            Description = dto.Description,
            IsActive = dto.IsActive
        };

        return await _repository.CreateAsync(category);
    }

    public async Task<bool> UpdateAsync(int id, CategoryDto dto)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return false;

        if (await _repository.ExistsByNameAsync(dto.CategoryName, id))
            throw new InvalidOperationException("Category name already exists.");

        category.CategoryName = dto.CategoryName.Trim();
        category.Description = dto.Description;
        category.IsActive = dto.IsActive;

        await _repository.UpdateAsync(category);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return false;

        await _repository.DeleteAsync(category);
        return true;
    }
}