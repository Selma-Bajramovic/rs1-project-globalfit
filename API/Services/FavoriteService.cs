using API.DTOs;
using API.Entities;
using API.Interfaces.Repositories;
using API.Interfaces.Services;

namespace API.Services;
public class FavoriteService(IFavoriteRepository favoriteRepo) : IFavoriteService
{
    public async Task<List<FavoriteDto>> GetUserFavoritesAsync(string userId)
    {
        return await favoriteRepo.GetUserFavoritesAsync(userId);
    }

    public async Task<bool> IsFavoriteAsync(string userId, int productId)
    {
        return await favoriteRepo.IsFavoriteAsync(userId, productId);
    }

    public async Task<(bool success, string? error)> ToggleFavoriteAsync(string userId, int productId)
    {
        var existing = await favoriteRepo.GetFavoriteAsync(userId, productId);
        if (existing != null)
        {
            await favoriteRepo.DeleteFavoriteAsync(existing);
        }
        else
        {
            await favoriteRepo.AddFavoriteAsync(new Favorite
            {
                AppUserId = userId,
                ProductId = productId
            });
        }
        await favoriteRepo.SaveAllAsync();
        return (true, null);
    }
}