using AutoMapper;
using DMS.Application.Common.Interfaces;
using DMS.Domain.Common;

namespace DMS.Application.Common.Crud;

/// <summary>
/// Everything the shared CRUD handlers need for one entity, bundled so that a per-entity
/// handler is a single line instead of a five-argument constructor. Registered once as
/// an open generic (<c>services.AddScoped(typeof(CrudContext&lt;&gt;))</c>).
/// </summary>
public class CrudContext<TEntity> where TEntity : BaseEntity
{
    public CrudContext(
        IRepository<TEntity> repository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IRealtimeNotifier notifier,
        IEnumerable<ICrudHooks<TEntity>> hooks,
        IEnumerable<IEntityIncludes<TEntity>> includes)
    {
        Repository = repository;
        UnitOfWork = unitOfWork;
        Mapper = mapper;
        Notifier = notifier;
        Hooks = hooks;
        Includes = includes;
    }

    public IRepository<TEntity> Repository { get; }

    public IUnitOfWork UnitOfWork { get; }

    public IMapper Mapper { get; }

    public IRealtimeNotifier Notifier { get; }

    public IEnumerable<ICrudHooks<TEntity>> Hooks { get; }

    public IEnumerable<IEntityIncludes<TEntity>> Includes { get; }

    public string EntityName => typeof(TEntity).Name;

    public Task SaveAsync(CancellationToken cancellationToken) =>
        UnitOfWork.SaveChangesAsync(cancellationToken);

    public Task NotifyAsync(string action, int entityId, object? payload, CancellationToken cancellationToken) =>
        Notifier.EntityChangedAsync(EntityName, action, entityId, payload, cancellationToken);
}
