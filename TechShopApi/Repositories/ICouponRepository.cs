using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public interface ICouponRepository
{
    Task<IEnumerable<CouponEntity>> GetAllAsync();
    Task<CouponEntity?> GetByIdAsync(Guid id);
    Task<CouponEntity?> GetByCodeAsync(string code);
    Task<bool> ExistsByCodeAsync(string code);
    Task<bool> HasUserUsedCouponAsync(Guid userId, Guid couponId);
    Task<UserCouponUsageEntity?> GetUsageByOrderIdAsync(Guid orderId);
    Task AddAsync(CouponEntity coupon);
    Task AddUsageAsync(UserCouponUsageEntity usage);
    void RemoveUsage(UserCouponUsageEntity usage);
    void Delete(CouponEntity coupon);
    Task<bool> SaveChangesAsync();
}
