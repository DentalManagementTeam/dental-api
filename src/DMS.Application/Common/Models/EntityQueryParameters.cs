namespace DMS.Application.Common.Models;

/// <summary>
/// Query-string contract shared by every list endpoint.
/// Example: <c>?page=2&amp;pageSize=50&amp;search=raj&amp;sortBy=CreatedDateTime&amp;sortDescending=true&amp;filters[PatientId]=...</c>
/// </summary>
public class EntityQueryParameters
{
    private const int MaxPageSize = 200;

    private int _pageSize = 25;

    private int _page = 1;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value switch
        {
            < 1 => 25,
            > MaxPageSize => MaxPageSize,
            _ => value
        };
    }

    /// <summary>Free-text term matched against every string column of the entity.</summary>
    public string? Search { get; set; }

    public string? SortBy { get; set; }

    public bool SortDescending { get; set; } = true;

    public int? RecordStatusId { get; set; }

    public bool IncludeDeleted { get; set; }

    public DateTime? CreatedFrom { get; set; }

    public DateTime? CreatedTo { get; set; }

    /// <summary>Exact-match filters keyed by entity property name.</summary>
    public Dictionary<string, string?> Filters { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public int Skip => (Page - 1) * PageSize;
}
