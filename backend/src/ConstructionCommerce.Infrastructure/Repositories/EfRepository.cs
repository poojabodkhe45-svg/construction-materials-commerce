using ConstructionCommerce.Application.Abstractions;
using ConstructionCommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace ConstructionCommerce.Infrastructure.Repositories;
public class EfRepository<T> : IRepository<T> where T : class
{
    private readonly CommerceDbContext _db;
    public EfRepository(CommerceDbContext db) => _db = db;
    public IQueryable<T> Query() => _db.Set<T>().AsQueryable();
    public Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) => _db.Set<T>().FindAsync([id], ct).AsTask();
    public Task AddAsync(T entity, CancellationToken ct = default) => _db.Set<T>().AddAsync(entity, ct).AsTask();
    public void Update(T entity) => _db.Set<T>().Update(entity);
    public void Remove(T entity) => _db.Set<T>().Remove(entity);
}
public class UnitOfWork : IUnitOfWork
{
    private readonly CommerceDbContext _db;
    private readonly Dictionary<Type, object> _repositories = new();
    public UnitOfWork(CommerceDbContext db) => _db = db;
    public IRepository<T> Repository<T>() where T : class
    {
        if (!_repositories.TryGetValue(typeof(T), out var repo))
        {
            repo = new EfRepository<T>(_db);
            _repositories[typeof(T)] = repo;
        }
        return (IRepository<T>)repo;
    }
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
