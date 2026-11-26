using Microsoft.EntityFrameworkCore;
using TechShopApi.Database;
using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryEntity>> GetAllAsync() =>
        await _context.Categories
            .OrderBy(c => c.Name)
            .AsNoTracking()
            .ToListAsync();

    public async Task<CategoryEntity?> GetByIdAsync(Guid id) =>
        await _context.Categories.FindAsync(id);

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null) =>
        await _context.Categories.AnyAsync(c =>
            c.Name.ToLower() == name.ToLower() && (!excludeId.HasValue || c.Id != excludeId.Value));

    public async Task AddAsync(CategoryEntity category) =>
        await _context.Categories.AddAsync(category);

    public void Update(CategoryEntity category) =>
        _context.Categories.Update(category);

    public void Delete(CategoryEntity category) =>
        _context.Categories.Remove(category);

    public async Task<bool> SaveChangesAsync() =>
        await _context.SaveChangesAsync() > 0;
}
