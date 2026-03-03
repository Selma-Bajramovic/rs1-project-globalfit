using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateProductCategoryDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    [MaxLength(200)]
    public string? Description { get; set; }
}