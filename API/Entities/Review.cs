namespace API.Entities;

public class Review
{
    public int Id { get; set; }
    public string AppUserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}