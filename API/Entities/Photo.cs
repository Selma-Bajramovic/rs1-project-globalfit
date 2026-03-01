using System.Text.Json.Serialization;

namespace API.Entities;

public class Photo
{
    public int Id { get; set; }
    public required string Url { get; set; }
    public string? PublicId { get; set; }
    public required string AppUserId { get; set; }
    [JsonIgnore]
    public AppUser User { get; set; } = null!;
}