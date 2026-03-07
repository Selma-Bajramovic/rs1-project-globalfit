using API.Data;
using API.DTOs;
using API.Entities;
using API.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController(AppDbContext context) : ControllerBase
{
    [HttpGet("{productId}")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(int productId)
    {
        var reviews = await context.Reviews
            .Where(r => r.ProductId == productId)
            .Include(r => r.User)
            .OrderByDescending(r => r.CreatedAtUtc)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                UserDisplayName = r.User.DisplayName,
                UserImageUrl = r.User.ImageUrl,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAtUtc = r.CreatedAtUtc
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [Authorize]
    [HttpGet("{productId}/my-review")]
    public async Task<ActionResult<ReviewDto?>> GetMyReview(int productId)
    {
        var userId = User.GetUserId();
        var review = await context.Reviews
            .Where(r => r.ProductId == productId && r.AppUserId == userId)
            .Include(r => r.User)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                UserDisplayName = r.User.DisplayName,
                UserImageUrl = r.User.ImageUrl,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAtUtc = r.CreatedAtUtc
            })
            .FirstOrDefaultAsync();

        return Ok(review);
    }

    [Authorize]
    [HttpGet("{productId}/can-review")]
    public async Task<ActionResult<bool>> CanReview(int productId)
    {
        var userId = User.GetUserId();
        var hasPurchased = await context.Orders
            .Where(o => o.AppUserId == userId)
            .AnyAsync(o => o.Items.Any(i => i.ProductId == productId));

        return Ok(hasPurchased);
    }

    [Authorize]
    [HttpPost("{productId}")]
    public async Task<ActionResult<ReviewDto>> CreateReview(int productId, CreateReviewDto dto)
    {
        var userId = User.GetUserId();

        var hasPurchased = await context.Orders
            .Where(o => o.AppUserId == userId)
            .AnyAsync(o => o.Items.Any(i => i.ProductId == productId));

        if (!hasPurchased)
            return BadRequest(new { error = "You can only review products you have purchased." });

        var existing = await context.Reviews
            .AnyAsync(r => r.AppUserId == userId && r.ProductId == productId);

        if (existing)
            return BadRequest(new { error = "You have already reviewed this product." });

        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(new { error = "Rating must be between 1 and 5." });

        var review = new Review
        {
            AppUserId = userId,
            ProductId = productId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAtUtc = DateTime.UtcNow
        };

        context.Reviews.Add(review);
        await context.SaveChangesAsync();

        await context.Entry(review).Reference(r => r.User).LoadAsync();

        return Ok(new ReviewDto
        {
            Id = review.Id,
            UserDisplayName = review.User.DisplayName,
            UserImageUrl = review.User.ImageUrl,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAtUtc = review.CreatedAtUtc
        });
    }

    [Authorize]
    [HttpDelete("{productId}")]
    public async Task<IActionResult> DeleteReview(int productId)
    {
        var userId = User.GetUserId();
        var review = await context.Reviews
            .FirstOrDefaultAsync(r => r.AppUserId == userId && r.ProductId == productId);

        if (review == null) return NotFound();

        context.Reviews.Remove(review);
        await context.SaveChangesAsync();
        return NoContent();
    }
}