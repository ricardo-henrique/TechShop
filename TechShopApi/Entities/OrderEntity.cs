using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechShopApi.Enums;

namespace TechShopApi.Entities;

[Table("orders")]
public class OrderEntity : AuditableEntity
{
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Required]
    [MaxLength(50)]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [Required]
    public Guid UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public UserEntity User { get; set; } = null!;

    [Required]
    public Guid AddressId { get; set; }

    [ForeignKey(nameof(AddressId))]
    public AddressEntity Address { get; set; } = null!;

    public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    public Guid? CouponId { get; set; }

    [ForeignKey(nameof(CouponId))]
    public CouponEntity? Coupon { get; set; }

}
