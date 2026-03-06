using API.Data;
using API.DTOs;
using API.Entities;
using API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repositories;
public class FavoriteRepository(AppDbContext context) : IFavoriteRepository
{
    public async Task<List<FavoriteDto>> GetUserFavoritesAsync(string userId)
    {
        return await context.Favorites
            .Where(f => f.AppUserId == userId)
            .Include(f => f.Product).ThenInclude(p => p.Category)
            .Select(f => new FavoriteDto
            {
                Id = f.Id,
                ProductId = f.ProductId,
                ProductName = f.Product.Name,
                ProductPrice = f.Product.Price,
                ProductImageUrl = f.Product.ImageUrl,
                CategoryName = f.Product.Category != null ? f.Product.Category.Name : null,
                CreatedAtUtc = f.CreatedAtUtc
            })
            .ToListAsync();
    }

    public async Task<bool> IsFavoriteAsync(string userId, int productId)
    {
        return await context.Favorites
            .AnyAsync(f => f.AppUserId == userId && f.ProductId == productId);
    }

    public async Task AddFavoriteAsync(Favorite favorite)
    {
        await context.Favorites.AddAsync(favorite);
    }

    public async Task<Favorite?> GetFavoriteAsync(string userId, int productId)
    {
        return await context.Favorites
            .FirstOrDefaultAsync(f => f.AppUserId == userId && f.ProductId == productId);
    }

    public async Task DeleteFavoriteAsync(Favorite favorite)
    {
        context.Favorites.Remove(favorite);
        await Task.CompletedTask;
    }

    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }
}