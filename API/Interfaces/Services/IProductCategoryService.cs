using API.DTOs;

namespace API.Interfaces.Services;

public interface IProductCategoryService
{
    Task<IEnumerable<ProductCategoryDto>> GetCategoriesAsync();
    Task<ProductCategoryDto?> GetCategoryByIdAsync(int id);
    Task<(ProductCategoryDto? category, string? error)> CreateCategoryAsync(CreateProductCategoryDto dto);
    Task<(bool success, string? error)> UpdateCategoryAsync(int id, CreateProductCategoryDto dto);
    Task<(bool success, string? error)> DeleteCategoryAsync(int id);
}