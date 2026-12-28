namespace DMS.Application.Common.Models;

/// <summary>
/// Read-model counterpart of <c>BaseEntity</c>. Every entity DTO derives from this so the
/// client always receives the same audit envelope.
/// </summary>
public abstract class AuditableDto
{
    public int Id { get; set; }

    public int? CreatedUserId { get; set; }

    public DateTime CreatedDateTime { get; set; }

    public int? UpdateUserId { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public bool IsDeleted { get; set; }

    public int RecordStatusId { get; set; }
}

/// <summary>
/// Adds the hospital/branch scope carried by <c>BranchScopedEntity</c>.
/// </summary>
public abstract class BranchScopedDto : AuditableDto
{
    public int? HospitalId { get; set; }

    public int? BranchId { get; set; }
}
