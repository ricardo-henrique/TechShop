using TechShopApi.DTOs;

namespace TechShopApi.Services;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto> GetUserByIdAsync(Guid id);
    Task<UserResponseDto> RegisterUserAsync(RegisterUserDto dto);
    Task UpdateUserAsync(Guid id, UpdateUserDto dto);
    Task UpdateUserRoleAsync(Guid id, UpdateUserRoleDto dto);
    Task DeleteUserAsync(Guid id);
}
