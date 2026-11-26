using System.ComponentModel.DataAnnotations;

namespace TechShopApi.DTOs;

public record ProductResponseDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId,
    string CategoryName,
    DateTime CreatedAt
);

public record CreateProductDto(
    [Required, MaxLength(150)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(0.01, 999999.99)] decimal Price,
    [Range(0, int.MaxValue)] int StockQuantity,
    [Required] Guid CategoryId
);

public record UpdateProductDto(
    [Required, MaxLength(150)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(0.01, 999999.99)] decimal Price,
    [Range(0, int.MaxValue)] int StockQuantity,
    [Required] Guid CategoryId
);
