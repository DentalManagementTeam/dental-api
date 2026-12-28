using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class BranchesController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public BranchesController(IDentalClinicService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<BranchDto>>>> GetBranches(CancellationToken ct)
    {
        var result = await _service.GetBranchesAsync(ct);
        return Success(result);
    }

    [HttpGet("consolidated-performance")]
    public async Task<ActionResult<ApiResponse<ConsolidatedBranchPerformanceDto>>> GetConsolidatedPerformance(CancellationToken ct)
    {
        var result = await _service.GetConsolidatedBranchPerformanceAsync(ct);
        return Success(result);
    }

    [HttpGet("pricing-rules")]
    public async Task<ActionResult<ApiResponse<List<BranchPricingRuleDto>>>> GetAllPricingRules(
        [FromQuery] string? branchId,
        [FromQuery] string? procedureCode,
        CancellationToken ct)
    {
        var result = await _service.GetBranchPricingRulesAsync(branchId, procedureCode, ct);
        return Success(result);
    }

    [HttpPost("pricing-rules")]
    public async Task<ActionResult<ApiResponse<BranchPricingRuleDto>>> SavePricingRule(
        [FromBody] SaveBranchPricingRuleDto dto,
        [FromHeader(Name = "X-User-Name")] string? operatorName,
        CancellationToken ct)
    {
        var result = await _service.SaveBranchPricingRuleAsync(dto, operatorName ?? "Clinic Admin", ct);
        return Success(result);
    }

    [HttpDelete("pricing-rules/{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeletePricingRule(
        string id,
        [FromHeader(Name = "X-User-Name")] string? operatorName,
        CancellationToken ct)
    {
        var result = await _service.DeleteBranchPricingRuleAsync(id, operatorName ?? "Clinic Admin", ct);
        return Success(result);
    }

    [HttpGet("stock-transfers")]
    public async Task<ActionResult<ApiResponse<List<StockTransferDto>>>> GetStockTransfers(
        [FromQuery] string? sourceBranchId,
        [FromQuery] string? destinationBranchId,
        [FromQuery] string? status,
        CancellationToken ct)
    {
        var result = await _service.GetStockTransfersAsync(sourceBranchId, destinationBranchId, status, ct);
        return Success(result);
    }

    [HttpGet("stock-transfers/{id}")]
    public async Task<ActionResult<ApiResponse<StockTransferDto>>> GetStockTransferById(
        string id,
        CancellationToken ct)
    {
        var result = await _service.GetStockTransferByIdAsync(id, ct);
        if (result == null) return NotFound(ApiResponse<StockTransferDto>.Fail("Stock transfer not found"));
        return Success(result);
    }

    [HttpPost("stock-transfers")]
    public async Task<ActionResult<ApiResponse<StockTransferDto>>> CreateStockTransfer(
        [FromBody] CreateStockTransferRequestDto req,
        [FromHeader(Name = "X-User-Name")] string? operatorName,
        CancellationToken ct)
    {
        var result = await _service.CreateStockTransferAsync(req, operatorName ?? "Inventory Officer", ct);
        return Success(result);
    }

    [HttpPatch("stock-transfers/{id}/status")]
    public async Task<ActionResult<ApiResponse<StockTransferDto>>> UpdateStockTransferStatus(
        string id,
        [FromBody] UpdateStockTransferStatusDto req,
        [FromHeader(Name = "X-User-Name")] string? operatorName,
        CancellationToken ct)
    {
        var result = await _service.UpdateStockTransferStatusAsync(id, req, operatorName ?? "Inventory Officer", ct);
        if (result == null) return NotFound(ApiResponse<StockTransferDto>.Fail("Stock transfer not found"));
        return Success(result);
    }

    [HttpGet("cross-branch-logs")]
    public async Task<ActionResult<ApiResponse<List<CrossBranchAccessLogDto>>>> GetCrossBranchLogs(
        [FromQuery] string? patientId,
        [FromQuery] string? accessingBranchId,
        CancellationToken ct)
    {
        var result = await _service.GetCrossBranchAccessLogsAsync(patientId, accessingBranchId, ct);
        return Success(result);
    }

    [HttpPost("cross-branch-logs")]
    public async Task<ActionResult<ApiResponse<CrossBranchAccessLogDto>>> LogCrossBranchAccess(
        [FromBody] LogCrossBranchAccessRequestDto req,
        CancellationToken ct)
    {
        var result = await _service.LogCrossBranchAccessAsync(
            req,
            GetAuthenticatedUserKey(),
            GetOperatorName(),
            GetAuthenticatedRole(),
            ct
        );
        return Success(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<BranchDto>>> GetBranchById(string id, CancellationToken ct)
    {
        var result = await _service.GetBranchByIdAsync(id, ct);
        if (result == null) return NotFound(ApiResponse<BranchDto>.Fail("Branch not found"));
        return Success(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BranchDto>>> SaveBranch(
        [FromBody] CreateOrUpdateBranchDto dto,
        [FromHeader(Name = "X-User-Name")] string? operatorName,
        CancellationToken ct)
    {
        var result = await _service.SaveBranchAsync(dto, operatorName ?? "Clinic Admin", ct);
        return Success(result);
    }

    [HttpPatch("{id}/settings")]
    public async Task<ActionResult<ApiResponse<BranchDto>>> UpdateBranchSettings(
        string id,
        [FromBody] BranchSettingsDto settings,
        [FromHeader(Name = "X-User-Name")] string? operatorName,
        CancellationToken ct)
    {
        var result = await _service.UpdateBranchSettingsAsync(id, settings, operatorName ?? "Clinic Admin", ct);
        if (result == null) return NotFound(ApiResponse<BranchDto>.Fail("Branch not found"));
        return Success(result);
    }

    [HttpGet("{id}/pricing-rules")]
    public async Task<ActionResult<ApiResponse<List<BranchPricingRuleDto>>>> GetBranchPricingRules(
        string id,
        [FromQuery] string? procedureCode,
        CancellationToken ct)
    {
        var result = await _service.GetBranchPricingRulesAsync(id, procedureCode, ct);
        return Success(result);
    }

    [HttpGet("{id}/resolve-price")]
    public async Task<ActionResult<ApiResponse<ResolvedProcedurePriceDto>>> ResolveProcedurePrice(
        string id,
        [FromQuery] string procedureCode,
        [FromQuery] decimal defaultBasePrice = 0,
        CancellationToken ct = default)
    {
        var result = await _service.ResolveProcedurePriceAsync(id, procedureCode, defaultBasePrice, ct);
        return Success(result);
    }
}

[Route("api/v1/[controller]")]
public class ChairsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public ChairsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DentalChairDto>>>> GetChairs([FromQuery] string? branchId, CancellationToken ct)
    {
        var result = await _service.GetChairsAsync(branchId, ct);
        return Success(result);
    }
}
