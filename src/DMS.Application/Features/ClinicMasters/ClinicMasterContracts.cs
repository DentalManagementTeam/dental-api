namespace DMS.Application.Features.ClinicMasters;

public interface IClinicMasterService
{
    Task<MasterPageDto<DocumentTabDto>> SearchTabsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<DocumentTabDto?> GetTabAsync(int id, CancellationToken ct = default);
    Task<List<DocumentTabDto>> TabLookupAsync(CancellationToken ct = default);
    Task<DocumentTabDto> SaveTabAsync(DocumentTabDto dto, CancellationToken ct = default);

    Task<MasterPageDto<DocumentTitleDto>> SearchTitlesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<DocumentTitleDto?> GetTitleAsync(int id, CancellationToken ct = default);
    Task<DocumentTitleDto> SaveTitleAsync(DocumentTitleDto dto, CancellationToken ct = default);

    Task<MasterPageDto<Icd10ListDto>> SearchIcdAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<Icd10DetailDto?> GetIcdAsync(int id, CancellationToken ct = default);
    Task<Icd10LookupsDto> IcdLookupsAsync(CancellationToken ct = default);
    Task<Icd10DetailDto> SaveIcdAsync(Icd10DetailDto dto, CancellationToken ct = default);
}

public class MasterPageDto<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public List<T> Data { get; set; } = new();
}

public class DocumentTabDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int RecordStatusId { get; set; }
}

public class DocumentTitleDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DocumentTabId { get; set; }
    public string? TabDescription { get; set; }
    public bool AttachToBill { get; set; }
    public bool AttachToReferral { get; set; }
    public bool IndexFromBoard { get; set; }
    public bool PatientPortal { get; set; }
    public bool SensitiveDocument { get; set; }
    public bool ActiveDocument { get; set; }
    public int? YearsToRetain { get; set; }
    public int RecordStatusId { get; set; }
}

public class Icd10ListDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public int RecordStatusId { get; set; }
}

public class NamedIdDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Icd10DetailDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string LongDescription { get; set; } = string.Empty;
    public string? DiagnosisGroupCode { get; set; }
    public bool IsCommonDiagnosis { get; set; }
    public int RecordStatusId { get; set; }
    public List<NamedIdDto> OralSites { get; set; } = new();
    public List<NamedIdDto> Aftercare { get; set; } = new();
}

public class Icd10LookupsDto
{
    public List<NamedIdDto> OralSites { get; set; } = new();
    public List<NamedIdDto> Aftercare { get; set; } = new();
}
