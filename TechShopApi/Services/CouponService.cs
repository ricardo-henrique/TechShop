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

    public async Task<CouponValidationResponseDto> ValidateCouponAsync(string code, Guid userId, decimal? subtotal = null)
    {
        var normalizedCode = code.Trim().ToUpperInvariant();

        var coupon = await _repository.GetByCodeAsync(normalizedCode)
            ?? throw new NotFoundException(nameof(CouponEntity), normalizedCode);

        if (!coupon.IsActive || (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value <= DateTime.UtcNow))
            throw new BusinessRuleException("This coupon is inactive or has expired.");

        if (await _repository.HasUserUsedCouponAsync(userId, coupon.Id))
            throw new BusinessRuleException("You have already used this coupon.");

        decimal? discountAmount = null;
        decimal? finalTotal = null;

        if (subtotal.HasValue)
        {
            if (subtotal.Value < 0)
                throw new BusinessRuleException("Cart subtotal cannot be negative.");

            if (coupon.MinimumOrderAmount.HasValue && subtotal.Value < coupon.MinimumOrderAmount.Value)
                throw new BusinessRuleException($"Minimum order amount of {coupon.MinimumOrderAmount.Value:C} is required for this coupon.");

            discountAmount = Math.Round(subtotal.Value * (coupon.DiscountPercentage / 100m), 2);
            finalTotal = subtotal.Value - discountAmount;
        }

        return new CouponValidationResponseDto(
            Code: coupon.Code,
            DiscountPercentage: coupon.DiscountPercentage,
            MinimumOrderAmount: coupon.MinimumOrderAmount,
            DiscountAmount: discountAmount,
            FinalTotal: finalTotal,
            ExpiresAt: coupon.ExpiresAt
        );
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
