using System.Security.Claims;
using API.Controllers;
using API.Data;
using API.DTOs;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Tests;

public class ReviewsControllerTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ReviewsController _controller;
    private const string TestUserId = "user-123";
    private const string OtherUserId = "user-456";

    public ReviewsControllerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // unique per test
            .Options;

        _context = new AppDbContext(options);
        _controller = new ReviewsController(_context);

        SetAuthenticatedUser(TestUserId);
        SeedDatabase();
    }

    // ──────────────────────────────────────────────
    // Helper metode
    // ──────────────────────────────────────────────

    private void SetAuthenticatedUser(string userId)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    private void SeedDatabase()
    {
        // Seed korisnici
        var user1 = new AppUser
        {
            Id = TestUserId,
            UserName = "marko@example.com",
            DisplayName = "Marko",
            ImageUrl = ""
        };
        var user2 = new AppUser
        {
            Id = OtherUserId,
            UserName = "ana@example.com",
            DisplayName = "Ana",
            ImageUrl = ""
        };

        // Seed kategorija i proizvod
        var category = new ProductCategory { Id = 1, Name = "Proteini" };
        var product = new Product
        {
            Id = 1,
            Name = "Whey Protein",
            Price = 59.99m,
            Stock = 50,
            CategoryId = 1
        };

        // Seed order — TestUserId je kupio product 1
        var order = new Order
        {
            Id = 1,
            AppUserId = TestUserId,
            FullName = "Marko Markovic",
            Address = "Sarajevska 1",
            City = "Sarajevo",
            Phone = "061-000-000",
            Status = "Delivered",
            TotalAmount = 59.99m,
            Items = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = 1,
                    ProductId = 1,
                    ProductName = "Whey Protein",
                    UnitPrice = 59.99m,
                    Quantity = 1
                }
            }
        };

        // OtherUserId NIJE kupio product 1 (nema order)

        // Seed review od OtherUserId (da testiramo da TestUserId može još jednom)
        var existingReview = new Review
        {
            Id = 1,
            AppUserId = OtherUserId,
            ProductId = 1,
            Rating = 4,
            Comment = "Odličan protein!",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            User = user2,
            Product = product
        };

        _context.Users.AddRange(user1, user2);
        _context.ProductCategories.Add(category);
        _context.Products.Add(product);
        _context.Orders.Add(order);
        _context.Reviews.Add(existingReview);
        _context.SaveChanges();
    }

    // ──────────────────────────────────────────────
    // GetReviews
    // ──────────────────────────────────────────────

    [Fact]
    public async Task GetReviews_ReturnsOk_WithReviewsForProduct()
    {
        // Act
        var result = await _controller.GetReviews(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var reviews = Assert.IsAssignableFrom<IEnumerable<ReviewDto>>(okResult.Value);
        Assert.Single(reviews);
        Assert.Equal(4, reviews.First().Rating);
    }

    [Fact]
    public async Task GetReviews_ReturnsEmptyList_WhenNoReviewsExist()
    {
        // Product 2 nema reviewova
        var result = await _controller.GetReviews(2);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var reviews = Assert.IsAssignableFrom<IEnumerable<ReviewDto>>(okResult.Value);
        Assert.Empty(reviews);
    }

    // ──────────────────────────────────────────────
    // CreateReview
    // ──────────────────────────────────────────────

    [Fact]
    public async Task CreateReview_ReturnsOk_WhenValid()
    {
        // TestUserId je kupio product 1, još nema review
        var dto = new CreateReviewDto { Rating = 5, Comment = "Super!" };

        var result = await _controller.CreateReview(1, dto);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var review = Assert.IsType<ReviewDto>(okResult.Value);
        Assert.Equal(5, review.Rating);
        Assert.Equal("Super!", review.Comment);
    }

    [Fact]
    public async Task CreateReview_ReturnsBadRequest_WhenUserHasNotPurchasedProduct()
    {
        // OtherUserId nije kupio product 1
        SetAuthenticatedUser(OtherUserId);
        // Brišemo postojeći review od OtherUserId da ne blokira na "already reviewed"
        // Ovdje testiramo product 2 koji niko nije kupio
        var dto = new CreateReviewDto { Rating = 3, Comment = "Ok." };

        var result = await _controller.CreateReview(2, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task CreateReview_ReturnsBadRequest_WhenRatingOutOfRange()
    {
        // TestUserId je kupio product 1, ali šalje rating = 6
        var dto = new CreateReviewDto { Rating = 6, Comment = "Invalid rating" };

        var result = await _controller.CreateReview(1, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task CreateReview_ReturnsBadRequest_WhenRatingIsBelowMinimum()
    {
        // TestUserId je kupio product 1, ali šalje rating = 0
        var dto = new CreateReviewDto { Rating = 0, Comment = "Too low" };

        var result = await _controller.CreateReview(1, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequest.Value);
    }

    [Fact]
    public async Task CreateReview_ReturnsBadRequest_WhenUserAlreadyReviewed()
    {
        // OtherUserId već ima review za product 1 (seedano)
        SetAuthenticatedUser(OtherUserId);

        // Ali OtherUserId treba biti označen kao kupac product 1 za ovaj test
        // Dodajemo order za OtherUserId
        _context.Orders.Add(new Order
        {
            Id = 99,
            AppUserId = OtherUserId,
            FullName = "Ana",
            Address = "Test",
            City = "Test",
            Phone = "000",
            Status = "Delivered",
            TotalAmount = 59.99m,
            Items = new List<OrderItem>
            {
                new OrderItem { ProductId = 1, ProductName = "Whey Protein", UnitPrice = 59.99m, Quantity = 1 }
            }
        });
        await _context.SaveChangesAsync();

        var dto = new CreateReviewDto { Rating = 2, Comment = "Duplicate review" };

        var result = await _controller.CreateReview(1, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequest.Value);
    }

    // ──────────────────────────────────────────────
    // DeleteReview
    // ──────────────────────────────────────────────

    [Fact]
    public async Task DeleteReview_ReturnsNoContent_WhenReviewExists()
    {
        // OtherUserId ima review (Id=1) za product 1
        SetAuthenticatedUser(OtherUserId);

        var result = await _controller.DeleteReview(1);

        Assert.IsType<NoContentResult>(result);
        Assert.False(await _context.Reviews.AnyAsync(r => r.AppUserId == OtherUserId && r.ProductId == 1));
    }

    [Fact]
    public async Task DeleteReview_ReturnsNotFound_WhenReviewDoesNotExist()
    {
        // TestUserId nema review za product 1 (OtherUserId ima)
        var result = await _controller.DeleteReview(1);

        Assert.IsType<NotFoundResult>(result);
    }

    // ──────────────────────────────────────────────
    // CanReview
    // ──────────────────────────────────────────────

    [Fact]
    public async Task CanReview_ReturnsTrue_WhenUserHasPurchasedProduct()
    {
        // TestUserId ima order s product 1
        var result = await _controller.CanReview(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(true, okResult.Value);
    }

    [Fact]
    public async Task CanReview_ReturnsFalse_WhenUserHasNotPurchasedProduct()
    {
        // TestUserId nije kupio product 2
        var result = await _controller.CanReview(2);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(false, okResult.Value);
    }

    // ──────────────────────────────────────────────
    // Cleanup
    // ──────────────────────────────────────────────

    public void Dispose()
    {
        _context.Dispose();
    }
}