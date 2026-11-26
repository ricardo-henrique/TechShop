using System.ComponentModel.DataAnnotations;
using TechShopApi.Enums;

namespace TechShopApi.DTOs;

public record UserResponseDto(
    Guid id,
    string Name,
    string Email,
    int Age,
    string Cpf,
    UserRole Role,
    DateTime createdAt
);

public record RegisterUserDto(
    [Required, MaxLength(255)] string Name,
    [Required, EmailAddress, MaxLength(255)] string Email,
    [Required, MinLength(6), MaxLength(255)] string Password,
    [Range(18, 120)] int Age,
    [Required, StringLength(11, MinimumLength = 11)] string Cpf
);

public record UpdateUserDto(
    [Required, MaxLength(255)] string Name,
    [Range(18, 120)] int Age
);

public record UpdateUserRoleDto(
    [Required] UserRole Role
);