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
public class AddressesController : ControllerBase
{
    private readonly IAddressService _service;

    public AddressesController(IAddressService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AddressResponseDto>>> GetMyAddresses()
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.GetUserAddressesAsync(userId));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AddressResponseDto>> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.GetAddressByIdAsync(id, userId));
    }

    [HttpPost]
    public async Task<ActionResult<AddressResponseDto>> Create(CreateAddressDto dto)
    {
        var userId = GetCurrentUserId();
        var created = await _service.CreateAddressAsync(userId, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateAddressDto dto)
    {
        var userId = GetCurrentUserId();
        await _service.UpdateAddressAsync(id, userId, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        await _service.DeleteAddressAsync(id, userId);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("User ID claim is missing.");
        return Guid.Parse(claim);
    }
}
