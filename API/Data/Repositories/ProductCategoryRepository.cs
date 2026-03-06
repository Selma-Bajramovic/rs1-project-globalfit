using API.DTOs;
using API.Entities;
using API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repositories;

public class ProductCategoryRepository(AppDbContext context) : IProductCategoryRepository
{
    public async Task<IEnumerable<ProductCategoryDto>> GetCategoriesAsync()
    {
        return await context.ProductCategories
            .Select(x => new ProductCategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            })
            .ToListAsync();
    }

    public async Task<ProductCategoryDto?> GetCategoryByIdAsync(int id)
    {
        return await context.ProductCategories
            .Where(x => x.Id == id)
            .Select(x => new ProductCategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProductCategory?> GetCategoryEntityByIdAsync(int id)
    {
        return await context.ProductCategories.FindAsync(id);
    }

    public async Task AddCategoryAsync(ProductCategory category)
    {
        await context.ProductCategories.AddAsync(category);
    }

    public async Task DeleteCategoryAsync(ProductCategory category)
    {
        context.ProductCategories.Remove(category);
        await Task.CompletedTask;
    }

    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }

    public async Task<bool> CategoryNameExistsAsync(string name, int? excludeId = null)
    {
        var query = context.ProductCategories
            .Where(x => x.Name.ToLower() == name.ToLower());

        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> CategoryHasProductsAsync(int id)
    {
        return await context.Products.AnyAsync(x => x.CategoryId == id);
    }
}