using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Exceptions;
using TechShopApi.Repositories;

namespace TechShopApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<UserEntity> _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<UserEntity> passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email)
            ?? throw new UnauthorizedException();

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
            throw new UnauthorizedException();

        return await IssueTokensAsync(user);
    }

    public async Task LogoutAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException(nameof(UserEntity), userId);

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();
    }


    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(dto.AccessToken);
        var userIdClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("Invalid token claims.");

        var user = await _userRepository.GetByIdAsync(Guid.Parse(userIdClaim))
            ?? throw new UnauthorizedException("User not found.");

        if (user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            throw new UnauthorizedException("Invalid or expired refresh token.");

        return await IssueTokensAsync(user);
    }

    private async Task<AuthResponseDto> IssueTokensAsync(UserEntity user)
    {
        var (accessToken, expiresAt) = _tokenService.GenerateJwtToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync();

        return new AuthResponseDto(
            Token: accessToken,
            RefreshToken: refreshToken,
            ExpiresAt: expiresAt,
            UserId: user.Id,
            Name: user.Name,
            Email: user.Email,
            Role: user.Role
        );
    }
}
