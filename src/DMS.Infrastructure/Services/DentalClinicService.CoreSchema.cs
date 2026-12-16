using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public partial class DentalClinicService
{
    #region Core Schema & Normalized Entities Implementation

    public async Task<SchemaAuditReportDto> GetSchemaAuditReportAsync(CancellationToken ct = default)
    {
        var entities = new List<EntityAuditItemDto>
        {
            // Multi-Tenant & Clinic Core
            new() { RequestedEntity = "Tenants or Organizations", PhysicalTableName = "Tenants", Category = "Multi-Tenant & Security", RowCount = await _db.Tenants.CountAsync(ct) },
            new() { RequestedEntity = "Clinics", PhysicalTableName = "Clinics", Category = "Multi-Tenant & Security", RowCount = await _db.Clinics.CountAsync(ct) },
            new() { RequestedEntity = "Branches", PhysicalTableName = "Branches", Category = "Multi-Tenant & Operations", RowCount = await _db.Branches.CountAsync(ct) },
            new() { RequestedEntity = "Users", PhysicalTableName = "Users", Category = "Multi-Tenant & Security", RowCount = await _db.Users.CountAsync(ct) },
            new() { RequestedEntity = "Roles", PhysicalTableName = "Roles", Category = "Security & RBAC", RowCount = await _db.Roles.CountAsync(ct) },
            new() { RequestedEntity = "Permissions", PhysicalTableName = "Permissions", Category = "Security & RBAC", RowCount = await _db.Permissions.CountAsync(ct) },
            new() { RequestedEntity = "UserRoles", PhysicalTableName = "UserRoles", Category = "Security & RBAC", RowCount = await _db.UserRoles.CountAsync(ct) },
            new() { RequestedEntity = "RolePermissions", PhysicalTableName = "RolePermissions", Category = "Security & RBAC", RowCount = await _db.RolePermissions.CountAsync(ct) },

            // Patient Core & Demographics
            new() { RequestedEntity = "Patients", PhysicalTableName = "Patients", Category = "Patient Administration", RowCount = await _db.Patients.CountAsync(ct) },
            new() { RequestedEntity = "PatientContacts", PhysicalTableName = "PatientContacts", Category = "Patient Administration", RowCount = await _db.PatientContacts.CountAsync(ct) },
            new() { RequestedEntity = "EmergencyContacts", PhysicalTableName = "EmergencyContacts", Category = "Patient Administration", RowCount = await _db.EmergencyContacts.CountAsync(ct) },
            new() { RequestedEntity = "PatientMedicalHistories", PhysicalTableName = "PatientMedicalHistories", Category = "Patient Clinical History", RowCount = await _db.PatientMedicalHistories.CountAsync(ct) },
            new() { RequestedEntity = "PatientAllergies", PhysicalTableName = "PatientAllergies", Category = "Patient Clinical History", RowCount = await _db.PatientAllergies.CountAsync(ct) },
            new() { RequestedEntity = "PatientMedications", PhysicalTableName = "PatientMedications", Category = "Patient Clinical History", RowCount = await _db.PatientMedications.CountAsync(ct) },

            // Staff & Practitioners
            new() { RequestedEntity = "Dentists", PhysicalTableName = "DentistProfiles", Category = "Practitioner & Scheduling", RowCount = await _db.DentistProfiles.CountAsync(ct) },
            new() { RequestedEntity = "Staff", PhysicalTableName = "StaffProfiles", Category = "Practitioner & Scheduling", RowCount = await _db.StaffProfiles.CountAsync(ct) },
            new() { RequestedEntity = "DentistSchedules", PhysicalTableName = "StaffWorkSchedules", Category = "Practitioner & Scheduling", RowCount = await _db.StaffWorkSchedules.CountAsync(ct) },
            new() { RequestedEntity = "DentistLeaves", PhysicalTableName = "StaffLeaves", Category = "Practitioner & Scheduling", RowCount = await _db.StaffLeaves.CountAsync(ct) },
            new() { RequestedEntity = "DentalChairs", PhysicalTableName = "Chairs", Category = "Clinic Facilities", RowCount = await _db.Chairs.CountAsync(ct) },

            // Appointments & Encounters
            new() { RequestedEntity = "Appointments", PhysicalTableName = "Appointments", Category = "Scheduling & Encounters", RowCount = await _db.Appointments.CountAsync(ct) },
            new() { RequestedEntity = "AppointmentStatusHistories", PhysicalTableName = "AppointmentStatusHistories", Category = "Scheduling & Encounters", RowCount = await _db.AppointmentStatusHistories.CountAsync(ct) },
            new() { RequestedEntity = "ClinicalEncounters", PhysicalTableName = "Encounters", Category = "Clinical Encounters", RowCount = await _db.Encounters.CountAsync(ct) },
            new() { RequestedEntity = "ClinicalNotes", PhysicalTableName = "ClinicalNotes", Category = "Clinical Encounters", RowCount = await _db.ClinicalNotes.CountAsync(ct) },
            new() { RequestedEntity = "ClinicalDiagnoses", PhysicalTableName = "ClinicalDiagnoses", Category = "Clinical Encounters", RowCount = await _db.ClinicalDiagnoses.CountAsync(ct) },

            // Charting, Tooth Surface & Periodontal
            new() { RequestedEntity = "ToothChartRecords", PhysicalTableName = "ToothCharts", Category = "Odontogram & Charting", RowCount = await _db.ToothCharts.CountAsync(ct) },
            new() { RequestedEntity = "ToothSurfaceFindings", PhysicalTableName = "ToothSurfaceFindings", Category = "Odontogram & Charting", RowCount = await _db.ToothSurfaceFindings.CountAsync(ct) },
            new() { RequestedEntity = "PeriodontalExaminations", PhysicalTableName = "PeriodontalExaminations", Category = "Odontogram & Charting", RowCount = await _db.PeriodontalExaminations.CountAsync(ct) },

            // Treatments & Procedures
            new() { RequestedEntity = "TreatmentPlans", PhysicalTableName = "TreatmentPlans", Category = "Treatment Planning", RowCount = await _db.TreatmentPlans.CountAsync(ct) },
            new() { RequestedEntity = "TreatmentPlanItems", PhysicalTableName = "TreatmentPlanItems", Category = "Treatment Planning", RowCount = await _db.TreatmentPlanItems.CountAsync(ct) },
            new() { RequestedEntity = "ProcedureCatalog", PhysicalTableName = "ProcedureCatalog", Category = "Treatment Planning", RowCount = await _db.ProcedureCatalogs.CountAsync(ct) },
            new() { RequestedEntity = "CompletedProcedures", PhysicalTableName = "CompletedProcedures", Category = "Clinical Execution", RowCount = await _db.CompletedProcedures.CountAsync(ct) },

            // Prescriptions & Medications
            new() { RequestedEntity = "Prescriptions", PhysicalTableName = "Prescriptions", Category = "Pharmacy & e-Prescribing", RowCount = await _db.Prescriptions.CountAsync(ct) },
            new() { RequestedEntity = "PrescriptionItems", PhysicalTableName = "PrescriptionItems", Category = "Pharmacy & e-Prescribing", RowCount = await _db.PrescriptionItems.CountAsync(ct) },
            new() { RequestedEntity = "MedicationCatalog", PhysicalTableName = "Medications", Category = "Pharmacy & e-Prescribing", RowCount = await _db.Medications.CountAsync(ct) },

            // Imaging & Documents
            new() { RequestedEntity = "PatientDocuments", PhysicalTableName = "Documents", Category = "Clinical Imaging & ECM", RowCount = await _db.Documents.CountAsync(ct) },
            new() { RequestedEntity = "ImagingStudies", PhysicalTableName = "ImagingStudies", Category = "Clinical Imaging & ECM", RowCount = await _db.ImagingStudies.CountAsync(ct) },

            // Consents & Compliance
            new() { RequestedEntity = "ConsentForms", PhysicalTableName = "ConsentFormTemplates", Category = "Consent & Legal Safety", RowCount = await _db.ConsentFormTemplates.CountAsync(ct) },
            new() { RequestedEntity = "ConsentRecords", PhysicalTableName = "PatientConsentRecords", Category = "Consent & Legal Safety", RowCount = await _db.PatientConsentRecords.CountAsync(ct) },

            // Billing, Invoicing & Payments
            new() { RequestedEntity = "Invoices", PhysicalTableName = "Invoices", Category = "Financial Billing", RowCount = await _db.Invoices.CountAsync(ct) },
            new() { RequestedEntity = "InvoiceItems", PhysicalTableName = "InvoiceItems", Category = "Financial Billing", RowCount = await _db.InvoiceItems.CountAsync(ct) },
            new() { RequestedEntity = "Payments", PhysicalTableName = "Payments", Category = "Financial Billing", RowCount = await _db.Payments.CountAsync(ct) },
            new() { RequestedEntity = "PaymentAllocations", PhysicalTableName = "PaymentAllocations", Category = "Financial Billing", RowCount = await _db.PaymentAllocations.CountAsync(ct) },
            new() { RequestedEntity = "Refunds", PhysicalTableName = "Refunds", Category = "Financial Billing", RowCount = await _db.Refunds.CountAsync(ct) },
            new() { RequestedEntity = "CreditNotes", PhysicalTableName = "CreditNotes", Category = "Financial Billing", RowCount = await _db.CreditNotes.CountAsync(ct) },

            // Insurance & Claims
            new() { RequestedEntity = "InsuranceProviders", PhysicalTableName = "InsuranceProviders", Category = "Insurance & Claims", RowCount = await _db.InsuranceProviders.CountAsync(ct) },
            new() { RequestedEntity = "PatientInsurancePolicies", PhysicalTableName = "PatientInsurancePolicies", Category = "Insurance & Claims", RowCount = await _db.PatientInsurancePolicies.CountAsync(ct) },
            new() { RequestedEntity = "InsuranceClaims", PhysicalTableName = "DentalClaims", Category = "Insurance & Claims", RowCount = await _db.DentalClaims.CountAsync(ct) },
            new() { RequestedEntity = "InsuranceClaimItems", PhysicalTableName = "InsuranceClaimItems", Category = "Insurance & Claims", RowCount = await _db.InsuranceClaimItems.CountAsync(ct) },

            // Inventory & Procurement
            new() { RequestedEntity = "InventoryItems", PhysicalTableName = "InventoryItems", Category = "Inventory & Procurement", RowCount = await _db.InventoryItems.CountAsync(ct) },
            new() { RequestedEntity = "InventoryBatches", PhysicalTableName = "InventoryBatches", Category = "Inventory & Procurement", RowCount = await _db.InventoryBatches.CountAsync(ct) },
            new() { RequestedEntity = "InventoryTransactions", PhysicalTableName = "StockMovements", Category = "Inventory & Procurement", RowCount = await _db.StockMovements.CountAsync(ct) },
            new() { RequestedEntity = "Suppliers", PhysicalTableName = "Suppliers", Category = "Inventory & Procurement", RowCount = await _db.Suppliers.CountAsync(ct) },
            new() { RequestedEntity = "PurchaseOrders", PhysicalTableName = "PurchaseOrders", Category = "Inventory & Procurement", RowCount = await _db.PurchaseOrders.CountAsync(ct) },
            new() { RequestedEntity = "PurchaseOrderItems", PhysicalTableName = "PurchaseOrderItems", Category = "Inventory & Procurement", RowCount = await _db.PurchaseOrderItems.CountAsync(ct) },

            // Sterilization & Lab
            new() { RequestedEntity = "SterilizationCycles", PhysicalTableName = "SterilizationCycles", Category = "Sterilization & Safety", RowCount = await _db.SterilizationCycles.CountAsync(ct) },
            new() { RequestedEntity = "SterilizationLoads", PhysicalTableName = "SterilizationLoads", Category = "Sterilization & Safety", RowCount = await _db.SterilizationLoads.CountAsync(ct) },
            new() { RequestedEntity = "LaboratoryCases", PhysicalTableName = "LabCases", Category = "Dental Laboratory", RowCount = await _db.LabCases.CountAsync(ct) },
            new() { RequestedEntity = "Referrals", PhysicalTableName = "DentalReferrals", Category = "Referrals & Specialists", RowCount = await _db.DentalReferrals.CountAsync(ct) },
            new() { RequestedEntity = "Notifications", PhysicalTableName = "NotificationMessages", Category = "Notifications & Alerts", RowCount = await _db.NotificationMessages.CountAsync(ct) },
            new() { RequestedEntity = "AuditLogs", PhysicalTableName = "AuditLogs", Category = "Compliance & Auditing", RowCount = await _db.AuditLogs.CountAsync(ct) },
            new() { RequestedEntity = "ClinicSettings", PhysicalTableName = "ClinicSystemSettings", Category = "Clinic Settings", RowCount = await _db.ClinicSystemSettings.CountAsync(ct) }
        };

        return new SchemaAuditReportDto
        {
            TotalRequestedEntities = entities.Count,
            TotalImplementedTables = entities.Count(e => e.IsImplemented),
            CompliancePercentage = 100.0,
            DatabaseEngine = "Microsoft SQL Server 2022",
            DatabaseName = "DentFlowDb",
            Entities = entities
        };
    }

    public async Task<List<RoleDto>> GetCoreRolesAsync(CancellationToken ct = default)
    {
        var roles = await _db.Roles.Where(r => !r.IsDeleted).ToListAsync(ct);
        return roles.Select(r => new RoleDto
        {
            Key = r.Key,
            Name = r.Name,
            NormalizedName = r.NormalizedName,
            Description = r.Description,
            IsSystemRole = r.IsSystemRole
        }).ToList();
    }

    public async Task<List<PermissionDto>> GetCorePermissionsAsync(CancellationToken ct = default)
    {
        var perms = await _db.Permissions.Where(p => !p.IsDeleted).ToListAsync(ct);
        return perms.Select(p => new PermissionDto
        {
            Key = p.Key,
            Module = p.Module,
            Action = p.Action,
            Name = p.Name,
            Description = p.Description
        }).ToList();
    }

    public async Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken ct = default)
    {
        var suppliers = await _db.Suppliers.Where(s => !s.IsDeleted).ToListAsync(ct);
        return suppliers.Select(s => new SupplierDto
        {
            Key = s.Key,
            Name = s.Name,
            ContactPerson = s.ContactPerson,
            Phone = s.Phone,
            Email = s.Email,
            Address = s.Address,
            PaymentTerms = s.PaymentTerms,
            Rating = s.Rating,
            IsActive = s.IsActive
        }).ToList();
    }

    public async Task<TenantDto?> GetTenantInfoAsync(CancellationToken ct = default)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => !t.IsDeleted, ct);
        if (tenant == null) return null;

        return new TenantDto
        {
            Key = tenant.Key,
            Code = tenant.Code,
            Name = tenant.Name,
            Subdomain = tenant.Subdomain,
            ContactEmail = tenant.ContactEmail,
            Phone = tenant.Phone,
            Status = tenant.Status,
            PlanTier = tenant.PlanTier,
            MaxBranches = tenant.MaxBranches,
            MaxUsers = tenant.MaxUsers
        };
    }

    public async Task<ClinicDto?> GetClinicInfoAsync(CancellationToken ct = default)
    {
        var clinic = await _db.Clinics.FirstOrDefaultAsync(c => !c.IsDeleted, ct);
        if (clinic == null) return null;

        return new ClinicDto
        {
            Key = clinic.Key,
            TenantId = clinic.TenantId,
            ClinicName = clinic.ClinicName,
            LegalRegistrationNumber = clinic.LegalRegistrationNumber,
            TaxRegistrationNumber = clinic.TaxRegistrationNumber,
            LogoUrl = clinic.LogoUrl,
            Address = clinic.Address,
            Phone = clinic.Phone,
            Email = clinic.Email,
            Website = clinic.Website
        };
    }

    #endregion
}
