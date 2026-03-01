using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class MemberCreateDto
{
    [Required]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}