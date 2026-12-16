namespace DMS.Domain.Common;

/// <summary>
/// Values stored in <see cref="BaseEntity.RecordStatusId"/>.
/// </summary>
public enum RecordStatus
{
    Active = 1,
    Inactive = 2,
    Draft = 3,
    Pending = 4,
    Approved = 5,
    Rejected = 6,
    Archived = 7,
    Locked = 8,
    Deleted = 9
}

/// <summary>
/// Lookup table so reports can join on a readable status name.
/// </summary>
public class RecordStatusLookup
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
