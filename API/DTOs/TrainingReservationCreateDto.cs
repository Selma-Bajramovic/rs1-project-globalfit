using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class TrainingReservationCreateDto
{
    [Required]
    public string TrainerName { get; set; } = string.Empty;

    [Required]
    public string Date { get; set; } = string.Empty;

    [Required]
    public string StartTime { get; set; } = string.Empty;
}