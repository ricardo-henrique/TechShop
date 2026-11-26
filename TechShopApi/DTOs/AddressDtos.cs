using System.ComponentModel.DataAnnotations;

namespace TechShopApi.DTOs;

public record AddressResponseDto(
    Guid Id,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string ZipCode,
    DateTime CreatedAt
);

public record CreateAddressDto(
    [Required, MaxLength(255)] string Street,
    [Required, MaxLength(20)] string Number,
    [MaxLength(100)] string? Complement,
    [Required, MaxLength(100)] string Neighborhood,
    [Required, MaxLength(100)] string City,
    [Required, StringLength(2, MinimumLength = 2)] string State,
    [Required, StringLength(8, MinimumLength = 8)] string ZipCode
);

public record UpdateAddressDto(
    [Required, MaxLength(255)] string Street,
    [Required, MaxLength(20)] string Number,
    [MaxLength(100)] string? Complement,
    [Required, MaxLength(100)] string Neighborhood,
    [Required, MaxLength(100)] string City,
    [Required, StringLength(2, MinimumLength = 2)] string State,
    [Required, StringLength(8, MinimumLength = 8)] string ZipCode
);
