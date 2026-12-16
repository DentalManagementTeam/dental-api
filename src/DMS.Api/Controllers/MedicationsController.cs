using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class MedicationsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public MedicationsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MedicationCatalogItemDto>>>> GetMedications(
        [FromQuery] string? search,
        [FromQuery] string? category,
        CancellationToken ct)
    {
        var list = await _service.GetMedicationCatalogAsync(search, category, ct);
        return Success(list);
    }
}
