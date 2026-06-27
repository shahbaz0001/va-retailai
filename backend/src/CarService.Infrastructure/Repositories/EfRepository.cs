using CarService.Application.Abstractions.Repositories;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarService.Infrastructure.Repositories;

public class EfRepository<TEntity> : IRepository<TEntity> where TEntity : class
{
    private readonly AppDbContext _db;

    public EfRepository(AppDbContext db)
    {
        _db = db;
    }

    public IQueryable<TEntity> Query() => _db.Set<TEntity>().AsQueryable();

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct)
        => _db.Set<TEntity>().FindAsync([id], ct).AsTask();

    public Task AddAsync(TEntity entity, CancellationToken ct)
        => _db.Set<TEntity>().AddAsync(entity, ct).AsTask();

    public void Update(TEntity entity) => _db.Set<TEntity>().Update(entity);

    public void Remove(TEntity entity) => _db.Set<TEntity>().Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}

