using System.ComponentModel.DataAnnotations;
using TechShopApi.Enums;

namespace TechShopApi.DTOs;

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record RefreshTokenDto(
    [Required] string AccessToken,
    [Required] string RefreshToken
);

public record AuthResponseDto(
    string Token,
    string RefreshToken,
    DateTime ExpiresAt,
    Guid UserId,
    string Name,
    string Email,
    UserRole Role
);
