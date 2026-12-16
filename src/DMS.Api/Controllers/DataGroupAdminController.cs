using DMS.Api.Authorization;
using DMS.Application.Common.Models;
using DMS.Application.Features.DataGroups;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/data-groups")]
[RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
public class DataGroupAdminController : ApiControllerBase
{
    private readonly IDataGroupAdminService _service;

    public DataGroupAdminController(IDataGroupAdminService service)
    {
        _service = service;
    }

    [HttpGet("types/search")]
    public async Task<ActionResult<ApiResponse<DataGroupPageDto<DataGroupTypeDto>>>> SearchTypes([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchTypesAsync(searchText, page, pageSize, ct));

    [HttpGet("types/lookup")]
    public async Task<ActionResult<ApiResponse<List<DataGroupTypeDto>>>> Lookup(CancellationToken ct)
        => Success(await _service.TypeLookupAsync(ct));

    [HttpGet("types/{id:int}")]
    public async Task<ActionResult<ApiResponse<DataGroupTypeDto>>> GetType(int id, CancellationToken ct)
    {
        var row = await _service.GetTypeAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost("types")]
    public async Task<ActionResult<ApiResponse<DataGroupTypeDto>>> SaveType([FromBody] DataGroupTypeDto dto, CancellationToken ct)
        => Success(await _service.SaveTypeAsync(dto, ct));

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<DataGroupPageDto<DataGroupRowDto>>>> Search([FromQuery] string? searchText, [FromQuery] int? groupTypeId, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchDataAsync(searchText, groupTypeId, page, pageSize, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<DataGroupRowDto>>> Get(int id, CancellationToken ct)
    {
        var row = await _service.GetDataAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<DataGroupRowDto>>> Save([FromBody] DataGroupRowDto dto, CancellationToken ct)
        => Success(await _service.SaveDataAsync(dto, ct));
}
