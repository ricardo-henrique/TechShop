using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShopApi.Entities;

[Table("categories")]
public class CategoryEntity : AuditableEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public ICollection<ProductEntity> Products { get; set; } = new List<ProductEntity>();
}
