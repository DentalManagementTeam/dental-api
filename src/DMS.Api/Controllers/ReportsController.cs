using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class ReportsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public ReportsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet("patients")]
    public async Task<ActionResult<ApiResponse<PatientAnalyticsReportDto>>> GetPatientReport(
        [FromQuery] string? startDate,
        [FromQuery] string? endDate,
        [FromQuery] string? branchId,
        [FromQuery] string? dentistId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? searchTerm = null,
        CancellationToken ct = default)
    {
        var filter = new ReportFilterDto
        {
            StartDate = startDate,
            EndDate = endDate,
            BranchId = branchId,
            DentistId = dentistId,
            Page = page,
            PageSize = pageSize,
            SearchTerm = searchTerm
        };
        var result = await _service.GetPatientAnalyticsReportAsync(filter, ct);
        return Success(result);
    }

    [HttpGet("appointments")]
    public async Task<ActionResult<ApiResponse<AppointmentAnalyticsReportDto>>> GetAppointmentReport(
        [FromQuery] string? startDate,
        [FromQuery] string? endDate,
        [FromQuery] string? branchId,
        [FromQuery] string? dentistId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var filter = new ReportFilterDto
        {
            StartDate = startDate,
            EndDate = endDate,
            BranchId = branchId,
            DentistId = dentistId,
            Page = page,
            PageSize = pageSize
        };
        var result = await _service.GetAppointmentAnalyticsReportAsync(filter, ct);
        return Success(result);
    }

    [HttpGet("clinical")]
    public async Task<ActionResult<ApiResponse<ClinicalAnalyticsReportDto>>> GetClinicalReport(
        [FromQuery] string? startDate,
        [FromQuery] string? endDate,
        [FromQuery] string? branchId,
        [FromQuery] string? dentistId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var filter = new ReportFilterDto
        {
            StartDate = startDate,
            EndDate = endDate,
            BranchId = branchId,
            DentistId = dentistId,
            Page = page,
            PageSize = pageSize
        };
        var result = await _service.GetClinicalAnalyticsReportAsync(filter, ct);
        return Success(result);
    }

    [HttpGet("financial")]
    public async Task<ActionResult<ApiResponse<FinancialAnalyticsReportDto>>> GetFinancialReport(
        [FromQuery] string? startDate,
        [FromQuery] string? endDate,
        [FromQuery] string? branchId,
        [FromQuery] string? dentistId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var filter = new ReportFilterDto
        {
            StartDate = startDate,
            EndDate = endDate,
            BranchId = branchId,
            DentistId = dentistId,
            Page = page,
            PageSize = pageSize
        };
        var result = await _service.GetFinancialAnalyticsReportAsync(filter, GetAuthenticatedRole(), ct);
        return Success(result);
    }

    [HttpGet("inventory")]
    public async Task<ActionResult<ApiResponse<InventoryAnalyticsReportDto>>> GetInventoryReport(
        [FromQuery] string? startDate,
        [FromQuery] string? endDate,
        [FromQuery] string? branchId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var filter = new ReportFilterDto
        {
            StartDate = startDate,
            EndDate = endDate,
            BranchId = branchId,
            Page = page,
            PageSize = pageSize
        };
        var result = await _service.GetInventoryAnalyticsReportAsync(filter, ct);
        return Success(result);
    }

    [HttpPost("export")]
    public async Task<ActionResult<ApiResponse<ExportResultDto>>> ExportReport(
        [FromBody] ReportExportRequestDto request,
        CancellationToken ct = default)
    {
        var effectiveUserId = GetAuthenticatedUserKey();
        var effectiveUserName = GetOperatorName();
        var effectiveUserRole = GetAuthenticatedRole();

        var allowedExportRoles = new[] { "Super Administrator", "Clinic Owner", "Branch Administrator", "Accountant", "Auditor" };
        if (!allowedExportRoles.Contains(effectiveUserRole, StringComparer.OrdinalIgnoreCase))
        {
            return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<ExportResultDto>.Fail(
                $"Access Denied: Role '{effectiveUserRole}' does not possess authorization to export clinical or financial datasets."));
        }

        var result = await _service.ExportReportAsync(request, effectiveUserId, effectiveUserName, effectiveUserRole, ct);
        return Success(result);
    }
}
