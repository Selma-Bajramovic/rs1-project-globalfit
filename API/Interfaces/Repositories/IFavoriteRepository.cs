using API.DTOs;
using API.Entities;

namespace API.Interfaces.Repositories;
public interface IFavoriteRepository
{
    Task<List<FavoriteDto>> GetUserFavoritesAsync(string userId);
    Task<bool> IsFavoriteAsync(string userId, int productId);
    Task AddFavoriteAsync(Favorite favorite);
    Task<Favorite?> GetFavoriteAsync(string userId, int productId);
    Task DeleteFavoriteAsync(Favorite favorite);
    Task<bool> SaveAllAsync();
}