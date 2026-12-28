namespace DMS.Application.Features.MacroAdmin;

public interface IMacroAdminService
{
    Task<MacroAdminBundleDto> GetBundleAsync(CancellationToken ct = default);
    Task<MacroGroupDto> SaveGroupAsync(MacroGroupDto dto, CancellationToken ct = default);
    Task<bool> DeleteGroupAsync(int id, CancellationToken ct = default);
    Task<MacroGroupValueDto> SaveGroupValueAsync(MacroGroupValueDto dto, CancellationToken ct = default);
    Task<bool> DeleteGroupValueAsync(int id, CancellationToken ct = default);
    Task<MacroMasterDto> SaveMasterAsync(MacroMasterDto dto, CancellationToken ct = default);
    Task<bool> DeleteMasterAsync(int id, CancellationToken ct = default);
    Task<MacroPermissionDto> SavePermissionAsync(MacroPermissionDto dto, CancellationToken ct = default);
    Task<bool> DeletePermissionAsync(int id, CancellationToken ct = default);
    Task<MacroFieldDto> SaveFieldAsync(MacroFieldDto dto, CancellationToken ct = default);
    Task<bool> DeleteFieldAsync(int id, CancellationToken ct = default);
    Task<MacroParameterDto> SaveParameterAsync(MacroParameterDto dto, CancellationToken ct = default);
    Task<bool> DeleteParameterAsync(int id, CancellationToken ct = default);
    Task<MacroFieldGroupDto> SaveFieldGroupAsync(MacroFieldGroupDto dto, CancellationToken ct = default);
    Task<bool> DeleteFieldGroupAsync(int id, CancellationToken ct = default);
    Task<MacroFieldGroupValueDto> SaveFieldGroupValueAsync(MacroFieldGroupValueDto dto, CancellationToken ct = default);
    Task<bool> DeleteFieldGroupValueAsync(int id, CancellationToken ct = default);
    Task<MacroPageDto<MacroGroupDto>> SearchGroupsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<MacroPageDto<MacroFieldDto>> SearchFieldsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<MacroFieldDto?> GetFieldAsync(int id, CancellationToken ct = default);
    Task<MacroPageDto<MacroFieldGroupDto>> SearchFieldGroupsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<MacroFieldGroupDto?> GetFieldGroupAsync(int id, CancellationToken ct = default);
    Task<MacroPageDto<MacroMasterDto>> SearchMastersAsync(string? searchText, int? macroGroupId, int page, int pageSize, CancellationToken ct = default);
    Task<MacroMasterDto?> GetMasterAsync(int id, CancellationToken ct = default);
    Task<MacroPageDto<MacroSpecialDto>> SearchSpecialAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<MacroSpecialDto?> GetSpecialAsync(int id, CancellationToken ct = default);
    Task<MacroSpecialDto> SaveSpecialAsync(MacroSpecialDto dto, CancellationToken ct = default);
    Task<bool> DeleteSpecialAsync(int id, CancellationToken ct = default);
}

public class MacroPageDto<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public List<T> Data { get; set; } = new();
}

public class MacroAdminBundleDto
{
    public List<MacroGroupDto> Groups { get; set; } = new();
    public List<MacroGroupValueDto> GroupValues { get; set; } = new();
    public List<MacroMasterDto> Masters { get; set; } = new();
    public List<MacroPermissionDto> Permissions { get; set; } = new();
    public List<MacroFieldDto> Fields { get; set; } = new();
    public List<MacroParameterDto> Parameters { get; set; } = new();
    public List<MacroFieldGroupDto> FieldGroups { get; set; } = new();
    public List<MacroFieldGroupValueDto> FieldGroupValues { get; set; } = new();
}

public class MacroGroupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public int RecordStatusId { get; set; } = 1;
}

public class MacroGroupValueDto
{
    public int Id { get; set; }
    public int MacroGroupId { get; set; }
    public string GroupValue { get; set; } = string.Empty;
    public string ServiceCode { get; set; } = string.Empty;
    public int Qty { get; set; } = 1;
    public string? GroupName { get; set; }
}

public class MacroMasterDto
{
    public int Id { get; set; }
    public int MacroGroupId { get; set; }
    public string MacroName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public string? GroupName { get; set; }
    public int RecordStatusId { get; set; } = 1;
}

public class MacroPermissionDto
{
    public int Id { get; set; }
    public int MacroMasterId { get; set; }
    public int PermissionType { get; set; }
    public int? TargetId { get; set; }
    public string? BodyPart { get; set; }
    public int? BodyPartId { get; set; }
    public string? MacroName { get; set; }
}

public class MacroFieldDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public int RecordStatusId { get; set; } = 1;
    public List<MacroParameterDto> Parameters { get; set; } = new();
}

public class MacroParameterDto
{
    public int Id { get; set; }
    public int MacroFieldId { get; set; }
    public string Parameter { get; set; } = string.Empty;
    public int Type { get; set; } = 3;
    public string? FieldName { get; set; }
}

public class MacroFieldGroupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public int RecordStatusId { get; set; } = 1;
    public List<MacroFieldGroupValueDto> Values { get; set; } = new();
}

public class MacroSpecialDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Instruction { get; set; } = string.Empty;
    public int RecordStatusId { get; set; } = 1;
}

public class MacroFieldGroupValueDto
{
    public int Id { get; set; }
    public int MacroFieldGroupId { get; set; }
    public string GroupValue { get; set; } = string.Empty;
    public int? ChargeItemId { get; set; }
    public decimal Qty { get; set; } = 1;
    public string? GroupName { get; set; }
}
