namespace DMS.Application.Features.UserAccess;

/// <summary>
/// The modules, screens, and screen permissions a user policy can grant. Screen names are the
/// dms_app route ids, so a granted permission reads "patients.View". Keep this in step with the
/// sidebar in dms_app Sidebar.tsx when a screen is added or removed.
/// </summary>
public static class AccessCatalog
{
    public static readonly string[] FullAccess = ["View", "Add", "Edit", "Delete"];
    public static readonly string[] ViewOnly = ["View"];

    public static readonly IReadOnlyList<CatalogModule> Modules =
    [
        new("care", "Care delivery",
        [
            Screen("dashboard", "Dashboard", ViewOnly),
            Screen("patients", "Patients"),
            Screen("appointments", "Appointments"),
            Screen("practice", "Practice board", ["View", "Edit"]),
            Screen("queue", "Patient Queue", ["View", "Edit"]),
        ]),
        new("clinical", "Clinical",
        [
            Screen("charting", "Treatments & Charts"),
            Screen("ehr", "EHR"),
            Screen("encounters", "Encounters & Visits"),
            Screen("imaging", "Imaging & X-Rays"),
            Screen("edocs", "E-Docs Uploading"),
            Screen("edocs-unindex", "E-Docs Unindexing"),
            Screen("edocs-patient", "Patient E-docs View"),
            Screen("prescriptions", "Prescriptions & e-Rx"),
            Screen("lab-cases", "Dental Lab Orders"),
            Screen("sterilization", "Sterilization & Sets"),
            Screen("referrals", "Dental Referrals"),
            Screen("recalls", "Recalls & Follow-ups"),
        ]),
        new("administration", "Administration",
        [
            Screen("billing", "Billing & Invoicing"),
            Screen("inventory", "Inventory"),
            Screen("compliance", "Consent & Compliance"),
            Screen("ai", "Clinical AI Assistant", ViewOnly),
            Screen("reports", "Reports", ViewOnly),
            Screen("audit", "Audit & Record Integrity", ViewOnly),
        ]),
        new("hr", "Human Resources",
        [
            Screen("hr/dashboard", "HR dashboard", ViewOnly),
            Screen("hr/employees", "Employees"),
            Screen("hr/departments", "Departments"),
            Screen("hr/roster", "Shifts & roster"),
            Screen("hr/attendance", "Attendance"),
            Screen("hr/leave", "Leave"),
            Screen("hr/expiry", "Expiry & documents"),
            Screen("hr/payroll", "Reports & payroll"),
        ]),
        new("control", "Control Center",
        [
            Group("cc-masters", "Masters",
            [
                Screen("insurance", "Insurances"),
                Screen("staff", "Dentists"),
                Screen("chart-setup", "Templates"),
            ]),
            Group("cc-data", "Data",
            [
                Screen("control/macro-fields", "Macro Fields"),
                Screen("control/macro-groups", "Macro Groups"),
                Screen("control/macro-field-groups", "Macro Field Groups"),
                Screen("control/macros", "Macros"),
                Screen("group-types", "Group Types"),
                Screen("group-data", "Group Data"),
            ]),
            Group("cc-codes", "Codes",
            [
                Screen("document-tabs", "Tab Master"),
                Screen("document-titles", "Document Titles"),
                Screen("icd10", "ICD-10"),
                Screen("aftercare-instructions", "Aftercare Instructions"),
                Screen("special-instructions", "Special Instructions"),
            ]),
            Group("cc-setup", "Setup",
            [
                Screen("branches", "Location Setup"),
                Screen("settings", "Clinic Setup"),
            ]),
            Group("cc-users", "User Management",
            [
                Screen("user-profiles", "User Profiles"),
                Screen("user-groups", "User Groups"),
                Screen("user-policies", "User Policies"),
            ]),
            Group("cc-utility", "Utility",
            [
                Screen("notifications", "Communications"),
            ]),
        ]),
    ];

    /// <summary>The old flat policy screen keys and the catalog screens each one now covers.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> LegacyScreenKeys = new Dictionary<string, string[]>
    {
        ["patients"] = ["patients"],
        ["appointments"] = ["appointments"],
        ["charting"] = ["charting"],
        ["billing"] = ["billing"],
        ["inventory"] = ["inventory"],
        ["administration"] = Modules.Single(x => x.Name == "control").Screens.SelectMany(Leaves).Select(x => x.Name).ToArray(),
    };

    public static IEnumerable<CatalogScreen> Leaves(CatalogScreen screen)
        => screen.Children.Count == 0 ? [screen] : screen.Children.SelectMany(Leaves);

    private static CatalogScreen Screen(string name, string displayName, string[]? permissions = null)
        => new(name, displayName, permissions ?? FullAccess, []);

    private static CatalogScreen Group(string name, string displayName, IReadOnlyList<CatalogScreen> children)
        => new(name, displayName, [], children);
}

public record CatalogModule(string Name, string DisplayName, IReadOnlyList<CatalogScreen> Screens);

public record CatalogScreen(string Name, string DisplayName, IReadOnlyList<string> Permissions, IReadOnlyList<CatalogScreen> Children);
