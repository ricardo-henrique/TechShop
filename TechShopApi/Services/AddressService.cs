using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Exceptions;
using TechShopApi.Repositories;

namespace TechShopApi.Services;

public class AddressService : IAddressService
{
    private readonly IAddressRepository _repository;

    public AddressService(IAddressRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AddressResponseDto>> GetUserAddressesAsync(Guid userId)
    {
        var addresses = await _repository.GetByUserIdAsync(userId);
        return addresses.Select(MapToDto);
    }

    public async Task<AddressResponseDto> GetAddressByIdAsync(Guid id, Guid userId)
    {
        var address = await GetAndVerifyOwnershipAsync(id, userId);
        return MapToDto(address);
    }

    public async Task<AddressResponseDto> CreateAddressAsync(Guid userId, CreateAddressDto dto)
    {
        var address = new AddressEntity
        {
            UserId = userId,
            Street = dto.Street,
            Number = dto.Number,
            Complement = dto.Complement,
            Neighborhood = dto.Neighborhood,
            City = dto.City,
            State = dto.State.ToUpperInvariant(),
            ZipCode = dto.ZipCode,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(address);
        await _repository.SaveChangesAsync();

        return MapToDto(address);
    }

    public async Task UpdateAddressAsync(Guid id, Guid userId, UpdateAddressDto dto)
    {
        var address = await GetAndVerifyOwnershipAsync(id, userId);

        address.Street = dto.Street;
        address.Number = dto.Number;
        address.Complement = dto.Complement;
        address.Neighborhood = dto.Neighborhood;
        address.City = dto.City;
        address.State = dto.State.ToUpperInvariant();
        address.ZipCode = dto.ZipCode;
        address.UpdatedAt = DateTime.UtcNow;

        _repository.Update(address);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteAddressAsync(Guid id, Guid userId)
    {
        var address = await GetAndVerifyOwnershipAsync(id, userId);

        _repository.Delete(address);
        await _repository.SaveChangesAsync();
    }

    private async Task<AddressEntity> GetAndVerifyOwnershipAsync(Guid id, Guid userId)
    {
        var address = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(AddressEntity), id);

        if (address.UserId != userId)
            throw new ForbiddenException("You do not have permission to access this address.");

        return address;
    }

    private static AddressResponseDto MapToDto(AddressEntity address) =>
        new(
            Id: address.Id,
            Street: address.Street,
            Number: address.Number,
            Complement: address.Complement,
            Neighborhood: address.Neighborhood,
            City: address.City,
            State: address.State,
            ZipCode: address.ZipCode,
            CreatedAt: address.CreatedAt
        );
}
