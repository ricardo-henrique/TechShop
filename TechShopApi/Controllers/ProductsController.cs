using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechShopApi.DTOs;
using TechShopApi.Services;

namespace TechShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // Public: Browse products with search, category/price filters, sorting, and pagination
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<ProductResponseDto>>> GetAll([FromQuery] ProductQueryParams query)
    {
        return Ok(await _service.GetAllProductsAsync(query));
    }

    // Public: View single product details
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductResponseDto>> GetById(Guid id)
    {
        return Ok(await _service.GetProductByIdAsync(id));
    }

    // Seller & Admin: Create a new product
    [HttpPost]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<ActionResult<ProductResponseDto>> Create(CreateProductDto dto)
    {
        var created = await _service.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // Seller & Admin: Update an existing product
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateProductDto dto)
    {
        await _service.UpdateProductAsync(id, dto);
        return NoContent();
    }

    // Seller & Admin: Delete a product
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteProductAsync(id);
        return NoContent();
    }
}
