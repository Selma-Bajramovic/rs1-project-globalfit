using API.Extensions;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FavoritesController(IFavoriteService favoriteService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyFavorites()
    {
        var userId = User.GetUserId();
        var favorites = await favoriteService.GetUserFavoritesAsync(userId);
        return Ok(favorites);
    }

    [HttpGet("{productId}/is-favorite")]
    public async Task<IActionResult> IsFavorite(int productId)
    {
        var userId = User.GetUserId();
        var result = await favoriteService.IsFavoriteAsync(userId, productId);
        return Ok(result);
    }

    [HttpPost("{productId}/toggle")]
    public async Task<IActionResult> Toggle(int productId)
    {
        var userId = User.GetUserId();
        var result = await favoriteService.ToggleFavoriteAsync(userId, productId);
        if (result.error != null) return BadRequest(new { error = result.error });
        return Ok();
    }
}