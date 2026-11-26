using Microsoft.EntityFrameworkCore;
using TechShopApi.Database;
using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserEntity>> GetAllAsync() =>
        await _context.Users.AsNoTracking().ToListAsync();

    public async Task<UserEntity?> GetByIdAsync(Guid id) =>
        await _context.Users.FindAsync(id);

    public async Task<UserEntity?> GetByEmailAsync(string email) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<bool> ExistsByEmailOrCpfAsync(string email, string cpf) =>
        await _context.Users.AnyAsync(u => u.Email == email || u.Cpf == cpf);

    public async Task AddAsync(UserEntity user) =>
        await _context.Users.AddAsync(user);

    public void Update(UserEntity user) =>
        _context.Users.Update(user);

    public void Delete(UserEntity user) =>
        _context.Users.Remove(user);

    public async Task<bool> SaveChangesAsync() =>
        await _context.SaveChangesAsync() > 0;
}
