using API.Data;
using API.DTOs;
using API.Entities;
using API.Helpers;
using API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
namespace API.Data.Repositories;
public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<PagedList<ProductDto>> GetProductsAsync(ProductParams p)
    {
        var query = context.Products
            .Include(x => x.Category)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(p.Name))
            query = query.Where(x => x.Name.ToLower().Contains(p.Name.ToLower()));
        if (p.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == p.CategoryId);
        if (p.MinPrice.HasValue)
            query = query.Where(x => x.Price >= p.MinPrice);
        if (p.MaxPrice.HasValue)
            query = query.Where(x => x.Price <= p.MaxPrice);
        if (p.IsAvailable.HasValue)
            query = query.Where(x => x.IsAvailable == p.IsAvailable);
        query = p.SortBy switch
        {
            "priceAsc" => query.OrderBy(x => x.Price),
            "priceDesc" => query.OrderByDescending(x => x.Price),
            "nameAsc" => query.OrderBy(x => x.Name),
            "nameDesc" => query.OrderByDescending(x => x.Name),
            "stockAsc" => query.OrderBy(x => x.Stock),
            "stockDesc" => query.OrderByDescending(x => x.Stock),
            _ => query.OrderByDescending(x => x.CreatedAtUtc)
        };
        var projected = query.Select(x => new ProductDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Price = x.Price,
            Stock = x.Stock,
            IsAvailable = x.IsAvailable,
            ImageUrl = x.ImageUrl,
            CategoryId = x.CategoryId,
            CategoryName = x.Category != null ? x.Category.Name : null,
            CreatedAtUtc = x.CreatedAtUtc
        });
        return await PagedList<ProductDto>.CreateAsync(projected, p.PageNumber, p.PageSize);
    }
    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        return await context.Products
            .Include(x => x.Category)
            .Where(x => x.Id == id)
            .Select(x => new ProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Stock = x.Stock,
                IsAvailable = x.IsAvailable,
                ImageUrl = x.ImageUrl,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.Name : null,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync();
    }
    public async Task<Product?> GetProductEntityByIdAsync(int id)
    {
        return await context.Products.FindAsync(id);
    }
    public async Task AddProductAsync(Product product)
    {
        await context.Products.AddAsync(product);
    }
    public async Task DeleteProductAsync(Product product)
    {
        context.Products.Remove(product);
        await Task.CompletedTask;
    }
    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }
}