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
    private readonly IAddressRepository _addressRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICouponRepository _couponRepository;

    public OrderService(
        IOrderRepository orderRepository,
        IAddressRepository addressRepository,
        IProductRepository productRepository,
        ICouponRepository couponRepository)
    {
        _orderRepository = orderRepository;
        _addressRepository = addressRepository;
        _productRepository = productRepository;
        _couponRepository = couponRepository;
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
        // 1. Validate shipping address existence and ownership
        var address = await _addressRepository.GetByIdAsync(dto.AddressId)
            ?? throw new NotFoundException(nameof(AddressEntity), dto.AddressId);

        if (address.UserId != userId)
            throw new ForbiddenException("You can only use your own shipping addresses.");

        // 2. Group duplicate product IDs and fetch products
        var groupedItems = dto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var productIds = groupedItems.Select(i => i.ProductId);
        var products = await _productRepository.GetByIdsAsync(productIds);

        await using var transaction = await _orderRepository.BeginTransactionAsync();

        var order = new OrderEntity
        {
            UserId = userId,
            AddressId = dto.AddressId,
            Status = OrderStatus.Pending
        };

        decimal subtotalAmount = 0;

        // 3. Loop through items, deduct stock, and calculate subtotalAmount
        foreach (var item in groupedItems)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
                throw new NotFoundException(nameof(ProductEntity), item.ProductId);

            if (product.StockQuantity < item.Quantity)
                throw new BusinessRuleException($"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}.");

            product.StockQuantity -= item.Quantity;

            var orderItem = new OrderItemEntity
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Product = product,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            };

            subtotalAmount += product.Price * item.Quantity;
            order.Items.Add(orderItem);
        }

        // 4. 👇 APPLY COUPON HERE (Right after the foreach loop, before AddAsync)
        decimal discountAmount = 0;
        CouponEntity? appliedCoupon = null;

        if (!string.IsNullOrWhiteSpace(dto.CouponCode))
        {
            appliedCoupon = await _couponRepository.GetByCodeAsync(dto.CouponCode.Trim())
                ?? throw new NotFoundException(nameof(CouponEntity), dto.CouponCode);

            if (!appliedCoupon.IsActive || (appliedCoupon.ExpiresAt.HasValue && appliedCoupon.ExpiresAt.Value <= DateTime.UtcNow))
                throw new BusinessRuleException("This coupon is inactive or has expired.");

            if (await _couponRepository.HasUserUsedCouponAsync(userId, appliedCoupon.Id))
                throw new BusinessRuleException("You have already used this coupon.");

            if (appliedCoupon.MinimumOrderAmount.HasValue && subtotalAmount < appliedCoupon.MinimumOrderAmount.Value)
                throw new BusinessRuleException($"Minimum order amount of {appliedCoupon.MinimumOrderAmount.Value:C} is required for this coupon.");

            discountAmount = Math.Round(subtotalAmount * (appliedCoupon.DiscountPercentage / 100m), 2);
        }

        order.CouponId = appliedCoupon?.Id;
        order.DiscountAmount = discountAmount;
        order.TotalAmount = subtotalAmount - discountAmount;

        // 5. Save order and record coupon usage for this user
        await _orderRepository.AddAsync(order);

        if (appliedCoupon is not null)
        {
            await _couponRepository.AddUsageAsync(new UserCouponUsageEntity
            {
                UserId = userId,
                CouponId = appliedCoupon.Id,
                OrderId = order.Id
            });
        }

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
            DiscountAmount: order.DiscountAmount,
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
