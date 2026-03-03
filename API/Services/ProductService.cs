using API.DTOs;
using API.Entities;
using API.Helpers;
using API.Interfaces.Repositories;
using API.Interfaces.Services;

namespace API.Services;

public class ProductService(
    IProductRepository productRepository,
    IProductCategoryRepository categoryRepository) : IProductService
{
    public async Task<PagedList<ProductDto>> GetProductsAsync(ProductParams productParams)
    {
        return await productRepository.GetProductsAsync(productParams);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        return await productRepository.GetProductByIdAsync(id);
    }

    public async Task<(ProductDto? product, string? error)> CreateProductAsync(CreateProductDto dto)
    {
        var category = await categoryRepository.GetCategoryEntityByIdAsync(dto.CategoryId);
        if (category == null)
            return (null, $"Category with id {dto.CategoryId} does not exist.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            IsAvailable = dto.IsAvailable,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId
        };

        await productRepository.AddProductAsync(product);
        await productRepository.SaveAllAsync();

        return ((await productRepository.GetProductByIdAsync(product.Id))!, null);
    }

    public async Task<(bool success, string? error)> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var product = await productRepository.GetProductEntityByIdAsync(id);
        if (product == null) return (false, "Product not found.");

        var category = await categoryRepository.GetCategoryEntityByIdAsync(dto.CategoryId);
        if (category == null)
            return (false, $"Category with id {dto.CategoryId} does not exist.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.IsAvailable = dto.IsAvailable;
        product.ImageUrl = dto.ImageUrl;
        product.CategoryId = dto.CategoryId;

        await productRepository.SaveAllAsync();
        return (true, null);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await productRepository.GetProductEntityByIdAsync(id);
        if (product == null) return false;

        await productRepository.DeleteProductAsync(product);
        return await productRepository.SaveAllAsync();
    }
}