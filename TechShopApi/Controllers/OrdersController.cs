using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechShopApi.DTOs;
using TechShopApi.Exceptions;
using TechShopApi.Services;

namespace TechShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    // Seller & Admin: Read all orders
    [HttpGet]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetAllOrders()
    {
        return Ok(await _service.GetAllOrdersAsync());
    }

    // Seller & Admin: Read specific order by ID
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<ActionResult<OrderResponseDto>> GetOrderById(Guid id)
    {
        return Ok(await _service.GetOrderByIdAsync(id));
    }

    // Customer: Read only their own orders
    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetMyOrders()
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.GetOrdersByUserIdAsync(userId));
    }

    // Customer: Place a new order
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<OrderResponseDto>> CreateOrder(CreateOrderDto dto)
    {
        var userId = GetCurrentUserId();
        var created = await _service.CreateOrderAsync(userId, dto);
        return CreatedAtAction(nameof(GetMyOrders), new { id = created.Id }, created);
    }

    // Seller & Admin: Update order fulfillment status (Paid, Shipped, Delivered)
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<IActionResult> UpdateOrderStatus(Guid id, UpdateOrderStatusDto dto)
    {
        await _service.UpdateOrderStatusAsync(id, dto);
        return NoContent();
    }


    // Customer: Cancel their own pending order
    [HttpPatch("{id:guid}/cancel")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CancelOrder(Guid id)
    {
        var userId = GetCurrentUserId();
        await _service.CancelOrderAsync(id, userId);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("User ID claim is missing.");
        return Guid.Parse(claim);
    }
}
