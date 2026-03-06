namespace API.DTOs;
public class FavoriteDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public string? ProductImageUrl { get; set; }
    public string? CategoryName { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}