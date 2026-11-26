using Microsoft.AspNetCore.Identity;
using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Enums;
using TechShopApi.Exceptions;
using TechShopApi.Repositories;

namespace TechShopApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher<UserEntity> _passwordHasher;

    public UserService(IUserRepository repository, IPasswordHasher<UserEntity> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserResponseDto> GetUserByIdAsync(Guid id)
    {
        var user = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(UserEntity), id);

        return MapToDto(user);
    }

    public async Task<UserResponseDto> RegisterUserAsync(RegisterUserDto dto)
    {
        if (await _repository.ExistsByEmailOrCpfAsync(dto.Email, dto.Cpf))
            throw new ConflictException("A user with this Email or CPF already exists.");

        var user = new UserEntity
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            Cpf = dto.Cpf,
            Role = UserRole.Customer, // Locked to Customer on public registration
            CreatedAt = DateTime.UtcNow
        };

        user.Password = _passwordHasher.HashPassword(user, dto.Password);

        await _repository.AddAsync(user);
        await _repository.SaveChangesAsync();

        return MapToDto(user);
    }

    public async Task UpdateUserAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(UserEntity), id);

        user.Name = dto.Name;
        user.Age = dto.Age;
        user.UpdatedAt = DateTime.UtcNow;

        _repository.Update(user);
        await _repository.SaveChangesAsync();
    }

    public async Task UpdateUserRoleAsync(Guid id, UpdateUserRoleDto dto)
    {
        var user = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(UserEntity), id);

        user.Role = dto.Role;
        user.UpdatedAt = DateTime.UtcNow;

        _repository.Update(user);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var user = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(UserEntity), id);

        _repository.Delete(user);
        await _repository.SaveChangesAsync();
    }

    private static UserResponseDto MapToDto(UserEntity user) =>
        new(user.Id, user.Name, user.Email, user.Age, user.Cpf, user.Role, user.CreatedAt);
}
