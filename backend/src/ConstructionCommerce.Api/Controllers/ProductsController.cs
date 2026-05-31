using ConstructionCommerce.Application.Abstractions;
using ConstructionCommerce.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ConstructionCommerce.Api.Controllers;
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;
    public ProductsController(IProductService products) => _products = products;
    [HttpGet] public Task<PagedResult<ProductDto>> Search([FromQuery] ProductQuery query, CancellationToken ct) => _products.SearchAsync(query, ct);
    [HttpGet("{slug}")] public async Task<ActionResult<ProductDto>> Get(string slug, CancellationToken ct) => await _products.GetBySlugAsync(slug, ct) is { } p ? p : NotFound();
    [Authorize(Roles = "Admin")][HttpPost] public Task<ProductDto> Create(UpsertProductRequest request, CancellationToken ct) => _products.CreateAsync(request, ct);
    [Authorize(Roles = "Admin")][HttpPut("{id:guid}")] public async Task<ActionResult<ProductDto>> Update(Guid id, UpsertProductRequest request, CancellationToken ct) => await _products.UpdateAsync(id, request, ct) is { } p ? p : NotFound();
    [Authorize(Roles = "Admin")][HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => await _products.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
