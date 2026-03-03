using API.DTOs;
using API.Helpers;

namespace API.Interfaces.Services;

public interface IProductService
{
    Task<PagedList<ProductDto>> GetProductsAsync(ProductParams productParams);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<(ProductDto? product, string? error)> CreateProductAsync(CreateProductDto dto);
    Task<(bool success, string? error)> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteProductAsync(int id);
}