using System.ComponentModel.DataAnnotations;

namespace TechShopApi.DTOs;

public record CouponResponseDto(
    Guid Id,
    string Code,
    decimal DiscountPercentage,
    decimal? MinimumOrderAmount,
    DateTime? ExpiresAt,
    bool IsActive,
    DateTime CreatedAt
);

public record CreateCouponDto(
    [Required, MaxLength(50)] string Code,
    [Range(1, 100)] decimal DiscountPercentage,
    [Range(0.01, 999999.99)] decimal? MinimumOrderAmount,
    DateTime? ExpiresAt
);

public record CouponValidationResponseDto(
    string Code,
    decimal DiscountPercentage,
    decimal? MinimumOrderAmount,
    decimal? DiscountAmount,
    decimal? FinalTotal,
    DateTime? ExpiresAt
);
