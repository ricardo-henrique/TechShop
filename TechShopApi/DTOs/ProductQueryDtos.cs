using System.ComponentModel.DataAnnotations;
using TechShopApi.Enums;

namespace TechShopApi.DTOs;

public record ProductQueryParams(
    string? Search = null,
    Guid? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool InStockOnly = false,
    ProductSortBy SortBy = ProductSortBy.ReleaseDate,
    [Range(1, int.MaxValue)] int Page = 1,
    [Range(1, 100)] int PageSize = 10
);

public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
