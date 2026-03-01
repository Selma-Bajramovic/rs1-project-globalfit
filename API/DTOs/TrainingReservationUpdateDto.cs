using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class TrainingReservationUpdateDto
{
    [Required]
    public string Date { get; set; } = string.Empty;

    [Required]
    public string StartTime { get; set; } = string.Empty;
}