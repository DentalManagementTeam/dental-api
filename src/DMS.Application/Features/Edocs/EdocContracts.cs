namespace DMS.Application.Features.Edocs;

public interface IEdocsService
{
    Task<EdocTreeDto> GetTreeAsync(CancellationToken ct = default);
    Task<EdocFolderDto> CreateFolderAsync(string name, int? parentId, CancellationToken ct = default);
    Task DeleteFolderAsync(int id, CancellationToken ct = default);
    Task<EdocUploadResultDto> UploadAsync(int folderId, IReadOnlyList<EdocUploadItem> files, CancellationToken ct = default);
    Task DeleteFileAsync(int id, CancellationToken ct = default);
    Task<EdocFileContent?> OpenAsync(int id, CancellationToken ct = default);
    Task<List<EdocVisitDto>> GetVisitsAsync(string patientId, CancellationToken ct = default);
    Task<EdocIndexDto> IndexAsync(EdocIndexRequest request, string operatorName, string operatorRole, CancellationToken ct = default);
    Task<List<EdocIndexedDto>> GetIndexedAsync(string patientId, CancellationToken ct = default);
    Task<EdocFileContent?> OpenIndexedAsync(int id, CancellationToken ct = default);
    Task UnindexAsync(int id, CancellationToken ct = default);
}

public record EdocUploadItem(string FileName, string ContentType, long Length, Stream Content);

public class EdocTreeDto
{
    public List<EdocFolderDto> Folders { get; set; } = [];
}

public class EdocFolderDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public List<EdocFileDto> Files { get; set; } = [];
}

public class EdocFileDto
{
    public int Id { get; set; }
    public int FolderId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
}

public class EdocUploadResultDto
{
    public List<EdocFileDto> Files { get; set; } = [];
    public List<string> Errors { get; set; } = [];
}

public class EdocFileContent
{
    public required Stream Stream { get; init; }
    public required string ContentType { get; init; }
    public required string Name { get; init; }
}

public class EdocVisitDto
{
    public string Id { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string? CheckInNumber { get; set; }
    public int? IncidentNumber { get; set; }
}

public class EdocIndexRequest
{
    public int FileId { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string AppointmentId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public int DocumentTitleId { get; set; }
    public string DocDate { get; set; } = string.Empty;
    public string? Keywords { get; set; }
}

public class EdocIndexDto
{
    public int Id { get; set; }
    public int FileId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DocumentTitle { get; set; } = string.Empty;
    public string? ClinicalDocumentKey { get; set; }
}

public class EdocIndexedDto
{
    public int Id { get; set; }
    public string? AppointmentId { get; set; }
    public string VisitDate { get; set; } = string.Empty;
    public string VisitType { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int? DocumentTitleId { get; set; }
    public string DocumentTitle { get; set; } = string.Empty;
    public int? TabId { get; set; }
    public string TabName { get; set; } = string.Empty;
    public string? DentistId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}
