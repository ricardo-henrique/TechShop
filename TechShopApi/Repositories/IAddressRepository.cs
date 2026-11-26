using TechShopApi.Entities;

namespace TechShopApi.Repositories;

public interface IAddressRepository
{
    Task<IEnumerable<AddressEntity>> GetByUserIdAsync(Guid userId);
    Task<AddressEntity?> GetByIdAsync(Guid id);
    Task AddAsync(AddressEntity address);
    void Update(AddressEntity address);
    void Delete(AddressEntity address);
    Task<bool> SaveChangesAsync();
}
