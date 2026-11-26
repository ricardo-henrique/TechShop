using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Exceptions;
using TechShopApi.Repositories;

namespace TechShopApi.Services;

public class CouponService : ICouponService
{
    private readonly ICouponRepository _repository;

    public CouponService(ICouponRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CouponResponseDto>> GetAllCouponsAsync()
    {
        var coupons = await _repository.GetAllAsync();
        return coupons.Select(MapToDto);
    }

    public async Task<CouponResponseDto> CreateCouponAsync(CreateCouponDto dto)
    {
        var normalizedCode = dto.Code.Trim().ToUpperInvariant();

        if (await _repository.ExistsByCodeAsync(normalizedCode))
            throw new ConflictException($"Coupon code '{normalizedCode}' already exists.");

        if (dto.ExpiresAt.HasValue && dto.ExpiresAt.Value <= DateTime.UtcNow)
            throw new BusinessRuleException("Coupon expiration date must be in the future.");

        var coupon = new CouponEntity
        {
            Code = normalizedCode,
            DiscountPercentage = dto.DiscountPercentage,
            MinimumOrderAmount = dto.MinimumOrderAmount,
            ExpiresAt = dto.ExpiresAt,
            IsActive = true
        };

        await _repository.AddAsync(coupon);
        await _repository.SaveChangesAsync();

        return MapToDto(coupon);
    }

    public async Task DeleteCouponAsync(Guid id)
    {
        var coupon = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(CouponEntity), id);

        _repository.Delete(coupon);
        await _repository.SaveChangesAsync();
    }

    private static CouponResponseDto MapToDto(CouponEntity coupon) =>
        new(
            Id: coupon.Id,
            Code: coupon.Code,
            DiscountPercentage: coupon.DiscountPercentage,
            MinimumOrderAmount: coupon.MinimumOrderAmount,
            ExpiresAt: coupon.ExpiresAt,
            IsActive: coupon.IsActive,
            CreatedAt: coupon.CreatedAt
        );
}
