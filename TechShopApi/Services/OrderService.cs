using Microsoft.EntityFrameworkCore;
using TechShopApi.Database;
using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Enums;
using TechShopApi.Exceptions;
using TechShopApi.Repositories;

namespace TechShopApi.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly AppDbContext _context;

    public OrderService(IOrderRepository orderRepository, AppDbContext context)
    {
        _orderRepository = orderRepository;
        _context = context;
    }

    public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return orders.Select(MapToDto);
    }

    public async Task<OrderResponseDto> GetOrderByIdAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(id)
            ?? throw new NotFoundException(nameof(OrderEntity), id);

        return MapToDto(order);
    }

    public async Task<IEnumerable<OrderResponseDto>> GetOrdersByUserIdAsync(Guid userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);
        return orders.Select(MapToDto);
    }

    public async Task<OrderResponseDto> CreateOrderAsync(Guid userId, CreateOrderDto dto)
    {
        // 1. Validate that the shipping address exists and belongs to the customer
        var address = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == dto.AddressId)
            ?? throw new NotFoundException(nameof(AddressEntity), dto.AddressId);

        if (address.UserId != userId)
            throw new ForbiddenException("You can only use your own shipping addresses.");

        // 2. Group duplicate product IDs in case the request sends the same product twice
        var groupedItems = dto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var productIds = groupedItems.Select(i => i.ProductId).ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        var order = new OrderEntity
        {
            UserId = userId,
            AddressId = dto.AddressId,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        decimal totalAmount = 0;

        foreach (var item in groupedItems)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
                throw new NotFoundException(nameof(ProductEntity), item.ProductId);

            if (product.StockQuantity < item.Quantity)
                throw new BusinessRuleException($"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}.");

            // Deduct stock
            product.StockQuantity -= item.Quantity;
            product.UpdatedAt = DateTime.UtcNow;

            var orderItem = new OrderItemEntity
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Product = product,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                CreatedAt = DateTime.UtcNow
            };

            totalAmount += product.Price * item.Quantity;
            order.Items.Add(orderItem);
        }

        order.TotalAmount = totalAmount;

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();
        await transaction.CommitAsync();

        return MapToDto(order);
    }

    public async Task UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto dto)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId)
            ?? throw new NotFoundException(nameof(OrderEntity), orderId);

        if (order.Status is OrderStatus.Cancelled or OrderStatus.Delivered)
            throw new BusinessRuleException($"Cannot change status of an order that is already '{order.Status}'.");

        if (dto.Status == OrderStatus.Cancelled)
            throw new BusinessRuleException("Orders can only be cancelled by the customer while pending.");

        order.Status = dto.Status;
        order.UpdatedAt = DateTime.UtcNow;

        await _orderRepository.SaveChangesAsync();
    }


    public async Task CancelOrderAsync(Guid orderId, Guid userId)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId)
            ?? throw new NotFoundException(nameof(OrderEntity), orderId);

        if (order.UserId != userId)
            throw new ForbiddenException("You can only cancel your own orders.");

        if (order.Status is not OrderStatus.Pending)
            throw new BusinessRuleException($"Cannot cancel an order with status '{order.Status}'.");

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;

        // Restore product stock quantities
        foreach (var item in order.Items)
        {
            item.Product.StockQuantity += item.Quantity;
            item.Product.UpdatedAt = DateTime.UtcNow;
        }

        await _orderRepository.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static OrderResponseDto MapToDto(OrderEntity order) =>
        new(
            Id: order.Id,
            UserId: order.UserId,
            AddressId: order.AddressId,
            Status: order.Status,
            TotalAmount: order.TotalAmount,
            CreatedAt: order.CreatedAt,
            Items: order.Items.Select(i => new OrderItemResponseDto(
                ProductId: i.ProductId,
                ProductName: i.Product?.Name ?? string.Empty,
                Quantity: i.Quantity,
                UnitPrice: i.UnitPrice,
                Subtotal: i.UnitPrice * i.Quantity
            )).ToList()
        );
}
