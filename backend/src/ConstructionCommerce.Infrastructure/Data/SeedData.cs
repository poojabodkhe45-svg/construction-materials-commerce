using ConstructionCommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace ConstructionCommerce.Infrastructure.Data;
public static class SeedData
{
    public static async Task InitializeAsync(CommerceDbContext db, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);
        if (!await db.Roles.AnyAsync(ct))
        {
            db.Roles.AddRange(new Role { Name = "Admin" }, new Role { Name = "Customer" });
            await db.SaveChangesAsync(ct);
        }
        if (!await db.Users.AnyAsync(x => x.Email == "admin@buildmart.local", ct))
        {
            var admin = new ApplicationUser { FullName = "System Admin", Email = "admin@buildmart.local", PhoneNumber = "9999999999" };
            admin.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(admin, "Admin@12345");
            var adminRole = await db.Roles.SingleAsync(x => x.Name == "Admin", ct);
            admin.Roles.Add(new UserRoleMap { User = admin, Role = adminRole });
            db.Users.Add(admin);
        }
        if (!await db.Categories.AnyAsync(ct))
        {
            var categories = new[] { "Cement", "Bricks", "Sand", "Steel", "Tiles", "Aggregate", "Construction Chemicals" }
                .Select(n => new Category { Name = n, Slug = Slug(n), Description = $"Premium {n.ToLowerInvariant()} for residential and commercial construction.", ImageUrl = $"/assets/categories/{Slug(n)}.jpg" })
                .ToList();
            db.Categories.AddRange(categories);
            await db.SaveChangesAsync(ct);
            var products = new List<Product>();
            foreach (var c in categories)
            {
                for (var i = 1; i <= 2; i++)
                {
                    var p = new Product
                    {
                        CategoryId = c.Id,
                        Name = $"{c.Name} Grade {i}",
                        Slug = Slug($"{c.Name} Grade {i}"),
                        Sku = $"{c.Name[..Math.Min(3, c.Name.Length)].ToUpperInvariant()}-{i:000}",
                        Description = $"Reliable {c.Name.ToLowerInvariant()} material with supplier-grade quality checks.",
                        Price = 250 + (i * 175),
                        Unit = c.Name is "Steel" ? "kg" : c.Name is "Sand" or "Aggregate" ? "ton" : "bag",
                        IsFeatured = i == 1,
                        IsTopSelling = c.Name is "Cement" or "Steel",
                        IsNewArrival = i == 2,
                        SpecificationsJson = "{\"grade\":\"standard\",\"usage\":\"construction\"}"
                    };
                    p.Inventory = new Inventory { Product = p, QuantityAvailable = 100 + i * 25, ReorderLevel = 20 };
                    p.Images.Add(new ProductImage { Product = p, Url = $"/assets/products/{p.Slug}.jpg", AltText = p.Name, IsPrimary = true });
                    products.Add(p);
                }
            }
            db.Products.AddRange(products);
        }
        await db.SaveChangesAsync(ct);
    }
    private static string Slug(string value) => value.Trim().ToLowerInvariant().Replace(" ", "-");
}
