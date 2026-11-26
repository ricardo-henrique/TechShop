using TechShopApi.DTOs;
using TechShopApi.Entities;
using TechShopApi.Exceptions;
using TechShopApi.Repositories;

namespace TechShopApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync()
    {
        var categories = await _repository.GetAllAsync();
        return categories.Select(MapToDto);
    }

    public async Task<CategoryResponseDto> GetCategoryByIdAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(CategoryEntity), id);

        return MapToDto(category);
    }

    public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto)
    {
        if (await _repository.ExistsByNameAsync(dto.Name))
            throw new ConflictException($"Category '{dto.Name}' already exists.");

        var category = new CategoryEntity
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(category);
        await _repository.SaveChangesAsync();

        return MapToDto(category);
    }

    public async Task UpdateCategoryAsync(Guid id, UpdateCategoryDto dto)
    {
        var category = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(CategoryEntity), id);

        if (await _repository.ExistsByNameAsync(dto.Name, excludeId: id))
            throw new ConflictException($"Category '{dto.Name}' already exists.");

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.UpdatedAt = DateTime.UtcNow;

        _repository.Update(category);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(CategoryEntity), id);

        _repository.Delete(category);
        await _repository.SaveChangesAsync();
    }

    private static CategoryResponseDto MapToDto(CategoryEntity category) =>
        new(category.Id, category.Name, category.Description, category.CreatedAt);
}
