namespace DMS.Application.Features.ScreenAdmin;

public interface IScreenAdminService
{
    Task<ScreenAdminBundleDto> GetBundleAsync(CancellationToken ct = default);
    Task<SubMenuDto> SaveMenuAsync(SubMenuDto dto, CancellationToken ct = default);
    Task<bool> DeleteMenuAsync(int id, CancellationToken ct = default);
    Task<SubMenuItemDto> SaveMenuItemAsync(SubMenuItemDto dto, CancellationToken ct = default);
    Task<bool> DeleteMenuItemAsync(int id, CancellationToken ct = default);
    Task<ChartTemplateDto> SaveTemplateAsync(ChartTemplateDto dto, CancellationToken ct = default);
    Task<ChartTemplateDto> SaveTemplateGraphAsync(TemplateGraphRequest request, CancellationToken ct = default);
    Task<bool> DeleteTemplateAsync(int id, CancellationToken ct = default);
    Task<TemplateMenuDto> SaveTemplateMenuAsync(TemplateMenuDto dto, CancellationToken ct = default);
    Task<bool> DeleteTemplateMenuAsync(int id, CancellationToken ct = default);
    Task<TemplateVisitTypeDto> SaveVisitTypeAsync(TemplateVisitTypeDto dto, CancellationToken ct = default);
    Task<bool> DeleteVisitTypeAsync(int id, CancellationToken ct = default);
    Task<SpecialInstructionDto> SaveSpecialAsync(SpecialInstructionDto dto, CancellationToken ct = default);
    Task<bool> DeleteSpecialAsync(int id, CancellationToken ct = default);
    Task<List<PracticeMenuColumnDto>> GetPracticeMenuAsync(bool patientActive, bool checkInActive, string? appointmentKey, CancellationToken ct = default);
}

public class ScreenAdminBundleDto
{
    public List<SubMenuDto> Menus { get; set; } = new();
    public List<SubMenuItemDto> MenuItems { get; set; } = new();
    public List<ChartTemplateDto> Templates { get; set; } = new();
    public List<TemplateMenuDto> TemplateMenus { get; set; } = new();
    public List<TemplateVisitTypeDto> VisitTypes { get; set; } = new();
    public List<PlacementOptionDto> Placements { get; set; } = new();
    public List<TemplatePlacementDto> PlacementDetails { get; set; } = new();
    public List<PracticeLinkDto> PracticeLinks { get; set; } = new();
    public List<SpecialInstructionDto> SpecialInstructions { get; set; } = new();
}

public class SubMenuDto
{
    public int Id { get; set; }
    public int? Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int? SortOrder { get; set; }
    public string? Url { get; set; }
    public int? ModuleId { get; set; }
}

public class PracticeMenuColumnDto
{
    public string Label { get; set; } = string.Empty;
    public List<PracticeMenuLeafDto> Items { get; set; } = new();
}

public class PracticeMenuLeafDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Url { get; set; }
    public bool Disabled { get; set; }
}

public class SubMenuItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int? SortOrder { get; set; }
    public int? SubMenuId { get; set; }
    public int? ParentId { get; set; }
    public int ScreenLevel { get; set; }
    public bool IsActiveInPatient { get; set; }
    public bool IsActiveInCheckin { get; set; }
    public bool IsDefault { get; set; }
    public string? MenuName { get; set; }
}

public class ChartTemplateDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int TemplateTypeId { get; set; } = 1;
    public bool IsDefaultTemplate { get; set; }
    public int TemplateCategoryId { get; set; } = 1;
    public int RecordStatusId { get; set; } = 1;
    public int? MasterTemplateId { get; set; }
}

public class TemplateMenuDto
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public int EhrTemplateCategoryScreenId { get; set; }
    public bool IsMandatory { get; set; }
    public bool CopyFromPrevious { get; set; }
    public int? CcValue { get; set; }
    public int? SortOrder { get; set; }
    public int? GroupSortOrder { get; set; }
    public int MenuSideId { get; set; } = 1;
    public int GroupId { get; set; }
    public int ScreenId { get; set; }
    public string? TemplateName { get; set; }
    public string? PlacementName { get; set; }
    public string? GroupName { get; set; }
    public string? ScreenName { get; set; }
    public string? ScreenUrl { get; set; }
}

public class TemplateVisitTypeDto
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public int VisitTypeId { get; set; }
    public string? VisitTypeCode { get; set; }
    public string? VisitTypeName { get; set; }
    public string? TemplateName { get; set; }
}

public class TemplatePlacementDto
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int MenuSideId { get; set; } = 1;
    public int ScreenId { get; set; }
    public string ScreenName { get; set; } = string.Empty;
    public string? Url { get; set; }
    public int SortOrder { get; set; }
}

public class PracticeLinkDto
{
    public int TemplateId { get; set; }
    public int SubMenuItemId { get; set; }
}

public class TemplateGraphRequest
{
    public ChartTemplateDto Template { get; set; } = new();
    public List<TemplateVisitTypeDto> VisitTypes { get; set; } = new();
    public List<TemplateMenuWriteDto> Menus { get; set; } = new();
    public List<int> PracticeItemIds { get; set; } = new();
}

public class TemplateMenuWriteDto
{
    public int PlacementId { get; set; }
    public int MenuSideId { get; set; } = 1;
    public int SortOrder { get; set; }
    public int GroupSortOrder { get; set; }
    public bool Mandatory { get; set; }
    public bool CopyFromPrevious { get; set; }
    public int? CcValue { get; set; }
}

public class PlacementOptionDto
{
    public int Id { get; set; }
    public string Label { get; set; } = string.Empty;
}

public class SpecialInstructionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Instruction { get; set; }
}
