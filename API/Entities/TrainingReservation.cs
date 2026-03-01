using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API.Entities;

public class TrainingReservation
{
    public int Id { get; set; }

    public string AppUserId { get; set; } = null!;

    [Required]
    public string TrainerName { get; set; } = null!;

    [Required]
    public DateOnly Date { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation property
    [JsonIgnore]
    public AppUser? User { get; set; }
}