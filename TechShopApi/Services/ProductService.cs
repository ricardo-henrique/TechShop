using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Exceptions;
using TechShopApi.Repositories;

namespace TechShopApi.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResult<ProductResponseDto>> GetAllProductsAsync(ProductQueryParams query)
    {
        var (items, totalCount) = await _productRepository.GetPagedAsync(query);

        var dtos = items.Select(MapToDto);
        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new PagedResult<ProductResponseDto>(
            Items: dtos,
            TotalCount: totalCount,
            Page: query.Page,
            PageSize: query.PageSize,
            TotalPages: totalPages
        );
    }


    public async Task<ProductResponseDto> GetProductByIdAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(ProductEntity), id);

        return MapToDto(product);
    }

    public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto)
    {
        // 1. Validate that the category exists before saving
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId)
            ?? throw new NotFoundException(nameof(CategoryEntity), dto.CategoryId);

        var product = new ProductEntity
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = category.Id,
            Category = category,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task UpdateProductAsync(Guid id, UpdateProductDto dto)
    {
        var product = await _productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(ProductEntity), id);

        // 2. Validate CategoryId if the category was changed
        if (product.CategoryId != dto.CategoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId)
                ?? throw new NotFoundException(nameof(CategoryEntity), dto.CategoryId);

            product.CategoryId = category.Id;
            product.Category = category;
        }

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.UpdatedAt = DateTime.UtcNow;

        _productRepository.Update(product);
        await _productRepository.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(ProductEntity), id);

        _productRepository.Delete(product);
        await _productRepository.SaveChangesAsync();
    }

    private static ProductResponseDto MapToDto(ProductEntity product) =>
        new(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            Price: product.Price,
            StockQuantity: product.StockQuantity,
            CategoryId: product.CategoryId,
            CategoryName: product.Category?.Name ?? string.Empty,
            CreatedAt: product.CreatedAt
        );
}
