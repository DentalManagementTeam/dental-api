using DMS.Api.Authorization;
using DMS.Application.Common.Models;
using DMS.Application.Features.ClinicMasters;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/clinic-masters")]
[RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
public class ClinicMastersController : ApiControllerBase
{
    private readonly IClinicMasterService _service;
    public ClinicMastersController(IClinicMasterService service) => _service = service;

    [HttpGet("tabs/search")]
    public async Task<ActionResult<ApiResponse<MasterPageDto<DocumentTabDto>>>> SearchTabs([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchTabsAsync(searchText, page, pageSize, ct));

    [HttpGet("tabs/lookup")]
    public async Task<ActionResult<ApiResponse<List<DocumentTabDto>>>> TabLookup(CancellationToken ct) => Success(await _service.TabLookupAsync(ct));

    [HttpGet("tabs/{id:int}")]
    public async Task<ActionResult<ApiResponse<DocumentTabDto>>> GetTab(int id, CancellationToken ct)
    {
        var row = await _service.GetTabAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost("tabs")]
    public async Task<ActionResult<ApiResponse<DocumentTabDto>>> SaveTab([FromBody] DocumentTabDto dto, CancellationToken ct)
        => Success(await _service.SaveTabAsync(dto, ct));

    [HttpGet("titles/search")]
    public async Task<ActionResult<ApiResponse<MasterPageDto<DocumentTitleDto>>>> SearchTitles([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchTitlesAsync(searchText, page, pageSize, ct));

    [HttpGet("titles/{id:int}")]
    public async Task<ActionResult<ApiResponse<DocumentTitleDto>>> GetTitle(int id, CancellationToken ct)
    {
        var row = await _service.GetTitleAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost("titles")]
    public async Task<ActionResult<ApiResponse<DocumentTitleDto>>> SaveTitle([FromBody] DocumentTitleDto dto, CancellationToken ct)
        => Success(await _service.SaveTitleAsync(dto, ct));

    [HttpGet("icd10/search")]
    public async Task<ActionResult<ApiResponse<MasterPageDto<Icd10ListDto>>>> SearchIcd([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchIcdAsync(searchText, page, pageSize, ct));

    [HttpGet("icd10/lookups")]
    public async Task<ActionResult<ApiResponse<Icd10LookupsDto>>> IcdLookups(CancellationToken ct) => Success(await _service.IcdLookupsAsync(ct));

    [HttpGet("icd10/{id:int}")]
    public async Task<ActionResult<ApiResponse<Icd10DetailDto>>> GetIcd(int id, CancellationToken ct)
    {
        var row = await _service.GetIcdAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost("icd10")]
    public async Task<ActionResult<ApiResponse<Icd10DetailDto>>> SaveIcd([FromBody] Icd10DetailDto dto, CancellationToken ct)
        => Success(await _service.SaveIcdAsync(dto, ct));
}
