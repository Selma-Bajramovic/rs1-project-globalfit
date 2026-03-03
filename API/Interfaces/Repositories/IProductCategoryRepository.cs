using API.DTOs;
using API.Entities;

namespace API.Interfaces.Repositories;

public interface IProductCategoryRepository
{
    Task<IEnumerable<ProductCategoryDto>> GetCategoriesAsync();
    Task<ProductCategoryDto?> GetCategoryByIdAsync(int id);
    Task<ProductCategory?> GetCategoryEntityByIdAsync(int id);
    Task AddCategoryAsync(ProductCategory category);
    Task DeleteCategoryAsync(ProductCategory category);
    Task<bool> SaveAllAsync();
    Task<bool> CategoryNameExistsAsync(string name, int? excludeId = null);
    Task<bool> CategoryHasProductsAsync(int id);
}