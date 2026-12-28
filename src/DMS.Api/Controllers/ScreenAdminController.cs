using DMS.Api.Authorization;
using DMS.Application.Common.Models;
using DMS.Application.Features.ScreenAdmin;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/screen-admin")]
[RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
public class ScreenAdminController : ApiControllerBase
{
    private readonly IScreenAdminService _service;

    public ScreenAdminController(IScreenAdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<ScreenAdminBundleDto>>> Get(CancellationToken ct)
        => Success(await _service.GetBundleAsync(ct));

    [HttpGet("practice-menu")]
    public async Task<ActionResult<ApiResponse<List<PracticeMenuColumnDto>>>> PracticeMenu([FromQuery] bool patient = false, [FromQuery] bool checkin = false, [FromQuery] string? appointmentKey = null, CancellationToken ct = default)
        => Success(await _service.GetPracticeMenuAsync(patient, checkin, appointmentKey, ct));

    [HttpPost("menus")]
    public async Task<ActionResult<ApiResponse<SubMenuDto>>> SaveMenu([FromBody] SubMenuDto dto, CancellationToken ct)
        => Success(await _service.SaveMenuAsync(dto, ct));

    [HttpDelete("menus/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteMenu(int id, CancellationToken ct)
        => Success(await _service.DeleteMenuAsync(id, ct));

    [HttpPost("menu-items")]
    public async Task<ActionResult<ApiResponse<SubMenuItemDto>>> SaveMenuItem([FromBody] SubMenuItemDto dto, CancellationToken ct)
        => Success(await _service.SaveMenuItemAsync(dto, ct));

    [HttpDelete("menu-items/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteMenuItem(int id, CancellationToken ct)
        => Success(await _service.DeleteMenuItemAsync(id, ct));

    [HttpPost("templates")]
    public async Task<ActionResult<ApiResponse<ChartTemplateDto>>> SaveTemplate([FromBody] ChartTemplateDto dto, CancellationToken ct)
        => Success(await _service.SaveTemplateAsync(dto, ct));

    [HttpPost("templates/graph")]
    public async Task<ActionResult<ApiResponse<ChartTemplateDto>>> SaveTemplateGraph([FromBody] TemplateGraphRequest request, CancellationToken ct)
        => Success(await _service.SaveTemplateGraphAsync(request, ct));

    [HttpDelete("templates/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteTemplate(int id, CancellationToken ct)
        => Success(await _service.DeleteTemplateAsync(id, ct));

    [HttpPost("template-menus")]
    public async Task<ActionResult<ApiResponse<TemplateMenuDto>>> SaveTemplateMenu([FromBody] TemplateMenuDto dto, CancellationToken ct)
        => Success(await _service.SaveTemplateMenuAsync(dto, ct));

    [HttpDelete("template-menus/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteTemplateMenu(int id, CancellationToken ct)
        => Success(await _service.DeleteTemplateMenuAsync(id, ct));

    [HttpPost("visit-types")]
    public async Task<ActionResult<ApiResponse<TemplateVisitTypeDto>>> SaveVisitType([FromBody] TemplateVisitTypeDto dto, CancellationToken ct)
        => Success(await _service.SaveVisitTypeAsync(dto, ct));

    [HttpDelete("visit-types/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteVisitType(int id, CancellationToken ct)
        => Success(await _service.DeleteVisitTypeAsync(id, ct));

    [HttpPost("special")]
    public async Task<ActionResult<ApiResponse<SpecialInstructionDto>>> SaveSpecial([FromBody] SpecialInstructionDto dto, CancellationToken ct)
        => Success(await _service.SaveSpecialAsync(dto, ct));

    [HttpDelete("special/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteSpecial(int id, CancellationToken ct)
        => Success(await _service.DeleteSpecialAsync(id, ct));
}
