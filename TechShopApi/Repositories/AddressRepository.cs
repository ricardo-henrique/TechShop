using Microsoft.EntityFrameworkCore;
using TechShopApi.Database;
using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public class AddressRepository : IAddressRepository
{
    private readonly AppDbContext _context;

    public AddressRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AddressEntity>> GetByUserIdAsync(Guid userId) =>
        await _context.Addresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

    public async Task<AddressEntity?> GetByIdAsync(Guid id) =>
        await _context.Addresses.FindAsync(id);

    public async Task AddAsync(AddressEntity address) =>
        await _context.Addresses.AddAsync(address);

    public void Update(AddressEntity address) =>
        _context.Addresses.Update(address);

    public void Delete(AddressEntity address) =>
        _context.Addresses.Remove(address);

    public async Task<bool> SaveChangesAsync() =>
        await _context.SaveChangesAsync() > 0;
}
