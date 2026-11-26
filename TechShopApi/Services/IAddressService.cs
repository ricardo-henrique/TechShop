using TechShopApi.DTOs;

namespace TechShopApi.Services;

public interface IAddressService
{
    Task<IEnumerable<AddressResponseDto>> GetUserAddressesAsync(Guid userId);
    Task<AddressResponseDto> GetAddressByIdAsync(Guid id, Guid userId);
    Task<AddressResponseDto> CreateAddressAsync(Guid userId, CreateAddressDto dto);
    Task UpdateAddressAsync(Guid id, Guid userId, UpdateAddressDto dto);
    Task DeleteAddressAsync(Guid id, Guid userId);
}
