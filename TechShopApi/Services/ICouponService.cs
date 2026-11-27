using TechShopApi.DTOs;

namespace TechShopApi.Services;

public interface ICouponService
{
    Task<IEnumerable<CouponResponseDto>> GetAllCouponsAsync();
    Task<CouponValidationResponseDto> ValidateCouponAsync(string code, Guid userId, decimal? subtotal = null);
    Task<CouponResponseDto> CreateCouponAsync(CreateCouponDto dto);
    Task DeleteCouponAsync(Guid id);
}
