namespace DMS.Application.Features.UserAccess;

public interface IUserAccessAdminService
{
    Task<AccessPageDto<PolicyListDto>> SearchPoliciesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<PolicyDetailDto?> GetPolicyAsync(int id, CancellationToken ct = default);
    Task<List<PolicyListDto>> PolicyLookupAsync(CancellationToken ct = default);
    Task<PolicyDetailDto> SavePolicyAsync(PolicyDetailDto dto, CancellationToken ct = default);
    Task EnsureCatalogAsync(CancellationToken ct = default);
    Task<List<AccessTreeNodeDto>> GetPermissionTreeAsync(CancellationToken ct = default);
    Task<UserAccessDto> GetUserAccessAsync(int userId, string role, CancellationToken ct = default);

    Task<AccessPageDto<GroupListDto>> SearchGroupsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<GroupDetailDto?> GetGroupAsync(int id, CancellationToken ct = default);
    Task<List<GroupListDto>> GroupLookupAsync(CancellationToken ct = default);
    Task<GroupDetailDto> SaveGroupAsync(GroupDetailDto dto, CancellationToken ct = default);

    Task<AccessPageDto<ProfileListDto>> SearchProfilesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<ProfileDetailDto?> GetProfileAsync(int id, CancellationToken ct = default);
    Task<ProfileDetailDto> SaveProfileAsync(ProfileDetailDto dto, CancellationToken ct = default);
}

public class AccessPageDto<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public List<T> Data { get; set; } = new();
}

/// <summary>One node of the policy permission tree: a module, a screen, or a screen permission.</summary>
public class AccessTreeNodeDto
{
    public string Key { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public List<AccessTreeNodeDto> Children { get; set; } = new();
}

/// <summary>What a signed-in user may open. Source is "all" for a super administrator,
/// "policy" when the user's group policies decide, and "role" when the user has no active profile or group.</summary>
public class UserAccessDto
{
    public string Source { get; set; } = "role";
    public List<string> Modules { get; set; } = new();
    public List<string> Screens { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}

public class PolicyListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RecordStatusId { get; set; }
}

public class PolicyDetailDto : PolicyListDto
{
    /// <summary>Granted screen permissions. The policy's screens and modules follow from these.</summary>
    public List<int> PermissionIds { get; set; } = new();
    public List<int> ScreenIds { get; set; } = new();
}

public class GroupListDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public int RecordStatusId { get; set; }
}

public class GroupDetailDto : GroupListDto
{
    public List<int> PolicyIds { get; set; } = new();
}

public class ProfileListDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string LoginId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int RecordStatusId { get; set; }
}

public class ProfileDetailDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Initials { get; set; }
    public string? Title { get; set; }
    public string LoginId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? CellPhone { get; set; }
    public string Department { get; set; } = string.Empty;
    public int AccessGroupId { get; set; }
    public string? AccessGroupCode { get; set; }
    public string DefaultBranchKey { get; set; } = string.Empty;
    public string? DefaultBranchName { get; set; }
    public List<string> BranchKeys { get; set; } = new();
    public bool IsBiller { get; set; }
    public string? Password { get; set; }
    public int RecordStatusId { get; set; }
}
