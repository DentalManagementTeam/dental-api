using AutoMapper.QueryableExtensions;
using DMS.Application.Common.Exceptions;
using DMS.Application.Common.Extensions;
using DMS.Application.Common.Models;
using DMS.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Common.Crud;

/// <summary>
/// Shared behaviour for the per-entity handlers. Every operation below is virtual, so an
/// entity can override one step without giving up the rest of the pipeline.
/// </summary>
public abstract class CrudHandlerBase<TEntity> where TEntity : BaseEntity
{
    protected CrudHandlerBase(CrudContext<TEntity> context) => Context = context;

    protected CrudContext<TEntity> Context { get; }

    protected async Task<TEntity> FindAsync(int id, bool includeDeleted, CancellationToken cancellationToken) =>
        await Context.Repository
            .Query(asNoTracking: false, includeDeleted: includeDeleted)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
        ?? throw new NotFoundException(Context.EntityName, id);
}

public abstract class AddEntityCommandHandler<TEntity, TRequest, TDto, TCommand>
    : CrudHandlerBase<TEntity>, IRequestHandler<TCommand, TDto>
    where TEntity : BaseEntity, new()
    where TRequest : class
    where TDto : class
    where TCommand : AddEntityCommand<TEntity, TRequest, TDto>
{
    protected AddEntityCommandHandler(CrudContext<TEntity> context) : base(context)
    {
    }

    public virtual async Task<TDto> Handle(TCommand request, CancellationToken cancellationToken)
    {
        var entity = Context.Mapper.Map<TEntity>(request.Data);

        foreach (var hook in Context.Hooks)
        {
            await hook.BeforeCreateAsync(entity, cancellationToken);
        }

        await Context.Repository.AddAsync(entity, cancellationToken);
        await Context.SaveAsync(cancellationToken);

        foreach (var hook in Context.Hooks)
        {
            await hook.AfterCreateAsync(entity, cancellationToken);
        }

        var dto = Context.Mapper.Map<TDto>(entity);
        await Context.NotifyAsync("created", entity.Id, dto, cancellationToken);

        return dto;
    }
}

public abstract class UpdateEntityCommandHandler<TEntity, TRequest, TDto, TCommand>
    : CrudHandlerBase<TEntity>, IRequestHandler<TCommand, TDto>
    where TEntity : BaseEntity
    where TRequest : class
    where TDto : class
    where TCommand : UpdateEntityCommand<TEntity, TRequest, TDto>
{
    protected UpdateEntityCommandHandler(CrudContext<TEntity> context) : base(context)
    {
    }

    public virtual async Task<TDto> Handle(TCommand request, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(request.Id, includeDeleted: false, cancellationToken);

        Context.Mapper.Map(request.Data, entity);
        entity.Id = request.Id;

        foreach (var hook in Context.Hooks)
        {
            await hook.BeforeUpdateAsync(entity, cancellationToken);
        }

        Context.Repository.Update(entity);
        await Context.SaveAsync(cancellationToken);

        foreach (var hook in Context.Hooks)
        {
            await hook.AfterUpdateAsync(entity, cancellationToken);
        }

        var dto = Context.Mapper.Map<TDto>(entity);
        await Context.NotifyAsync("updated", entity.Id, dto, cancellationToken);

        return dto;
    }
}

public abstract class DeleteEntityCommandHandler<TEntity, TCommand>
    : CrudHandlerBase<TEntity>, IRequestHandler<TCommand, bool>
    where TEntity : BaseEntity
    where TCommand : DeleteEntityCommand<TEntity>
{
    protected DeleteEntityCommandHandler(CrudContext<TEntity> context) : base(context)
    {
    }

    public virtual async Task<bool> Handle(TCommand request, CancellationToken cancellationToken)
    {
        // A purge has to reach rows that were already archived; a soft delete only applies
        // to live ones.
        var entity = await FindAsync(request.Id, includeDeleted: request.HardDelete, cancellationToken);

        foreach (var hook in Context.Hooks)
        {
            await hook.BeforeDeleteAsync(entity, cancellationToken);
        }

        if (request.HardDelete)
        {
            Context.Repository.HardDelete(entity);
        }
        else
        {
            Context.Repository.SoftDelete(entity);
        }

        await Context.SaveAsync(cancellationToken);
        await Context.NotifyAsync("deleted", entity.Id, new { entity.Id }, cancellationToken);

        return true;
    }
}

public abstract class RestoreEntityCommandHandler<TEntity, TCommand>
    : CrudHandlerBase<TEntity>, IRequestHandler<TCommand, bool>
    where TEntity : BaseEntity
    where TCommand : RestoreEntityCommand<TEntity>
{
    protected RestoreEntityCommandHandler(CrudContext<TEntity> context) : base(context)
    {
    }

    public virtual async Task<bool> Handle(TCommand request, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(request.Id, includeDeleted: true, cancellationToken);

        entity.IsDeleted = false;
        entity.RecordStatusId = (int)RecordStatus.Active;

        Context.Repository.Update(entity);
        await Context.SaveAsync(cancellationToken);
        await Context.NotifyAsync("restored", entity.Id, new { entity.Id }, cancellationToken);

        return true;
    }
}

public abstract class ChangeEntityRecordStatusCommandHandler<TEntity, TCommand>
    : CrudHandlerBase<TEntity>, IRequestHandler<TCommand, bool>
    where TEntity : BaseEntity
    where TCommand : ChangeEntityRecordStatusCommand<TEntity>
{
    protected ChangeEntityRecordStatusCommandHandler(CrudContext<TEntity> context) : base(context)
    {
    }

    public virtual async Task<bool> Handle(TCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(RecordStatus), request.RecordStatusId))
        {
            throw new BusinessRuleException($"'{request.RecordStatusId}' is not a valid record status.", "INVALID_RECORD_STATUS");
        }

        var entity = await FindAsync(request.Id, includeDeleted: true, cancellationToken);

        entity.RecordStatusId = request.RecordStatusId;

        Context.Repository.Update(entity);
        await Context.SaveAsync(cancellationToken);
        await Context.NotifyAsync("status-changed", entity.Id, new { entity.Id, entity.RecordStatusId }, cancellationToken);

        return true;
    }
}

public abstract class GetEntityByIdQueryHandler<TEntity, TDto, TQuery>
    : CrudHandlerBase<TEntity>, IRequestHandler<TQuery, TDto>
    where TEntity : BaseEntity
    where TDto : class
    where TQuery : GetEntityByIdQuery<TEntity, TDto>
{
    protected GetEntityByIdQueryHandler(CrudContext<TEntity> context) : base(context)
    {
    }

    public virtual async Task<TDto> Handle(TQuery request, CancellationToken cancellationToken)
    {
        var query = Context.Repository.Query(asNoTracking: true, includeDeleted: request.IncludeDeleted);

        // Projection cannot eager-load, so entities that declare includes are materialised.
        var includeSpec = Context.Includes.FirstOrDefault();
        if (includeSpec is not null)
        {
            var entity = await includeSpec.Apply(query)
                             .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken)
                         ?? throw new NotFoundException(Context.EntityName, request.Id);

            return Context.Mapper.Map<TDto>(entity);
        }

        return await query
                   .Where(e => e.Id == request.Id)
                   .ProjectTo<TDto>(Context.Mapper.ConfigurationProvider)
                   .FirstOrDefaultAsync(cancellationToken)
               ?? throw new NotFoundException(Context.EntityName, request.Id);
    }
}

public abstract class GetEntityListQueryHandler<TEntity, TDto, TQuery>
    : CrudHandlerBase<TEntity>, IRequestHandler<TQuery, PagedResult<TDto>>
    where TEntity : BaseEntity
    where TDto : class
    where TQuery : GetEntityListQuery<TEntity, TDto>
{
    protected GetEntityListQueryHandler(CrudContext<TEntity> context) : base(context)
    {
    }

    public virtual Task<PagedResult<TDto>> Handle(TQuery request, CancellationToken cancellationToken)
    {
        var parameters = request.Parameters;

        var query = Context.Repository.Query(asNoTracking: true, includeDeleted: parameters.IncludeDeleted);

        if (parameters.RecordStatusId.HasValue)
        {
            var status = parameters.RecordStatusId.Value;
            query = query.Where(e => e.RecordStatusId == status);
        }

        query = query
            .ApplyAuditWindow(parameters.CreatedFrom, parameters.CreatedTo)
            .ApplyFilters(parameters.Filters)
            .ApplySearch(parameters.Search)
            .ApplyOrdering(parameters.SortBy, parameters.SortDescending);

        return query.ToPagedResultAsync<TEntity, TDto>(
            Context.Mapper.ConfigurationProvider,
            parameters.Page,
            parameters.PageSize,
            cancellationToken);
    }
}
