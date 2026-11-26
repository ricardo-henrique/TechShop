using System.ComponentModel.DataAnnotations;
using TechShopApi.Enums;

namespace TechShopApi.DTOs;

public record OrderItemRequestDto(
    [Required] Guid ProductId,
    [Range(1, 1000)] int Quantity
);

public record CreateOrderDto(
    [Required] Guid AddressId,
    [Required, MinLength(1)] List<OrderItemRequestDto> Items,
    [MaxLength(50)] string? CouponCode = null
);

public record UpdateOrderStatusDto(
    [Required] OrderStatus Status
);

public record OrderItemResponseDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);

public record OrderResponseDto(
    Guid Id,
    Guid UserId,
    Guid AddressId,
    OrderStatus Status,
    decimal DiscountAmount,
    decimal TotalAmount,
    DateTime CreatedAt,
    List<OrderItemResponseDto> Items
);
