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
public class CouponsController : ControllerBase
{
    private readonly ICouponService _service;

    public CouponsController(ICouponService service)
    {
        _service = service;
    }

    // Customer: Preview coupon validity and discount before placing an order
    [HttpGet("validate/{code}")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<CouponValidationResponseDto>> Validate(
        string code,
        [FromQuery] decimal? subtotal = null)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("User ID claim is missing.");

        var result = await _service.ValidateCouponAsync(code, Guid.Parse(claim), subtotal);
        return Ok(result);
    }

    // Seller & Admin: List all coupons
    [HttpGet]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<ActionResult<IEnumerable<CouponResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllCouponsAsync());
    }

    // Seller & Admin: Create a new coupon
    [HttpPost]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<ActionResult<CouponResponseDto>> Create(CreateCouponDto dto)
    {
        var created = await _service.CreateCouponAsync(dto);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    // Seller & Admin: Delete a coupon
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteCouponAsync(id);
        return NoContent();
    }
}
