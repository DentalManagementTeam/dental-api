using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class MetricsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public MetricsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardMetricsDto>>> GetMetrics([FromQuery] string? branchId, CancellationToken ct)
    {
        var metrics = await _service.GetDashboardMetricsAsync(branchId, ct);
        return Success(metrics);
    }
}

[Route("api/v1/audit-logs")]
public class AuditLogsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public AuditLogsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AuditLogDto>>>> GetAuditLogs(CancellationToken ct)
    {
        var logs = await _service.GetAuditLogsAsync(ct);
        return Success(logs);
    }
}
