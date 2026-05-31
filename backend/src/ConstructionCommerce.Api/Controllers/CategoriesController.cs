using ConstructionCommerce.Application.DTOs;
using ConstructionCommerce.Domain.Entities;
using ConstructionCommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace ConstructionCommerce.Api.Controllers;
[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly CommerceDbContext _db;
    public CategoriesController(CommerceDbContext db) => _db = db;
    [HttpGet] public async Task<IReadOnlyList<CategoryDto>> Get(CancellationToken ct) => await _db.Categories.OrderBy(x => x.Name).Select(x => new CategoryDto(x.Id, x.Name, x.Slug, x.Description, x.ImageUrl)).ToListAsync(ct);
    [Authorize(Roles = "Admin")][HttpPost] public async Task<CategoryDto> Create(UpsertCategoryRequest r, CancellationToken ct) { var c = new Category { Name = r.Name, Slug = Slug(r.Name), Description = r.Description, ImageUrl = r.ImageUrl }; _db.Categories.Add(c); await _db.SaveChangesAsync(ct); return new(c.Id, c.Name, c.Slug, c.Description, c.ImageUrl); }
    [Authorize(Roles = "Admin")][HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, UpsertCategoryRequest r, CancellationToken ct) { var c = await _db.Categories.FindAsync([id], ct); if (c is null) return NotFound(); c.Name = r.Name; c.Slug = Slug(r.Name); c.Description = r.Description; c.ImageUrl = r.ImageUrl; await _db.SaveChangesAsync(ct); return NoContent(); }
    [Authorize(Roles = "Admin")][HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id, CancellationToken ct) { var c = await _db.Categories.FindAsync([id], ct); if (c is null) return NotFound(); _db.Remove(c); await _db.SaveChangesAsync(ct); return NoContent(); }
    private static string Slug(string v) => v.Trim().ToLowerInvariant().Replace(" ", "-");
}
