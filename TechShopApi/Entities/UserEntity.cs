using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TechShopApi.Enums;

namespace TechShopApi.Entities;

[Table("Users")]
public class UserEntity : AuditableEntity
{
    
    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Range(1, 120)]
    public int Age { get; set; }

    [Required]
    [MaxLength(11)]
    public string Cpf { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public UserRole Role { get; set; } = UserRole.Customer;

    [MaxLength(500)]
    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiryTime { get; set; }

    public ICollection<AddressEntity> Addresses { get; set; } = new List<AddressEntity>();

    public ICollection<OrderEntity> Orders { get; set; } = new List<OrderEntity>();
}
