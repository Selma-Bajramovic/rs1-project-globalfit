using API.DTOs;

namespace API.Interfaces.Services;
public interface IFavoriteService
{
    Task<List<FavoriteDto>> GetUserFavoritesAsync(string userId);
    Task<bool> IsFavoriteAsync(string userId, int productId);
    Task<(bool success, string? error)> ToggleFavoriteAsync(string userId, int productId);
}