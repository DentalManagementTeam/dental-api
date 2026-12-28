using System.Linq.Expressions;
using DMS.Application.Common.Interfaces;
using DMS.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Persistence.Repositories;

public class EfRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly ApplicationDbContext _context;

    public EfRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private DbSet<TEntity> Entities => _context.Set<TEntity>();

    public IQueryable<TEntity> Query(bool asNoTracking = true, bool includeDeleted = false)
    {
        IQueryable<TEntity> query = Entities;

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        return asNoTracking ? query.AsNoTracking() : query;
    }

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Entities.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        Entities.FirstOrDefaultAsync(predicate, cancellationToken);

    public Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        Entities.AsNoTracking().AnyAsync(predicate, cancellationToken);

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        await Entities.AddAsync(entity, cancellationToken);

    public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default) =>
        await Entities.AddRangeAsync(entities, cancellationToken);

    public void Update(TEntity entity)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
        {
            Entities.Attach(entity);
        }

        _context.Entry(entity).State = EntityState.Modified;
    }

    public void SoftDelete(TEntity entity)
    {
        entity.IsDeleted = true;
        entity.RecordStatusId = (int)RecordStatus.Deleted;
        Update(entity);
    }

    public void HardDelete(TEntity entity)
    {
        Entities.Remove(entity);
    }
}
