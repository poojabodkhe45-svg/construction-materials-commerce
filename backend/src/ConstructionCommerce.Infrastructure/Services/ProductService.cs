using ConstructionCommerce.Application.Abstractions;
using ConstructionCommerce.Application.DTOs;
using ConstructionCommerce.Domain.Entities;
using ConstructionCommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace ConstructionCommerce.Infrastructure.Services;
public class ProductService : IProductService
{
    private readonly CommerceDbContext _db;
    public ProductService(CommerceDbContext db) => _db = db;
    public async Task<PagedResult<ProductDto>> SearchAsync(ProductQuery query, CancellationToken ct = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 50);
        var products = _db.Products.Include(x => x.Category).Include(x => x.Inventory).Include(x => x.Images).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search)) products = products.Where(x => x.Name.Contains(query.Search) || x.Description.Contains(query.Search));
        if (query.CategoryId.HasValue) products = products.Where(x => x.CategoryId == query.CategoryId);
        if (query.MinPrice.HasValue) products = products.Where(x => x.Price >= query.MinPrice);
        if (query.MaxPrice.HasValue) products = products.Where(x => x.Price <= query.MaxPrice);
        products = query.Sort?.ToLowerInvariant() switch { "price_desc" => products.OrderByDescending(x => x.Price), "price" => products.OrderBy(x => x.Price), "popularity" => products.OrderByDescending(x => x.IsTopSelling).ThenBy(x => x.Name), _ => products.OrderBy(x => x.Name) };
        var total = await products.CountAsync(ct);
        var items = await products.Skip((page - 1) * pageSize).Take(pageSize).Select(x => ToDto(x)).ToListAsync(ct);
        return new PagedResult<ProductDto>(items, page, pageSize, total);
    }
    public async Task<ProductDto?> GetBySlugAsync(string slug, CancellationToken ct = default)
    {
        var product = await _db.Products.Include(x => x.Category).Include(x => x.Inventory).Include(x => x.Images).SingleOrDefaultAsync(x => x.Slug == slug, ct);
        return product is null ? null : ToDto(product);
    }
    public async Task<ProductDto> CreateAsync(UpsertProductRequest request, CancellationToken ct = default)
    {
        var product = new Product { CategoryId = request.CategoryId, Name = request.Name, Slug = Slug(request.Name), Sku = request.Sku, Description = request.Description, Price = request.Price, GstRate = request.GstRate, Unit = request.Unit, IsFeatured = request.IsFeatured, IsTopSelling = request.IsTopSelling, IsNewArrival = request.IsNewArrival, Inventory = new Inventory { QuantityAvailable = request.Stock, ReorderLevel = 10 } };
        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);
        return (await GetBySlugAsync(product.Slug, ct))!;
    }
    public async Task<ProductDto?> UpdateAsync(Guid id, UpsertProductRequest request, CancellationToken ct = default)
    {
        var product = await _db.Products.Include(x => x.Inventory).SingleOrDefaultAsync(x => x.Id == id, ct);
        if (product is null) return null;
        product.CategoryId = request.CategoryId; product.Name = request.Name; product.Slug = Slug(request.Name); product.Sku = request.Sku; product.Description = request.Description; product.Price = request.Price; product.GstRate = request.GstRate; product.Unit = request.Unit; product.IsFeatured = request.IsFeatured; product.IsTopSelling = request.IsTopSelling; product.IsNewArrival = request.IsNewArrival;
        product.Inventory ??= new Inventory { ProductId = product.Id };
        product.Inventory.QuantityAvailable = request.Stock;
        await _db.SaveChangesAsync(ct);
        return await GetBySlugAsync(product.Slug, ct);
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await _db.Products.FindAsync([id], ct);
        if (product is null) return false;
        _db.Products.Remove(product);
        await _db.SaveChangesAsync(ct);
        return true;
    }
    private static ProductDto ToDto(Product x) => new(x.Id, x.Name, x.Slug, x.Sku, x.Category.Name, x.Price, x.GstRate, x.Unit, x.Inventory?.QuantityAvailable ?? 0, x.IsFeatured, x.IsTopSelling, x.IsNewArrival, x.Images.Select(i => new ProductImageDto(i.Id, i.Url, i.AltText, i.IsPrimary)).ToList());
    private static string Slug(string value) => value.Trim().ToLowerInvariant().Replace(" ", "-");
}
