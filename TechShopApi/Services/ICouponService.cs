using TechShopApi.DTOs;

namespace TechShopApi.Services;

public interface ICouponService
{
    Task<IEnumerable<CouponResponseDto>> GetAllCouponsAsync();
    Task<CouponResponseDto> CreateCouponAsync(CreateCouponDto dto);
    Task DeleteCouponAsync(Guid id);
}
