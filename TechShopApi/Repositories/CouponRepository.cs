using Microsoft.EntityFrameworkCore;
using TechShopApi.Database;
using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public class CouponRepository : ICouponRepository
{
    private readonly AppDbContext _context;

    public CouponRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CouponEntity>> GetAllAsync() =>
        await _context.Coupons
            .OrderByDescending(c => c.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

    public async Task<CouponEntity?> GetByIdAsync(Guid id) =>
        await _context.Coupons.FindAsync(id);

    public async Task<CouponEntity?> GetByCodeAsync(string code) =>
        await _context.Coupons.FirstOrDefaultAsync(c => c.Code == code.ToUpperInvariant());

    public async Task<bool> ExistsByCodeAsync(string code) =>
        await _context.Coupons.AnyAsync(c => c.Code == code.ToUpperInvariant());

    public async Task<bool> HasUserUsedCouponAsync(Guid userId, Guid couponId) =>
        await _context.UserCouponUsages.AnyAsync(u => u.UserId == userId && u.CouponId == couponId);

    public async Task<UserCouponUsageEntity?> GetUsageByOrderIdAsync(Guid orderId) =>
        await _context.UserCouponUsages.FirstOrDefaultAsync(u => u.OrderId == orderId);

    public async Task AddAsync(CouponEntity coupon) =>
        await _context.Coupons.AddAsync(coupon);

    public async Task AddUsageAsync(UserCouponUsageEntity usage) =>
        await _context.UserCouponUsages.AddAsync(usage);

    public void RemoveUsage(UserCouponUsageEntity usage) =>
        _context.UserCouponUsages.Remove(usage);

    public void Delete(CouponEntity coupon) =>
        _context.Coupons.Remove(coupon);

    public async Task<bool> SaveChangesAsync() =>
        await _context.SaveChangesAsync() > 0;
}
