using Microsoft.EntityFrameworkCore.Storage;
using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public interface IOrderRepository
{
    Task<IEnumerable<OrderEntity>> GetAllAsync();
    Task<IEnumerable<OrderEntity>> GetByUserIdAsync(Guid userId);
    Task<OrderEntity?> GetByIdWithItemsAsync(Guid id);
    Task AddAsync(OrderEntity order);
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task<bool> SaveChangesAsync();
}
