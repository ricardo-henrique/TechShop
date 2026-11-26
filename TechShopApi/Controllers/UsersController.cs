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
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    // Any authenticated user: View own profile
    [HttpGet("me")]
    public async Task<ActionResult<UserResponseDto>> GetMyProfile()
    {
        var userId = GetCurrentUserId();
        return Ok(await _service.GetUserByIdAsync(userId));
    }

    // Any authenticated user: Update own profile
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(UpdateUserDto dto)
    {
        var userId = GetCurrentUserId();
        await _service.UpdateUserAsync(userId, dto);
        return NoContent();
    }

    // Admin only: List all users
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllUsersAsync());
    }

    // Admin only: View any user by ID
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserResponseDto>> GetById(Guid id)
    {
        return Ok(await _service.GetUserByIdAsync(id));
    }

    // Admin only: Assign role (Customer, Seller, Admin)
    [HttpPatch("{id:guid}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateRole(Guid id, UpdateUserRoleDto dto)
    {
        await _service.UpdateUserRoleAsync(id, dto);
        return NoContent();
    }

    // Admin only: Delete user
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteUserAsync(id);
        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("User ID claim is missing.");
        return Guid.Parse(claim);
    }
}
