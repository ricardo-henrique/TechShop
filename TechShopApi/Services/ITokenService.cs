using System.Security.Claims;
using TechShopApi.Entities;

namespace TechShopApi.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateJwtToken(UserEntity user);
    string GenerateRefreshToken();
    ClaimsPrincipal GetPrincipalFromExpiredToken(string expiredToken);
}
