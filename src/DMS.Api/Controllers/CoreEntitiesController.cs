using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/v1/core")]
public class CoreEntitiesController : ApiControllerBase
{
    private readonly IDentalClinicService _clinicService;

    public CoreEntitiesController(IDentalClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    [HttpGet("schema-audit")]
    public async Task<ActionResult<ApiResponse<SchemaAuditReportDto>>> GetSchemaAudit(CancellationToken ct = default)
    {
        var result = await _clinicService.GetSchemaAuditReportAsync(ct);
        return Success(result, "Complete normalized entity and table schema audit retrieved successfully.");
    }

    [HttpGet("roles")]
    public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetRoles(CancellationToken ct = default)
    {
        var result = await _clinicService.GetCoreRolesAsync(ct);
        return Success(result, "Core system roles retrieved successfully.");
    }

    [HttpGet("permissions")]
    public async Task<ActionResult<ApiResponse<List<PermissionDto>>>> GetPermissions(CancellationToken ct = default)
    {
        var result = await _clinicService.GetCorePermissionsAsync(ct);
        return Success(result, "Core system permissions retrieved successfully.");
    }

    [HttpGet("suppliers")]
    public async Task<ActionResult<ApiResponse<List<SupplierDto>>>> GetSuppliers(CancellationToken ct = default)
    {
        var result = await _clinicService.GetSuppliersAsync(ct);
        return Success(result, "Dental suppliers retrieved successfully.");
    }

    [HttpGet("tenant")]
    public async Task<ActionResult<ApiResponse<TenantDto>>> GetTenant(CancellationToken ct = default)
    {
        var result = await _clinicService.GetTenantInfoAsync(ct);
        if (result == null) return NotFoundResponse<TenantDto>("Tenant not found");
        return Success(result, "Tenant organization retrieved successfully.");
    }

    [HttpGet("clinic")]
    public async Task<ActionResult<ApiResponse<ClinicDto>>> GetClinic(CancellationToken ct = default)
    {
        var result = await _clinicService.GetClinicInfoAsync(ct);
        if (result == null) return NotFoundResponse<ClinicDto>("Clinic profile not found");
        return Success(result, "Clinic institution profile retrieved successfully.");
    }
}
