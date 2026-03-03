using API.DTOs;
using API.Entities;
using API.Interfaces.Repositories;
using API.Interfaces.Services;

namespace API.Services;

public class ProductCategoryService(IProductCategoryRepository categoryRepository) : IProductCategoryService
{
    public async Task<IEnumerable<ProductCategoryDto>> GetCategoriesAsync()
    {
        return await categoryRepository.GetCategoriesAsync();
    }

    public async Task<ProductCategoryDto?> GetCategoryByIdAsync(int id)
    {
        return await categoryRepository.GetCategoryByIdAsync(id);
    }

    public async Task<(ProductCategoryDto? category, string? error)> CreateCategoryAsync(CreateProductCategoryDto dto)
    {
        var exists = await categoryRepository.CategoryNameExistsAsync(dto.Name);
        if (exists)
            return (null, $"Category '{dto.Name}' already exists.");

        var category = new ProductCategory
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await categoryRepository.AddCategoryAsync(category);
        await categoryRepository.SaveAllAsync();

        return ((await categoryRepository.GetCategoryByIdAsync(category.Id))!, null);
    }

    public async Task<(bool success, string? error)> UpdateCategoryAsync(int id, CreateProductCategoryDto dto)
    {
        var category = await categoryRepository.GetCategoryEntityByIdAsync(id);
        if (category == null) return (false, "Category not found.");

        var exists = await categoryRepository.CategoryNameExistsAsync(dto.Name, id);
        if (exists)
            return (false, $"Category '{dto.Name}' already exists.");

        category.Name = dto.Name;
        category.Description = dto.Description;

        await categoryRepository.SaveAllAsync();
        return (true, null);
    }

    public async Task<(bool success, string? error)> DeleteCategoryAsync(int id)
    {
        var category = await categoryRepository.GetCategoryEntityByIdAsync(id);
        if (category == null) return (false, "Category not found.");

        var hasProducts = await categoryRepository.CategoryHasProductsAsync(id);
        if (hasProducts)
            return (false, "Cannot delete category that has products assigned to it.");

        await categoryRepository.DeleteCategoryAsync(category);
        await categoryRepository.SaveAllAsync();
        return (true, null);
    }
}