using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateOrderDto
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Address { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = null!;

    [MaxLength(500)]
    public string? DeliveryNote { get; set; }

    [Required]
    public List<CreateOrderItemDto> Items { get; set; } = [];
}