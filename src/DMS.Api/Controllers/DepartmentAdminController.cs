using DMS.Api.Authorization;
using DMS.Application.Common.Models;
using DMS.Application.Features.Departments;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/departments")]
[RequireRoleForWrites(AccessPolicies.HumanResources)]
public class DepartmentAdminController : ApiControllerBase
{
    private readonly IDepartmentAdminService _service;
    public DepartmentAdminController(IDepartmentAdminService service) => _service = service;

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<DepartmentPageDto>>> Search([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchAsync(searchText, page, pageSize, ct));

    [HttpGet("lookup")]
    public async Task<ActionResult<ApiResponse<List<DepartmentListDto>>>> Lookup(CancellationToken ct) => Success(await _service.LookupAsync(ct));

    [HttpGet("visit-types")]
    public async Task<ActionResult<ApiResponse<DepartmentVisitsDto>>> VisitTypes(CancellationToken ct) => Success(await _service.VisitTypesAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<DepartmentDetailDto>>> Get(int id, CancellationToken ct)
    {
        var row = await _service.GetAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<DepartmentDetailDto>>> Save([FromBody] DepartmentDetailDto dto, CancellationToken ct)
        => Success(await _service.SaveAsync(dto, ct));
}
