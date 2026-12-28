namespace DMS.Domain.Common;

/// <summary>
/// Marker for anything persisted with a surrogate key.
/// </summary>
public interface IEntity
{
    int Id { get; set; }
}

/// <summary>
/// Populated automatically by the persistence layer on save.
/// </summary>
public interface IAuditableEntity
{
    int? CreatedUserId { get; set; }
    DateTime CreatedDateTime { get; set; }
    int? UpdateUserId { get; set; }
    DateTime? UpdateDateTime { get; set; }
}

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}

public interface IHasRecordStatus
{
    int RecordStatusId { get; set; }
}

/// <summary>
/// Common base every persisted aggregate inherits from. Audit columns are written by
/// <c>AuditableEntitySaveChangesInterceptor</c>; deletes are soft by default and filtered
/// out of every query by a global EF query filter.
/// </summary>
public abstract class BaseEntity : IEntity, IAuditableEntity, ISoftDeletable, IHasRecordStatus
{
    public int Id { get; set; }

    public int? CreatedUserId { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public int? UpdateUserId { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public bool IsDeleted { get; set; }

    public int RecordStatusId { get; set; } = (int)RecordStatus.Active;

    /// <summary>
    /// Applied on insert by <c>AuditableEntitySaveChangesInterceptor</c> so Add
    /// handlers do not each set these columns.
    /// </summary>
    public void EnsureCreateDefaults()
    {
        IsDeleted = false;
        if (RecordStatusId == 0)
        {
            RecordStatusId = (int)RecordStatus.Active;
        }
    }
}

/// <summary>
/// Base for tenant/branch scoped aggregates.
/// </summary>
public abstract class BranchScopedEntity : BaseEntity
{
    public int? HospitalId { get; set; }

    public int? BranchId { get; set; }
}
