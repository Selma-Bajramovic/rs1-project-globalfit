namespace API.DTOs;

public class MemberDto
{
    public required string Id { get; set; }
    public required string DisplayName { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int Age { get; set; }
    public required string Gender { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public DateTime LastActive { get; set; }
    public List<PhotoDto> Photos { get; set; } = [];
}

public class PhotoDto
{
    public int Id { get; set; }
    public required string Url { get; set; }
    public string? PublicId { get; set; }
}