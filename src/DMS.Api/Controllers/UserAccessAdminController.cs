using DMS.Api.Authorization;
using DMS.Application.Common.Interfaces;
using DMS.Application.Common.Models;
using DMS.Application.Features.UserAccess;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/user-access")]
[RequireRoleForWrites(AccessPolicies.AccessAdministration)]
public class UserAccessAdminController : ApiControllerBase
{
    private readonly IUserAccessAdminService _service;
    private readonly ICurrentUserService _currentUser;

    public UserAccessAdminController(IUserAccessAdminService service, ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet("policy-tree")]
    public async Task<ActionResult<ApiResponse<List<AccessTreeNodeDto>>>> PolicyTree(CancellationToken ct) => Success(await _service.GetPermissionTreeAsync(ct));

    [HttpGet("my-access")]
    public async Task<ActionResult<ApiResponse<UserAccessDto>>> MyAccess(CancellationToken ct)
    {
        if (_currentUser.UserId is not int userId) return Unauthorized();
        var role = _currentUser.Roles.Contains("Super Administrator") ? "Super Administrator" : _currentUser.Roles.FirstOrDefault() ?? "";
        return Success(await _service.GetUserAccessAsync(userId, role, ct));
    }

    [HttpGet("policies/search")]
    public async Task<ActionResult<ApiResponse<AccessPageDto<PolicyListDto>>>> SearchPolicies([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchPoliciesAsync(searchText, page, pageSize, ct));

    [HttpGet("policies/lookup")]
    public async Task<ActionResult<ApiResponse<List<PolicyListDto>>>> PolicyLookup(CancellationToken ct) => Success(await _service.PolicyLookupAsync(ct));

    [HttpGet("policies/{id:int}")]
    public async Task<ActionResult<ApiResponse<PolicyDetailDto>>> GetPolicy(int id, CancellationToken ct)
    {
        var row = await _service.GetPolicyAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost("policies")]
    public async Task<ActionResult<ApiResponse<PolicyDetailDto>>> SavePolicy([FromBody] PolicyDetailDto dto, CancellationToken ct)
        => Success(await _service.SavePolicyAsync(dto, ct));

    [HttpGet("groups/search")]
    public async Task<ActionResult<ApiResponse<AccessPageDto<GroupListDto>>>> SearchGroups([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchGroupsAsync(searchText, page, pageSize, ct));

    [HttpGet("groups/lookup")]
    public async Task<ActionResult<ApiResponse<List<GroupListDto>>>> GroupLookup(CancellationToken ct) => Success(await _service.GroupLookupAsync(ct));

    [HttpGet("groups/{id:int}")]
    public async Task<ActionResult<ApiResponse<GroupDetailDto>>> GetGroup(int id, CancellationToken ct)
    {
        var row = await _service.GetGroupAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost("groups")]
    public async Task<ActionResult<ApiResponse<GroupDetailDto>>> SaveGroup([FromBody] GroupDetailDto dto, CancellationToken ct)
        => Success(await _service.SaveGroupAsync(dto, ct));

    [HttpGet("profiles/search")]
    public async Task<ActionResult<ApiResponse<AccessPageDto<ProfileListDto>>>> SearchProfiles([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchProfilesAsync(searchText, page, pageSize, ct));

    [HttpGet("profiles/{id:int}")]
    public async Task<ActionResult<ApiResponse<ProfileDetailDto>>> GetProfile(int id, CancellationToken ct)
    {
        var row = await _service.GetProfileAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost("profiles")]
    public async Task<ActionResult<ApiResponse<ProfileDetailDto>>> SaveProfile([FromBody] ProfileDetailDto dto, CancellationToken ct)
        => Success(await _service.SaveProfileAsync(dto, ct));
}
