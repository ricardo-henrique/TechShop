using TechShopApi.DTOs;

namespace TechShopApi.Services;

public interface IProductService
{
    Task<PagedResult<ProductResponseDto>> GetAllProductsAsync(ProductQueryParams query);
    Task<ProductResponseDto> GetProductByIdAsync(Guid id);
    Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto);
    Task UpdateProductAsync(Guid id, UpdateProductDto dto);
    Task DeleteProductAsync(Guid id);
}
