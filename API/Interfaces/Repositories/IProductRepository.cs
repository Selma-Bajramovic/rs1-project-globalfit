using API.DTOs;
using API.Entities;
using API.Helpers;

namespace API.Interfaces.Repositories;

public interface IProductRepository
{
    Task<PagedList<ProductDto>> GetProductsAsync(ProductParams productParams);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<Product?> GetProductEntityByIdAsync(int id);
    Task AddProductAsync(Product product);
    Task DeleteProductAsync(Product product);
    Task<bool> SaveAllAsync();
}