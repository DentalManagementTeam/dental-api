namespace DMS.Application.Features.ChartAdmin;

public interface IChartAdminService
{
    Task<ChartAdminBundleDto> GetBundleAsync(CancellationToken ct = default);
    Task<ChartScreenDto> SaveScreenAsync(ChartScreenDto dto, CancellationToken ct = default);
    Task<bool> DeleteScreenAsync(int id, CancellationToken ct = default);
    Task<ChartGroupDto> SaveGroupAsync(ChartGroupDto dto, CancellationToken ct = default);
    Task<bool> DeleteGroupAsync(int id, CancellationToken ct = default);
    Task<ChartPlacementDto> SavePlacementAsync(ChartPlacementDto dto, CancellationToken ct = default);
    Task<bool> DeletePlacementAsync(int id, CancellationToken ct = default);
    Task<ChartMenuItemDto> SaveMenuItemAsync(ChartMenuItemDto dto, CancellationToken ct = default);
    Task<bool> DeleteMenuItemAsync(int id, CancellationToken ct = default);
    Task<ChartVisitDto> SaveVisitAsync(ChartVisitDto dto, CancellationToken ct = default);
    Task<EhrOpenDto> OpenAsync(string checkInKey, CancellationToken ct = default);
    Task<ChartVisitDto?> MarkScreenAsync(int visitId, int screenId, bool done, CancellationToken ct = default);
    Task<InstructionCatalogDto> SaveAftercareCatalogAsync(InstructionCatalogDto dto, CancellationToken ct = default);
    Task<VisitInstructionDto> SaveAftercareAsync(VisitInstructionDto dto, CancellationToken ct = default);
    Task<InstructionCatalogDto> SaveSpecialCatalogAsync(InstructionCatalogDto dto, CancellationToken ct = default);
    Task<VisitInstructionDto> SaveSpecialAsync(VisitInstructionDto dto, CancellationToken ct = default);
}

public class ChartAdminBundleDto
{
    public List<ChartScreenDto> Screens { get; set; } = new();
    public List<ChartGroupDto> Groups { get; set; } = new();
    public List<ChartPlacementDto> Placements { get; set; } = new();
    public List<ChartMenuItemDto> MenuItems { get; set; } = new();
    public List<ChartVisitDto> Visits { get; set; } = new();
    public List<InstructionCatalogDto> AftercareCatalog { get; set; } = new();
    public List<VisitInstructionDto> Aftercare { get; set; } = new();
    public List<InstructionCatalogDto> SpecialCatalog { get; set; } = new();
    public List<VisitInstructionDto> Special { get; set; } = new();
}

public class ChartScreenDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ObjectType { get; set; } = 1;
    public int SortOrder { get; set; }
    public string? Url { get; set; }
}

public class ChartGroupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MenuSideId { get; set; } = 1;
    public int? ParentId { get; set; }
}

public class ChartPlacementDto
{
    public int Id { get; set; }
    public int TemplateCategoryId { get; set; } = 1;
    public int EhrScreenId { get; set; }
    public int EhrObjectGroupId { get; set; }
    public string? ScreenName { get; set; }
    public string? GroupName { get; set; }
}

public class ChartMenuItemDto
{
    public int Id { get; set; }
    public int TemplateId { get; set; } = 1;
    public int EhrTemplateCategoryScreenId { get; set; }
    public string? Label { get; set; }
}

public class ChartVisitDto
{
    public int Id { get; set; }
    public string CheckInKey { get; set; } = string.Empty;
    public string? DentistId { get; set; }
    public string? ProviderSeenAt { get; set; }
    public string? NurseName { get; set; }
    public string? NurseSeenAt { get; set; }
    public string? Room { get; set; }
    public bool IsFirstAid { get; set; }
    public bool IsPublish { get; set; }
    public bool IsReadyToCheckout { get; set; }
    public bool IsMedication { get; set; }
    public string? BranchId { get; set; }
    public List<int> DoneScreenIds { get; set; } = new();
}

public class EhrOpenDto
{
    public string CheckInKey { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string VisitType { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string? CheckInNumber { get; set; }
    public int? IncidentNumber { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string? Room { get; set; }
    public string Status { get; set; } = string.Empty;
    public int TemplateId { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public string? Message { get; set; }
    public ChartVisitDto? Visit { get; set; }
    public List<EhrGroupLayoutDto> Groups { get; set; } = new();
}

public class EhrGroupLayoutDto
{
    public int GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public List<EhrScreenLayoutDto> Screens { get; set; } = new();
}

public class EhrScreenLayoutDto
{
    public int ScreenId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Url { get; set; }
    public bool Mandatory { get; set; }
    public bool CopyFromPrevious { get; set; }
    public int? CcValue { get; set; }
    public int SortOrder { get; set; }
    public bool Done { get; set; }
}

public class InstructionCatalogDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Text { get; set; }
}

public class VisitInstructionDto
{
    public int Id { get; set; }
    public string CheckInKey { get; set; } = string.Empty;
    public List<int> CatalogIds { get; set; } = new();
    public List<string> Names { get; set; } = new();
}
