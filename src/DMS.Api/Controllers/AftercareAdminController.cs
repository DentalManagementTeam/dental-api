using DMS.Api.Authorization;
using DMS.Application.Common.Models;
using DMS.Application.Features.Aftercare;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/aftercare-instructions")]
[RequireRoleForWrites(AccessPolicies.ClinicalSetup)]
public class AftercareAdminController : ApiControllerBase
{
    private readonly IAftercareAdminService _service;

    public AftercareAdminController(IAftercareAdminService service)
    {
        _service = service;
    }

    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<AftercarePageDto>>> Search([FromQuery] string? searchText, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default)
        => Success(await _service.SearchAsync(searchText, page, pageSize, ct));

    [HttpGet("body-parts")]
    public async Task<ActionResult<ApiResponse<List<AftercareBodyPartDto>>>> BodyParts(CancellationToken ct)
        => Success(await _service.BodyPartsAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<AftercareInstructionDto>>> Get(int id, CancellationToken ct)
    {
        var row = await _service.GetAsync(id, ct);
        return row == null ? NotFound() : Success(row);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AftercareInstructionDto>>> Save([FromBody] AftercareInstructionDto dto, CancellationToken ct)
        => Success(await _service.SaveAsync(dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id, CancellationToken ct)
        => Success(await _service.DeleteAsync(id, ct));
}
