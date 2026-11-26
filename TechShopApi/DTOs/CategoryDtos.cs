using System.ComponentModel.DataAnnotations;

namespace TechShopApi.DTOs;

public record CategoryResponseDto(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt
);

public record CreateCategoryDto(
    [Required, MaxLength(100)] string Name,
    [MaxLength(500)] string? Description
);

public record UpdateCategoryDto(
    [Required, MaxLength(100)] string Name,
    [MaxLength(500)] string? Description
);
