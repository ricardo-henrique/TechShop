using TechShopApi.DTOs;
using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public interface IProductRepository
{
    Task<(IEnumerable<ProductEntity> Items, int TotalCount)> GetPagedAsync(ProductQueryParams query);
    Task<ProductEntity?> GetByIdAsync(Guid id);
    Task<Dictionary<Guid, ProductEntity>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<bool> CategoryExistsAsync(Guid categoryId);
    Task AddAsync(ProductEntity product);
    void Update(ProductEntity product);
    void Delete(ProductEntity product);
    Task<bool> SaveChangesAsync();
}
