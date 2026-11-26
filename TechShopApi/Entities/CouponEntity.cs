using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShopApi.Entities;

[Table("coupons")]
public class CouponEntity : AuditableEntity
{
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercentage { get; set; } // e.g., 10.00 = 10% off

    [Column(TypeName = "decimal(18,2)")]
    public decimal? MinimumOrderAmount { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<UserCouponUsageEntity> Usages { get; set; } = new List<UserCouponUsageEntity>();
}
