using DMS.Api.Authorization;
using DMS.Application.Common.Models;
using DMS.Application.Features.MacroAdmin;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/macro-admin")]
[RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
public class MacroAdminController : ApiControllerBase
{
    private readonly IMacroAdminService _service;

    public MacroAdminController(IMacroAdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<MacroAdminBundleDto>>> Get(CancellationToken ct)
        => Success(await _service.GetBundleAsync(ct));

    [HttpPost("groups")]
    public async Task<ActionResult<ApiResponse<MacroGroupDto>>> SaveGroup([FromBody] MacroGroupDto dto, CancellationToken ct)
        => Success(await _service.SaveGroupAsync(dto, ct));

    [HttpDelete("groups/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteGroup(int id, CancellationToken ct)
        => Success(await _service.DeleteGroupAsync(id, ct));

    [HttpPost("group-values")]
    public async Task<ActionResult<ApiResponse<MacroGroupValueDto>>> SaveGroupValue([FromBody] MacroGroupValueDto dto, CancellationToken ct)
        => Success(await _service.SaveGroupValueAsync(dto, ct));

    [HttpDelete("group-values/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteGroupValue(int id, CancellationToken ct)
        => Success(await _service.DeleteGroupValueAsync(id, ct));

    [HttpPost("masters")]
    public async Task<ActionResult<ApiResponse<MacroMasterDto>>> SaveMaster([FromBody] MacroMasterDto dto, CancellationToken ct)
        => Success(await _service.SaveMasterAsync(dto, ct));

    [HttpDelete("masters/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteMaster(int id, CancellationToken ct)
        => Success(await _service.DeleteMasterAsync(id, ct));

    [HttpPost("permissions")]
    public async Task<ActionResult<ApiResponse<MacroPermissionDto>>> SavePermission([FromBody] MacroPermissionDto dto, CancellationToken ct)
        => Success(await _service.SavePermissionAsync(dto, ct));

    [HttpDelete("permissions/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeletePermission(int id, CancellationToken ct)
        => Success(await _service.DeletePermissionAsync(id, ct));

    [HttpPost("fields")]
    public async Task<ActionResult<ApiResponse<MacroFieldDto>>> SaveField([FromBody] MacroFieldDto dto, CancellationToken ct)
        => Success(await _service.SaveFieldAsync(dto, ct));

    [HttpDelete("fields/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteField(int id, CancellationToken ct)
        => Success(await _service.DeleteFieldAsync(id, ct));

    [HttpPost("parameters")]
    public async Task<ActionResult<ApiResponse<MacroParameterDto>>> SaveParameter([FromBody] MacroParameterDto dto, CancellationToken ct)
        => Success(await _service.SaveParameterAsync(dto, ct));

    [HttpDelete("parameters/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteParameter(int id, CancellationToken ct)
        => Success(await _service.DeleteParameterAsync(id, ct));

    [HttpPost("field-groups")]
    public async Task<ActionResult<ApiResponse<MacroFieldGroupDto>>> SaveFieldGroup([FromBody] MacroFieldGroupDto dto, CancellationToken ct)
        => Success(await _service.SaveFieldGroupAsync(dto, ct));

    [HttpDelete("field-groups/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteFieldGroup(int id, CancellationToken ct)
        => Success(await _service.DeleteFieldGroupAsync(id, ct));

    [HttpPost("field-group-values")]
    public async Task<ActionResult<ApiResponse<MacroFieldGroupValueDto>>> SaveFieldGroupValue([FromBody] MacroFieldGroupValueDto dto, CancellationToken ct)
        => Success(await _service.SaveFieldGroupValueAsync(dto, ct));

    [HttpDelete("field-group-values/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteFieldGroupValue(int id, CancellationToken ct)
        => Success(await _service.DeleteFieldGroupValueAsync(id, ct));

    [HttpGet("groups/search")]
    public async Task<ActionResult<ApiResponse<MacroPageDto<MacroGroupDto>>>> SearchGroups([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchGroupsAsync(searchText, page, pageSize, ct));

    [HttpGet("fields/search")]
    public async Task<ActionResult<ApiResponse<MacroPageDto<MacroFieldDto>>>> SearchFields([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchFieldsAsync(searchText, page, pageSize, ct));

    [HttpGet("fields/{id:int}")]
    public async Task<ActionResult<ApiResponse<MacroFieldDto>>> GetField(int id, CancellationToken ct)
    {
        var row = await _service.GetFieldAsync(id, ct);
        return row == null ? NotFoundResponse<MacroFieldDto>("Macro field was not found.") : Success(row);
    }

    [HttpGet("field-groups/search")]
    public async Task<ActionResult<ApiResponse<MacroPageDto<MacroFieldGroupDto>>>> SearchFieldGroups([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchFieldGroupsAsync(searchText, page, pageSize, ct));

    [HttpGet("field-groups/{id:int}")]
    public async Task<ActionResult<ApiResponse<MacroFieldGroupDto>>> GetFieldGroup(int id, CancellationToken ct)
    {
        var row = await _service.GetFieldGroupAsync(id, ct);
        return row == null ? NotFoundResponse<MacroFieldGroupDto>("Macro field group was not found.") : Success(row);
    }

    [HttpGet("masters/search")]
    public async Task<ActionResult<ApiResponse<MacroPageDto<MacroMasterDto>>>> SearchMasters([FromQuery] string? searchText, [FromQuery] int? macroGroupId, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchMastersAsync(searchText, macroGroupId, page, pageSize, ct));

    [HttpGet("masters/{id:int}")]
    public async Task<ActionResult<ApiResponse<MacroMasterDto>>> GetMaster(int id, CancellationToken ct)
    {
        var row = await _service.GetMasterAsync(id, ct);
        return row == null ? NotFoundResponse<MacroMasterDto>("Macro was not found.") : Success(row);
    }

    [HttpGet("special/search")]
    public async Task<ActionResult<ApiResponse<MacroPageDto<MacroSpecialDto>>>> SearchSpecial([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchSpecialAsync(searchText, page, pageSize, ct));

    [HttpGet("special/{id:int}")]
    public async Task<ActionResult<ApiResponse<MacroSpecialDto>>> GetSpecial(int id, CancellationToken ct)
    {
        var row = await _service.GetSpecialAsync(id, ct);
        return row == null ? NotFoundResponse<MacroSpecialDto>("Special instruction was not found.") : Success(row);
    }

    [HttpPost("special")]
    public async Task<ActionResult<ApiResponse<MacroSpecialDto>>> SaveSpecial([FromBody] MacroSpecialDto dto, CancellationToken ct)
        => Success(await _service.SaveSpecialAsync(dto, ct));

    [HttpDelete("special/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteSpecial(int id, CancellationToken ct)
        => Success(await _service.DeleteSpecialAsync(id, ct));
}
