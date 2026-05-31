using ConstructionCommerce.Application.Abstractions;
namespace ConstructionCommerce.Infrastructure.Services;
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _root = Path.Combine(AppContext.BaseDirectory, "wwwroot", "uploads");
    public async Task<string> SaveAsync(Stream stream, string fileName, CancellationToken ct = default)
    {
        Directory.CreateDirectory(_root);
        var safe = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var path = Path.Combine(_root, safe);
        await using var file = File.Create(path);
        await stream.CopyToAsync(file, ct);
        return $"/uploads/{safe}";
    }
}
