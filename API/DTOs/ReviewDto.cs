namespace API.DTOs;

public class ReviewDto
{
    public int Id { get; set; }
    public string UserDisplayName { get; set; } = string.Empty;
    public string UserImageUrl { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class CreateReviewDto
{
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}