using DMS.Application.Common.Models;
using DMS.Domain.Common;
using MediatR;

namespace DMS.Application.Common.Crud;

/// <summary>
/// Lets the validation behaviour reach the DTO wrapped inside a CRUD command.
/// </summary>
public interface IPayloadCommand
{
    object? Payload { get; }
}

/// <summary>
/// Base for every per-entity add command, e.g.
/// <c>public record AddPatientCommand(PatientRequest Data) : AddEntityCommand&lt;Patient, PatientRequest, PatientDto&gt;(Data);</c>
/// </summary>
public abstract record AddEntityCommand<TEntity, TRequest, TDto>(TRequest Data) : IRequest<TDto>, IPayloadCommand
    where TEntity : BaseEntity, new()
    where TRequest : class
    where TDto : class
{
    public object? Payload => Data;
}

public abstract record UpdateEntityCommand<TEntity, TRequest, TDto>(int Id, TRequest Data) : IRequest<TDto>, IPayloadCommand
    where TEntity : BaseEntity
    where TRequest : class
    where TDto : class
{
    public object? Payload => Data;
}

/// <summary>
/// Soft delete by default: flips <c>IsDeleted</c> and sets <c>RecordStatusId</c> to Deleted.
/// <c>HardDelete</c> purges the row and reaches records that are already archived.
/// </summary>
public abstract record DeleteEntityCommand<TEntity>(int Id, bool HardDelete = false) : IRequest<bool>
    where TEntity : BaseEntity;

public abstract record RestoreEntityCommand<TEntity>(int Id) : IRequest<bool>
    where TEntity : BaseEntity;

public abstract record ChangeEntityRecordStatusCommand<TEntity>(int Id, int RecordStatusId) : IRequest<bool>
    where TEntity : BaseEntity;

public abstract record GetEntityByIdQuery<TEntity, TDto>(int Id, bool IncludeDeleted = false) : IRequest<TDto>
    where TEntity : BaseEntity
    where TDto : class;

public abstract record GetEntityListQuery<TEntity, TDto>(EntityQueryParameters Parameters) : IRequest<PagedResult<TDto>>
    where TEntity : BaseEntity
    where TDto : class;

/// <summary>
/// Optional per-entity extension points. Register an implementation to run domain logic
/// (number generation, stock updates, cascade writes) around the shared handlers.
/// </summary>
public interface ICrudHooks<in TEntity> where TEntity : BaseEntity
{
    Task BeforeCreateAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    Task AfterCreateAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    Task BeforeUpdateAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    Task AfterUpdateAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    Task BeforeDeleteAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;
}

/// <summary>
/// Optional per-entity eager-loading applied to single-record reads.
/// </summary>
public interface IEntityIncludes<TEntity> where TEntity : BaseEntity
{
    IQueryable<TEntity> Apply(IQueryable<TEntity> query);
}
