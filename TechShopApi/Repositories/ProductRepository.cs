using Microsoft.EntityFrameworkCore;
using TechShopApi.Database;
using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Enums;

namespace TechShopApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<ProductEntity> Items, int TotalCount)> GetPagedAsync(ProductQueryParams query)
    {
        IQueryable<ProductEntity> productsQuery = _context.Products
            .Include(p => p.Category)
            .AsNoTracking();

        // 1. Search filter (Name or Description)
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var searchTerm = query.Search.Trim().ToLower();
            productsQuery = productsQuery.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                (p.Description != null && p.Description.ToLower().Contains(searchTerm)));
        }

        // 2. Category filter
        if (query.CategoryId.HasValue)
            productsQuery = productsQuery.Where(p => p.CategoryId == query.CategoryId.Value);

        // 3. Price range filters
        if (query.MinPrice.HasValue)
            productsQuery = productsQuery.Where(p => p.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            productsQuery = productsQuery.Where(p => p.Price <= query.MaxPrice.Value);

        // 4. Stock availability filter
        if (query.InStockOnly)
            productsQuery = productsQuery.Where(p => p.StockQuantity > 0);

        // 5. Total count before pagination
        var totalCount = await productsQuery.CountAsync();

        // 6. Sorting
        productsQuery = query.SortBy switch
        {
            ProductSortBy.HighPrice => productsQuery.OrderByDescending(p => p.Price),
            ProductSortBy.LowPrice => productsQuery.OrderBy(p => p.Price),
            ProductSortBy.ReleaseDate or _ => productsQuery.OrderByDescending(p => p.CreatedAt)
        };


        // 7. Pagination (LIMIT / OFFSET)
        var items = await productsQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }


    public async Task<ProductEntity?> GetByIdAsync(Guid id) =>
        await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Dictionary<Guid, ProductEntity>> GetByIdsAsync(IEnumerable<Guid> ids) =>
        await _context.Products
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

    public async Task<bool> CategoryExistsAsync(Guid categoryId) =>
        await _context.Categories.AnyAsync(c => c.Id == categoryId);

    public async Task AddAsync(ProductEntity product) =>
        await _context.Products.AddAsync(product);

    public void Update(ProductEntity product) =>
        _context.Products.Update(product);

    public void Delete(ProductEntity product) =>
        _context.Products.Remove(product);

    public async Task<bool> SaveChangesAsync() =>
        await _context.SaveChangesAsync() > 0;
}
