using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<UserEntity>> GetAllAsync();
    Task<UserEntity?> GetByIdAsync(Guid id);
    Task<UserEntity?> GetByEmailAsync(string email);
    Task<bool> ExistsByEmailOrCpfAsync(string email, string cpf);
    Task AddAsync(UserEntity user);
    void Update(UserEntity user);
    void Delete(UserEntity user);
    Task<bool> SaveChangesAsync();
}
