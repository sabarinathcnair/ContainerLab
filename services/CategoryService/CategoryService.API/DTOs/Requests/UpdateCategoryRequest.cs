using System.ComponentModel.DataAnnotations;

namespace CategoryService.API.DTOs.Requests;

public sealed class UpdateCategoryRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; init; }
}
