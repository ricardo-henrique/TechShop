using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public interface ICategoryRepository
{
    Task<IEnumerable<CategoryEntity>> GetAllAsync();
    Task<CategoryEntity?> GetByIdAsync(Guid id);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
    Task AddAsync(CategoryEntity category);
    void Update(CategoryEntity category);
    void Delete(CategoryEntity category);
    Task<bool> SaveChangesAsync();
}
