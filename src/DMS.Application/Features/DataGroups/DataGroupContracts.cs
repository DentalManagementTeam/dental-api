namespace DMS.Application.Features.DataGroups;

public interface IDataGroupAdminService
{
    Task<DataGroupPageDto<DataGroupTypeDto>> SearchTypesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<DataGroupTypeDto?> GetTypeAsync(int id, CancellationToken ct = default);
    Task<List<DataGroupTypeDto>> TypeLookupAsync(CancellationToken ct = default);
    Task<DataGroupTypeDto> SaveTypeAsync(DataGroupTypeDto dto, CancellationToken ct = default);
    Task<DataGroupPageDto<DataGroupRowDto>> SearchDataAsync(string? searchText, int? groupTypeId, int page, int pageSize, CancellationToken ct = default);
    Task<DataGroupRowDto?> GetDataAsync(int id, CancellationToken ct = default);
    Task<DataGroupRowDto> SaveDataAsync(DataGroupRowDto dto, CancellationToken ct = default);
}

public class DataGroupPageDto<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public List<T> Data { get; set; } = new();
}

public class DataGroupTypeDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsAllowDelete { get; set; }
    public int RecordStatusId { get; set; } = 1;
}

public class DataGroupRowDto
{
    public int Id { get; set; }
    public int DataGroupTypeId { get; set; }
    public string? GroupTypeDescription { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? SequenceNumber { get; set; }
    public int RecordStatusId { get; set; } = 1;
}
