using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShopApi.Entities;

[Table("user_coupon_usages")]
public class UserCouponUsageEntity : AuditableEntity
{
    [Required]
    public Guid UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Required]
    public Guid CouponId { get; set; }

    [ForeignKey(nameof(CouponId))]
    public CouponEntity Coupon { get; set; } = null!;

    [Required]
    public Guid OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public OrderEntity Order { get; set; } = null!;
}
