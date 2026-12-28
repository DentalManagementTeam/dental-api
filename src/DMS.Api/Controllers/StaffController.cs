using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class StaffController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public StaffController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<StaffOverviewSummaryDto>>> GetOverview(
        [FromQuery] string? branchId,
        CancellationToken ct = default)
    {
        var summary = await _service.GetStaffOverviewSummaryAsync(branchId, ct);
        return Success(summary);
    }

    // 1. Staff Profiles
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<StaffProfileDto>>>> GetStaff(
        [FromQuery] string? branchId,
        [FromQuery] string? department,
        [FromQuery] string? role,
        [FromQuery] string? search,
        [FromHeader(Name = "X-User-Role")] string? userRole,
        [FromHeader(Name = "X-User-Id")] string? userId,
        CancellationToken ct = default)
    {
        var list = await _service.GetStaffProfilesAsync(branchId, department, role, search, userRole, userId, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<StaffProfileDto>>> GetStaffById(
        string id,
        [FromHeader(Name = "X-User-Role")] string? userRole,
        [FromHeader(Name = "X-User-Id")] string? userId,
        CancellationToken ct = default)
    {
        var staff = await _service.GetStaffProfileByIdAsync(id, userRole, userId, ct);
        if (staff == null)
            return NotFound(ApiResponse<StaffProfileDto>.Fail("Staff profile not found"));

        return Success(staff);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<StaffProfileDto>>> SaveStaff(
        [FromBody] CreateOrUpdateStaffProfileDto dto,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "HR Administrator";
        var result = await _service.SaveStaffProfileAsync(dto, op, ct);
        return Success(result);
    }

    [HttpPatch("{id}/account-access")]
    public async Task<ActionResult<ApiResponse<StaffProfileDto>>> UpdateAccountAccess(
        string id,
        [FromBody] UpdateStaffAccountAccessDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "System Administrator";
        var result = await _service.UpdateStaffAccountAccessAsync(id, req, op, ct);
        if (result == null)
            return NotFound(ApiResponse<StaffProfileDto>.Fail("Staff profile not found"));

        return Success(result);
    }

    // 2. Work Schedules
    [HttpGet("schedules")]
    public async Task<ActionResult<ApiResponse<List<StaffWorkScheduleDto>>>> GetSchedules(
        [FromQuery] string? staffId,
        [FromQuery] string? branchId,
        [FromQuery] string? dayOfWeek,
        CancellationToken ct = default)
    {
        var list = await _service.GetStaffWorkSchedulesAsync(staffId, branchId, dayOfWeek, ct);
        return Success(list);
    }

    [HttpPost("schedules")]
    public async Task<ActionResult<ApiResponse<StaffWorkScheduleDto>>> SaveSchedule(
        [FromBody] SaveStaffWorkScheduleDto dto,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Practice Manager";
        var result = await _service.SaveStaffWorkScheduleAsync(dto, op, ct);
        return Success(result);
    }

    [HttpDelete("schedules/{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteSchedule(
        string id,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Practice Manager";
        var result = await _service.DeleteStaffWorkScheduleAsync(id, op, ct);
        return Success(result);
    }

    // 3. Leaves
    [HttpGet("leaves")]
    public async Task<ActionResult<ApiResponse<List<StaffLeaveDto>>>> GetLeaves(
        [FromQuery] string? staffId,
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        [FromHeader(Name = "X-User-Role")] string? userRole,
        [FromHeader(Name = "X-User-Id")] string? userId,
        CancellationToken ct = default)
    {
        var list = await _service.GetStaffLeavesAsync(staffId, branchId, status, userRole, userId, ct);
        return Success(list);
    }

    [HttpPost("leaves")]
    public async Task<ActionResult<ApiResponse<StaffLeaveDto>>> ApplyLeave(
        [FromBody] ApplyLeaveRequestDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Staff Member";
        var result = await _service.ApplyStaffLeaveAsync(req, op, ct);
        return Success(result);
    }

    [HttpPatch("leaves/{id}/review")]
    public async Task<ActionResult<ApiResponse<StaffLeaveDto>>> ReviewLeave(
        string id,
        [FromBody] ReviewLeaveRequestDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Practice Manager";
        var result = await _service.ReviewStaffLeaveAsync(id, req, op, ct);
        if (result == null)
            return NotFound(ApiResponse<StaffLeaveDto>.Fail("Leave request not found"));

        return Success(result);
    }

    // 4. Attendance & Time Clock
    [HttpGet("attendance")]
    public async Task<ActionResult<ApiResponse<List<StaffAttendanceDto>>>> GetAttendance(
        [FromQuery] string? date,
        [FromQuery] string? staffId,
        [FromQuery] string? branchId,
        CancellationToken ct = default)
    {
        var list = await _service.GetStaffAttendancesAsync(date, staffId, branchId, ct);
        return Success(list);
    }

    [HttpPost("attendance/punch")]
    public async Task<ActionResult<ApiResponse<StaffAttendanceDto>>> Punch(
        [FromBody] ClockInOutRequestDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Self Service";
        var result = await _service.RecordClockInOutAsync(req, op, ct);
        return Success(result);
    }

    [HttpPost("attendance/manual")]
    public async Task<ActionResult<ApiResponse<StaffAttendanceDto>>> ManualAttendance(
        [FromBody] ManualAttendanceRequestDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "HR Administrator";
        var result = await _service.SaveManualAttendanceAsync(req, op, ct);
        return Success(result);
    }

    // 5. Basic Payroll Integration
    [HttpGet("payroll")]
    public async Task<ActionResult<ApiResponse<List<StaffPayrollDto>>>> GetPayrolls(
        [FromQuery] int? month,
        [FromQuery] int? year,
        [FromQuery] string? staffId,
        [FromQuery] string? branchId,
        [FromHeader(Name = "X-User-Role")] string? userRole,
        [FromHeader(Name = "X-User-Id")] string? userId,
        CancellationToken ct = default)
    {
        var list = await _service.GetStaffPayrollsAsync(month, year, staffId, branchId, userRole, userId, ct);
        return Success(list);
    }

    [HttpGet("payroll/{id}")]
    public async Task<ActionResult<ApiResponse<StaffPayrollDto>>> GetPayrollById(
        string id,
        [FromHeader(Name = "X-User-Role")] string? userRole,
        [FromHeader(Name = "X-User-Id")] string? userId,
        CancellationToken ct = default)
    {
        var p = await _service.GetStaffPayrollByIdAsync(id, userRole, userId, ct);
        if (p == null)
            return NotFound(ApiResponse<StaffPayrollDto>.Fail("Payroll record not found or access restricted"));

        return Success(p);
    }

    [HttpPost("payroll/generate")]
    public async Task<ActionResult<ApiResponse<List<StaffPayrollDto>>>> GeneratePayroll(
        [FromBody] GeneratePayrollRequestDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Accountant";
        var list = await _service.GenerateMonthlyPayrollAsync(req, op, ct);
        return Success(list);
    }

    [HttpPatch("payroll/{id}/status")]
    public async Task<ActionResult<ApiResponse<StaffPayrollDto>>> UpdatePayrollStatus(
        string id,
        [FromBody] UpdatePayrollStatusDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Financial Controller";
        var result = await _service.UpdatePayrollStatusAsync(id, req, op, ct);
        if (result == null)
            return NotFound(ApiResponse<StaffPayrollDto>.Fail("Payroll record not found"));

        return Success(result);
    }

    // 6. Documents
    [HttpGet("documents")]
    public async Task<ActionResult<ApiResponse<List<StaffDocumentDto>>>> GetDocuments(
        [FromQuery] string? staffId,
        [FromHeader(Name = "X-User-Role")] string? userRole,
        [FromHeader(Name = "X-User-Id")] string? userId,
        CancellationToken ct = default)
    {
        var list = await _service.GetStaffDocumentsAsync(staffId, userRole, userId, ct);
        return Success(list);
    }

    [HttpPost("documents")]
    public async Task<ActionResult<ApiResponse<StaffDocumentDto>>> UploadDocument(
        [FromBody] UploadStaffDocumentDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "HR Administrator";
        var result = await _service.UploadStaffDocumentAsync(req, op, ct);
        return Success(result);
    }

    [HttpDelete("documents/{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteDocument(
        string id,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "HR Administrator";
        var result = await _service.DeleteStaffDocumentAsync(id, op, ct);
        return Success(result);
    }

    // 7. Performance Reports
    [HttpGet("performance")]
    public async Task<ActionResult<ApiResponse<List<StaffPerformanceReportDto>>>> GetPerformance(
        [FromQuery] string? branchId,
        [FromQuery] int? month,
        [FromQuery] int? year,
        CancellationToken ct = default)
    {
        var list = await _service.GetStaffPerformanceReportsAsync(branchId, month, year, ct);
        return Success(list);
    }
}
