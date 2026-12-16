using DMS.Api.Authorization;
using DMS.Application.Common.Models;
using DMS.Application.Features.ChartAdmin;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/chart-admin")]
public class ChartAdminController : ApiControllerBase
{
    private readonly IChartAdminService _service;

    public ChartAdminController(IChartAdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<ChartAdminBundleDto>>> Get(CancellationToken ct)
        => Success(await _service.GetBundleAsync(ct));

    [HttpGet("open/{checkInKey}")]
    public async Task<ActionResult<ApiResponse<EhrOpenDto>>> Open(string checkInKey, CancellationToken ct)
        => Success(await _service.OpenAsync(checkInKey, ct));

    [HttpPost("screens")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<ChartScreenDto>>> SaveScreen([FromBody] ChartScreenDto dto, CancellationToken ct)
        => Success(await _service.SaveScreenAsync(dto, ct));

    [HttpDelete("screens/{id:int}")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteScreen(int id, CancellationToken ct)
        => Success(await _service.DeleteScreenAsync(id, ct));

    [HttpPost("groups")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<ChartGroupDto>>> SaveGroup([FromBody] ChartGroupDto dto, CancellationToken ct)
        => Success(await _service.SaveGroupAsync(dto, ct));

    [HttpDelete("groups/{id:int}")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteGroup(int id, CancellationToken ct)
        => Success(await _service.DeleteGroupAsync(id, ct));

    [HttpPost("placements")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<ChartPlacementDto>>> SavePlacement([FromBody] ChartPlacementDto dto, CancellationToken ct)
        => Success(await _service.SavePlacementAsync(dto, ct));

    [HttpDelete("placements/{id:int}")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<bool>>> DeletePlacement(int id, CancellationToken ct)
        => Success(await _service.DeletePlacementAsync(id, ct));

    [HttpPost("menu-items")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<ChartMenuItemDto>>> SaveMenu([FromBody] ChartMenuItemDto dto, CancellationToken ct)
        => Success(await _service.SaveMenuItemAsync(dto, ct));

    [HttpDelete("menu-items/{id:int}")]
    [RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteMenu(int id, CancellationToken ct)
        => Success(await _service.DeleteMenuItemAsync(id, ct));

    [HttpPost("visits")]
    public async Task<ActionResult<ApiResponse<ChartVisitDto>>> SaveVisit([FromBody] ChartVisitDto dto, CancellationToken ct)
        => Success(await _service.SaveVisitAsync(dto, ct));

    [HttpPost("visits/{id:int}/screens/{screenId:int}")]
    public async Task<ActionResult<ApiResponse<ChartVisitDto>>> MarkScreen(int id, int screenId, [FromQuery] bool done = true, CancellationToken ct = default)
    {
        var row = await _service.MarkScreenAsync(id, screenId, done, ct);
        return row == null ? NotFoundResponse<ChartVisitDto>("Visit was not found.") : Success(row);
    }

    [HttpPost("aftercare-catalog")]
    public async Task<ActionResult<ApiResponse<InstructionCatalogDto>>> SaveAftercareCatalog([FromBody] InstructionCatalogDto dto, CancellationToken ct)
        => Success(await _service.SaveAftercareCatalogAsync(dto, ct));

    [HttpPost("aftercare")]
    public async Task<ActionResult<ApiResponse<VisitInstructionDto>>> SaveAftercare([FromBody] VisitInstructionDto dto, CancellationToken ct)
        => Success(await _service.SaveAftercareAsync(dto, ct));

    [HttpPost("special-catalog")]
    public async Task<ActionResult<ApiResponse<InstructionCatalogDto>>> SaveSpecialCatalog([FromBody] InstructionCatalogDto dto, CancellationToken ct)
        => Success(await _service.SaveSpecialCatalogAsync(dto, ct));

    [HttpPost("special")]
    public async Task<ActionResult<ApiResponse<VisitInstructionDto>>> SaveSpecial([FromBody] VisitInstructionDto dto, CancellationToken ct)
        => Success(await _service.SaveSpecialAsync(dto, ct));
}
