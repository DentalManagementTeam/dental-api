using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using DMS.Infrastructure.Insurance;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class InsuranceController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public InsuranceController(IDentalClinicService service)
    {
        _service = service;
    }

    // ==========================================
    // Overview & KPIs
    // ==========================================
    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<InsuranceOverviewSummaryDto>>> GetOverview(CancellationToken ct)
    {
        var summary = await _service.GetInsuranceOverviewSummaryAsync(ct);
        return Success(summary);
    }

    // ==========================================
    // Insurance Providers
    // ==========================================
    [HttpGet("providers")]
    public async Task<ActionResult<ApiResponse<List<InsuranceProviderDto>>>> GetProviders(CancellationToken ct)
    {
        var list = await _service.GetInsuranceProvidersAsync(ct);
        return Success(list);
    }

    [HttpGet("providers/{id}")]
    public async Task<ActionResult<ApiResponse<InsuranceProviderDto>>> GetProviderById(string id, CancellationToken ct)
    {
        var provider = await _service.GetInsuranceProviderByIdAsync(id, ct);
        if (provider == null) return NotFoundResponse<InsuranceProviderDto>($"Provider '{id}' not found.");
        return Success(provider);
    }

    [HttpPost("providers")]
    public async Task<ActionResult<ApiResponse<InsuranceProviderDto>>> CreateProvider([FromBody] InsuranceProviderDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var created = await _service.CreateInsuranceProviderAsync(dto, op, ct);
        return CreatedResponse(created);
    }

    [HttpPut("providers/{id}")]
    public async Task<ActionResult<ApiResponse<InsuranceProviderDto>>> UpdateProvider(string id, [FromBody] InsuranceProviderDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdateInsuranceProviderAsync(id, dto, op, ct);
        if (updated == null) return NotFoundResponse<InsuranceProviderDto>($"Provider '{id}' not found.");
        return Success(updated);
    }

    // ==========================================
    // Benefit Plans
    // ==========================================
    [HttpGet("plans")]
    public async Task<ActionResult<ApiResponse<List<InsurancePlanDto>>>> GetPlans([FromQuery] string? providerId, CancellationToken ct)
    {
        var list = await _service.GetInsurancePlansAsync(providerId, ct);
        return Success(list);
    }

    [HttpGet("plans/{id}")]
    public async Task<ActionResult<ApiResponse<InsurancePlanDto>>> GetPlanById(string id, CancellationToken ct)
    {
        var plan = await _service.GetInsurancePlanByIdAsync(id, ct);
        if (plan == null) return NotFoundResponse<InsurancePlanDto>($"Benefit plan '{id}' not found.");
        return Success(plan);
    }

    [HttpPost("plans")]
    public async Task<ActionResult<ApiResponse<InsurancePlanDto>>> CreatePlan([FromBody] InsurancePlanDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var created = await _service.CreateInsurancePlanAsync(dto, op, ct);
        return CreatedResponse(created);
    }

    [HttpPut("plans/{id}")]
    public async Task<ActionResult<ApiResponse<InsurancePlanDto>>> UpdatePlan(string id, [FromBody] InsurancePlanDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdateInsurancePlanAsync(id, dto, op, ct);
        if (updated == null) return NotFoundResponse<InsurancePlanDto>($"Benefit plan '{id}' not found.");
        return Success(updated);
    }

    // ==========================================
    // Patient Policies & Verification
    // ==========================================
    [HttpGet("policies")]
    public async Task<ActionResult<ApiResponse<List<PatientInsurancePolicyDto>>>> GetPolicies([FromQuery] string? patientId, CancellationToken ct)
    {
        var list = await _service.GetPatientPoliciesAsync(patientId, ct);
        return Success(list);
    }

    [HttpGet("policies/{id}")]
    public async Task<ActionResult<ApiResponse<PatientInsurancePolicyDto>>> GetPolicyById(string id, CancellationToken ct)
    {
        var policy = await _service.GetPatientPolicyByIdAsync(id, ct);
        if (policy == null) return NotFoundResponse<PatientInsurancePolicyDto>($"Policy '{id}' not found.");
        return Success(policy);
    }

    [HttpPost("policies")]
    public async Task<ActionResult<ApiResponse<PatientInsurancePolicyDto>>> CreatePolicy([FromBody] PatientInsurancePolicyDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var created = await _service.CreatePatientPolicyAsync(dto, op, ct);
        return CreatedResponse(created);
    }

    [HttpPut("policies/{id}")]
    public async Task<ActionResult<ApiResponse<PatientInsurancePolicyDto>>> UpdatePolicy(string id, [FromBody] PatientInsurancePolicyDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdatePatientPolicyAsync(id, dto, op, ct);
        if (updated == null) return NotFoundResponse<PatientInsurancePolicyDto>($"Policy '{id}' not found.");
        return Success(updated);
    }

    [HttpPost("policies/{id}/verify")]
    public async Task<ActionResult<ApiResponse<EligibilityVerificationResult>>> VerifyPolicy(string id, CancellationToken ct)
    {
        var op = GetOperatorName();
        var res = await _service.VerifyPatientPolicyEligibilityAsync(id, op, ct);
        return Success(res);
    }

    // ==========================================
    // Insurance Estimate Engine
    // ==========================================
    [HttpPost("estimate")]
    public async Task<ActionResult<ApiResponse<InsuranceEstimateResultDto>>> CalculateEstimate([FromBody] InsuranceEstimateRequestDto req, CancellationToken ct)
    {
        var estimate = await _service.CalculateInsuranceEstimateAsync(req, ct);
        return Success(estimate);
    }

    // ==========================================
    // Preauthorization Requests
    // ==========================================
    [HttpGet("preauthorizations")]
    public async Task<ActionResult<ApiResponse<List<PreauthorizationRequestDto>>>> GetPreauthorizations(
        [FromQuery] string? patientId,
        [FromQuery] string? status,
        CancellationToken ct)
    {
        var list = await _service.GetPreauthorizationsAsync(patientId, status, ct);
        return Success(list);
    }

    [HttpGet("preauthorizations/{id}")]
    public async Task<ActionResult<ApiResponse<PreauthorizationRequestDto>>> GetPreauthorizationById(string id, CancellationToken ct)
    {
        var preauth = await _service.GetPreauthorizationByIdAsync(id, ct);
        if (preauth == null) return NotFoundResponse<PreauthorizationRequestDto>($"Preauthorization '{id}' not found.");
        return Success(preauth);
    }

    [HttpPost("preauthorizations")]
    public async Task<ActionResult<ApiResponse<PreauthorizationRequestDto>>> CreatePreauthorization([FromBody] PreauthorizationRequestDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var created = await _service.CreatePreauthorizationAsync(dto, op, ct);
        return CreatedResponse(created);
    }

    [HttpPost("preauthorizations/{id}/submit")]
    public async Task<ActionResult<ApiResponse<PreauthorizationRequestDto>>> SubmitPreauthorization(string id, CancellationToken ct)
    {
        var op = GetOperatorName();
        var submitted = await _service.SubmitPreauthorizationAsync(id, op, ct);
        if (submitted == null) return NotFoundResponse<PreauthorizationRequestDto>($"Preauthorization '{id}' not found.");
        return Success(submitted);
    }

    [HttpPost("preauthorizations/{id}/adjudicate")]
    public async Task<ActionResult<ApiResponse<PreauthorizationRequestDto>>> AdjudicatePreauthorization(string id, [FromBody] PreauthDecisionDto decision, CancellationToken ct)
    {
        var op = GetOperatorName();
        var adjudicated = await _service.AdjudicatePreauthorizationAsync(id, decision, op, ct);
        if (adjudicated == null) return NotFoundResponse<PreauthorizationRequestDto>($"Preauthorization '{id}' not found.");
        return Success(adjudicated);
    }

    // ==========================================
    // Dental Claims
    // ==========================================
    [HttpGet("claims")]
    public async Task<ActionResult<ApiResponse<List<DentalClaimDto>>>> GetClaims(
        [FromQuery] string? patientId,
        [FromQuery] string? status,
        [FromQuery] string? reconciliationStatus,
        CancellationToken ct)
    {
        var list = await _service.GetDentalClaimsAsync(patientId, status, reconciliationStatus, ct);
        return Success(list);
    }

    [HttpGet("claims/{id}")]
    public async Task<ActionResult<ApiResponse<DentalClaimDto>>> GetClaimById(string id, CancellationToken ct)
    {
        var claim = await _service.GetDentalClaimByIdAsync(id, ct);
        if (claim == null) return NotFoundResponse<DentalClaimDto>($"Dental claim '{id}' not found.");
        return Success(claim);
    }

    [HttpPost("claims")]
    public async Task<ActionResult<ApiResponse<DentalClaimDto>>> CreateClaim([FromBody] DentalClaimDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var created = await _service.CreateDentalClaimAsync(dto, op, ct);
        return CreatedResponse(created);
    }

    [HttpPost("claims/{id}/submit")]
    public async Task<ActionResult<ApiResponse<DentalClaimDto>>> SubmitClaim(string id, CancellationToken ct)
    {
        var op = GetOperatorName();
        var submitted = await _service.SubmitDentalClaimAsync(id, op, ct);
        if (submitted == null) return NotFoundResponse<DentalClaimDto>($"Dental claim '{id}' not found.");
        return Success(submitted);
    }

    [HttpPost("claims/adjudicate")]
    public async Task<ActionResult<ApiResponse<DentalClaimDto>>> AdjudicateClaim([FromBody] AdjudicateClaimDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var adjudicated = await _service.AdjudicateDentalClaimAsync(req, op, ct);
        if (adjudicated == null) return NotFoundResponse<DentalClaimDto>($"Dental claim '{req.ClaimId}' not found.");
        return Success(adjudicated);
    }

    [HttpPost("claims/resubmit")]
    public async Task<ActionResult<ApiResponse<DentalClaimDto>>> ResubmitClaim([FromBody] ResubmitClaimDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var resubmitted = await _service.ResubmitDentalClaimAsync(req, op, ct);
        if (resubmitted == null) return NotFoundResponse<DentalClaimDto>($"Dental claim '{req.ClaimId}' not found.");
        return Success(resubmitted);
    }

    [HttpPost("claims/reconcile")]
    public async Task<ActionResult<ApiResponse<DentalClaimDto>>> ReconcileClaim([FromBody] ReconcileClaimPaymentDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var reconciled = await _service.ReconcileClaimPaymentAsync(req, op, ct);
        if (reconciled == null) return NotFoundResponse<DentalClaimDto>($"Dental claim '{req.ClaimId}' not found.");
        return Success(reconciled);
    }

    [HttpGet("claims/{id}/export")]
    public async Task<ActionResult<ApiResponse<FormattedClaimPayload>>> ExportClaim(string id, CancellationToken ct)
    {
        var payload = await _service.ExportClaimPayloadAsync(id, ct);
        if (payload == null) return NotFoundResponse<FormattedClaimPayload>($"Dental claim '{id}' not found.");
        return Success(payload);
    }
}
