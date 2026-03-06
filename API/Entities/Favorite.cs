namespace API.Entities;
public class Favorite
{
    public int Id { get; set; }
    public required string AppUserId { get; set; }
    public AppUser User { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}