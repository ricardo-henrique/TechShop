using TechShopApi.DTOs;

namespace TechShopApi.Services;

public interface IOrderService
{
    Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync();
    Task<OrderResponseDto> GetOrderByIdAsync(Guid id);
    Task<IEnumerable<OrderResponseDto>> GetOrdersByUserIdAsync(Guid userId);
    Task<OrderResponseDto> CreateOrderAsync(Guid userId, CreateOrderDto dto);
    Task UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto dto);
    Task CancelOrderAsync(Guid orderId, Guid userId);
}
