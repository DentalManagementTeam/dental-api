using Microsoft.AspNetCore.Authorization;

namespace DMS.Api.Authorization;

/// <summary>
/// Server-side copies of the role lists in dms_app ProtectedRoute ROUTE_PERMISSIONS.
/// Keep both in step when a role gains or loses access to a section.
/// </summary>
public static class AccessPolicies
{
    public const string AccessAdministration = "AccessAdministration";
    public const string ClinicalSetup = "ClinicalSetup";
    public const string HumanResources = "HumanResources";

    private static readonly string[] AdministratorRoles =
    [
        "Super Administrator",
        "Clinic Owner",
        "Branch Administrator"
    ];

    private static readonly string[] ClinicalSetupRoles =
    [
        .. AdministratorRoles,
        "Dentist",
        "Dental Surgeon"
    ];

    private static readonly string[] HumanResourcesRoles =
    [
        .. AdministratorRoles,
        "HR Manager",
        "Accountant",
        "Auditor"
    ];

    public static void Register(AuthorizationOptions options)
    {
        options.AddPolicy(AccessAdministration, policy => policy.RequireRole(AdministratorRoles));
        options.AddPolicy(ClinicalSetup, policy => policy.RequireRole(ClinicalSetupRoles));
        options.AddPolicy(HumanResources, policy => policy.RequireRole(HumanResourcesRoles));
    }
}
