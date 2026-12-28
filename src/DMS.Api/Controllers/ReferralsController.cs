using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/referrals")]
public class ReferralsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public ReferralsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<ReferralOverviewSummaryDto>>> GetOverview(
        [FromQuery] string? branchId,
        CancellationToken ct)
    {
        var summary = await _service.GetReferralOverviewSummaryAsync(branchId, ct);
        return Success(summary);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DentalReferralDto>>>> GetReferrals(
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] string? type,
        [FromQuery] string? patientId,
        CancellationToken ct)
    {
        var list = await _service.GetReferralsAsync(branchId, status, priority, type, patientId, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DentalReferralDto>>> GetReferralById(
        string id,
        CancellationToken ct)
    {
        var r = await _service.GetReferralByIdAsync(id, ct);
        if (r == null) return NotFoundResponse<DentalReferralDto>("Referral not found");
        return Success(r);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<DentalReferralDto>>> SaveReferral(
        [FromBody] DentalReferralDto dto,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var saved = await _service.SaveReferralAsync(dto, op, ct);
        return Success(saved);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<ApiResponse<DentalReferralDto>>> UpdateStatus(
        string id,
        [FromBody] UpdateReferralStatusRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdateReferralStatusAsync(id, req, op, ct);
        return Success(updated);
    }

    [HttpGet("{id}/communications")]
    public async Task<ActionResult<ApiResponse<List<ReferralCommunicationDto>>>> GetCommunications(
        string id,
        CancellationToken ct)
    {
        var comms = await _service.GetReferralCommunicationsAsync(id, ct);
        return Success(comms);
    }

    [HttpPost("{id}/communications")]
    public async Task<ActionResult<ApiResponse<ReferralCommunicationDto>>> AddCommunication(
        string id,
        [FromBody] AddReferralCommunicationRequestDto req,
        CancellationToken ct)
    {
        req.ReferralId = id;
        if (string.IsNullOrWhiteSpace(req.SenderName))
            req.SenderName = GetOperatorName();

        var added = await _service.AddReferralCommunicationAsync(req, ct);
        return Success(added);
    }

    [HttpGet("{id}/letter")]
    public async Task<IActionResult> GetReferralLetter(
        string id,
        CancellationToken ct)
    {
        var html = await _service.GenerateReferralLetterHtmlAsync(id, ct);
        return Content(html, "text/html");
    }

    [HttpGet("specialists")]
    public async Task<ActionResult<ApiResponse<List<SpecialistDirectoryEntryDto>>>> GetSpecialistDirectory(
        CancellationToken ct)
    {
        var specialists = await _service.GetSpecialistDirectoryAsync(ct);
        return Success(specialists);
    }

    [HttpPost("specialists")]
    public async Task<ActionResult<ApiResponse<SpecialistDirectoryEntryDto>>> SaveSpecialist(
        [FromBody] SpecialistDirectoryEntryDto dto,
        CancellationToken ct)
    {
        var saved = await _service.SaveSpecialistDirectoryEntryAsync(dto, ct);
        return Success(saved);
    }
}
