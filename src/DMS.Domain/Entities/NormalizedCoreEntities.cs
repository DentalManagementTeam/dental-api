using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

#region Tenant and Clinic Entities

[Table("Tenants")]
public class Tenant : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Code { get; set; } = "dentflow-corp";
    public string Name { get; set; } = "DentFlow Healthcare Systems";
    public string Subdomain { get; set; } = "app";
    public string ContactEmail { get; set; } = "admin@dentflow.clinic";
    public string Phone { get; set; } = "+94 11 234 5678";
    public string Status { get; set; } = "Active"; // Active | Suspended | Trial
    public string PlanTier { get; set; } = "Enterprise"; // Starter | Professional | Enterprise
    public int MaxBranches { get; set; } = 25;
    public int MaxUsers { get; set; } = 150;
    public DateTime SubscriptionExpiryDate { get; set; } = DateTime.UtcNow.AddYears(1);
}

[Table("Clinics")]
public class Clinic : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string ClinicName { get; set; } = "DentFlow Dental Care Network";
    public string LegalRegistrationNumber { get; set; } = "PHSRC/OMI/742";
    public string TaxRegistrationNumber { get; set; } = "TIN-98421039-7000";
    public string LogoUrl { get; set; } = "https://images.unsplash.com/photo-1629909613654-28e377c37b09?w=300";
    public string Address { get; set; } = "No. 45, Dharmapala Mawatha, Colombo 07, Sri Lanka";
    public string Phone { get; set; } = "+94 11 234 5678";
    public string Email { get; set; } = "info@dentflow.clinic";
    public string Website { get; set; } = "https://dentflow.clinic";
    public string DefaultCurrency { get; set; } = "LKR";
    public string DefaultTimezone { get; set; } = "Asia/Colombo";
}

#endregion

#region Security, Roles & Permissions Entities

[Table("Roles")]
public class Role : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSystemRole { get; set; } = true;
}

[Table("Permissions")]
public class Permission : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Module { get; set; } = string.Empty; // Patients, Appointments, Billing, etc.
    public string Action { get; set; } = string.Empty; // View, Create, Edit, Delete, Export, Approve
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

[Table("UserRoles")]
public class UserRole : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public string AssignedBy { get; set; } = "System";
}

[Table("RolePermissions")]
public class RolePermission : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string PermissionId { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
    public string GrantedBy { get; set; } = "System";
}

#endregion

#region Patient Demographic & Medical Sub-Entities

[Table("PatientContacts")]
public class PatientContact : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public int PatientId { get; set; }
    public string ContactType { get; set; } = "Mobile"; // Mobile | WhatsApp | HomePhone | WorkPhone | Email
    public string Value { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = true;
    public bool IsVerified { get; set; } = false;
    public string? Notes { get; set; }
}

[Table("EmergencyContacts")]
public class EmergencyContact : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public int PatientId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Relationship { get; set; } = "Spouse"; // Spouse | Parent | Guardian | Sibling | Child | Other
    public string Phone { get; set; } = string.Empty;
    public string? AltPhone { get; set; }
    public string? Email { get; set; }
    public bool IsPrimary { get; set; } = true;
}

[Table("PatientMedicalHistories")]
public class PatientMedicalHistory : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public int PatientId { get; set; }
    public string ConditionName { get; set; } = string.Empty;
    public string Category { get; set; } = "Cardiovascular"; // Cardiovascular | Endocrine | Respiratory | etc.
    public string? DiagnosedDate { get; set; }
    public string Status { get; set; } = "Active"; // Active | Managed | In Remission | Resolved
    public string Severity { get; set; } = "High"; // Low | Medium | High | Critical
    public string? ClinicalNotes { get; set; }
}

[Table("PatientAllergies")]
public class PatientAllergy : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public int PatientId { get; set; }
    public string Allergen { get; set; } = string.Empty; // e.g. Penicillin, Latex, Local Anesthetics
    public string Category { get; set; } = "Drug"; // Drug | Material | Food | Environmental
    public string ReactionType { get; set; } = "Anaphylaxis"; // Anaphylaxis | Rash | Swelling | Urticaria
    public string Severity { get; set; } = "Critical"; // Mild | Moderate | Severe | Critical
    public string? DiagnosedDate { get; set; }
    public string? Notes { get; set; }
}

[Table("PatientMedications")]
public class PatientMedication : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public int PatientId { get; set; }
    public string MedicationName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty; // e.g. 500mg, 10mg
    public string Frequency { get; set; } = string.Empty; // e.g. OD, BD, TDS, PRN
    public string? PrescribingDoctor { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ClinicalInstructions { get; set; }
}

#endregion

#region Clinical, Encounter & Odontogram Sub-Entities

[Table("AppointmentStatusHistories")]
public class AppointmentStatusHistory : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string AppointmentId { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public string ChangedBy { get; set; } = "System";
    public string? Reason { get; set; }
}

[Table("ClinicalNotes")]
public class ClinicalNote : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string EncounterId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string NoteType { get; set; } = "SOAP"; // SOAP | Surgical | Post-Op | Hygiene | Referral
    public string Subjective { get; set; } = string.Empty;
    public string Objective { get; set; } = string.Empty;
    public string Assessment { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public DateTime NoteDateTime { get; set; } = DateTime.UtcNow;
    public bool IsSigned { get; set; } = true;
}

[Table("ClinicalDiagnoses")]
public class ClinicalDiagnosis : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string EncounterId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string Icd10Code { get; set; } = string.Empty; // e.g. K02.1, K04.0
    public string DiagnosisName { get; set; } = string.Empty;
    public string Category { get; set; } = "Caries";
    public int? ToothNumber { get; set; }
    public string RiskLevel { get; set; } = "Medium";
    public DateTime DiagnosedAt { get; set; } = DateTime.UtcNow;
}

[Table("ToothSurfaceFindings")]
public class ToothSurfaceFinding : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ToothChartId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public int ToothNumber { get; set; }
    public string Surface { get; set; } = "O"; // M, D, O, B, L, Cervical, Root
    public string Condition { get; set; } = "Caries"; // Caries | Restoration | Fracture | Sealant | Erosion
    public string Severity { get; set; } = "Moderate";
    public string? FindingDate { get; set; }
    public string? Notes { get; set; }
}

[Table("PeriodontalExaminations")]
public class PeriodontalExamination : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ToothChartId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public int ToothNumber { get; set; }
    public int ProbingDepthMm { get; set; } = 3;
    public bool BleedingOnProbing { get; set; } = false;
    public int RecessionMm { get; set; } = 0;
    public int MobilityGrade { get; set; } = 0; // 0, 1, 2, 3
    public bool FurcationInvolvement { get; set; } = false;
    public DateTime ExamDate { get; set; } = DateTime.UtcNow;
}

[Table("TreatmentPlanItems")]
public class TreatmentPlanItem : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TreatmentPlanId { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public int? ToothNumber { get; set; }
    public string? ToothSurfaces { get; set; }
    public decimal Fee { get; set; }
    public decimal Discount { get; set; }
    public decimal NetFee { get; set; }
    public string Status { get; set; } = "Proposed"; // Proposed | Accepted | InProgress | Completed | Declined
    public int SequenceOrder { get; set; } = 1;
    public string? AppointmentId { get; set; }
}

[Table("ProcedureCatalog")]
public class ProcedureCatalog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Code { get; set; } = string.Empty; // e.g. D0150, D2330
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Diagnostic";
    public decimal DefaultFee { get; set; }
    public int DurationMinutes { get; set; } = 30;
    public bool IsCommon { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

[Table("CompletedProcedures")]
public class CompletedProcedure : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string EncounterId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public int? ToothNumber { get; set; }
    public string? Surfaces { get; set; }
    public decimal Fee { get; set; }
    public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
}

[Table("PrescriptionItems")]
public class PrescriptionItem : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PrescriptionId { get; set; } = string.Empty;
    public string DrugName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int Quantity { get; set; } = 15;
}

[Table("ImagingStudies")]
public class ImagingStudy : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PatientId { get; set; } = string.Empty;
    public string? EncounterId { get; set; }
    public string Modality { get; set; } = "IO"; // IO (Intraoral) | PX (Panoramic) | CT (CBCT) | DX (Digital X-Ray) | XC (Photograph)
    public DateTime StudyDate { get; set; } = DateTime.UtcNow;
    public int? ToothNumber { get; set; }
    public int ImageCount { get; set; } = 1;
    public string? DicomStudyUid { get; set; }
    public string StorageUrl { get; set; } = string.Empty;
    public string? FindingsNotes { get; set; }
    public string PerformedBy { get; set; } = "Radiology Technician";
}

#endregion

#region Financial & Billing Sub-Entities

[Table("InvoiceItems")]
public class InvoiceItem : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string InvoiceId { get; set; } = string.Empty;
    public string? ProcedureCode { get; set; }
    public string Description { get; set; } = string.Empty;
    public int? ToothNumber { get; set; }
    public string? ToothSurfaces { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Discount { get; set; } = 0;
    public decimal Tax { get; set; } = 0;
    public decimal LineTotal { get; set; }
}

[Table("PaymentAllocations")]
public class PaymentAllocation : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PaymentId { get; set; } = string.Empty;
    public string InvoiceId { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime AllocatedAt { get; set; } = DateTime.UtcNow;
}

[Table("Refunds")]
public class Refund : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string RefundNumber { get; set; } = string.Empty; // e.g. RFD-2026-0001
    public string PaymentId { get; set; } = string.Empty;
    public string? InvoiceId { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string RefundMethod { get; set; } = "Cash"; // Cash | Bank Transfer | Card Reversal
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Completed"; // Pending Approval | Approved | Completed | Rejected
}

[Table("CreditNotes")]
public class CreditNote : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string CreditNoteNumber { get; set; } = string.Empty; // e.g. CRN-2026-0001
    public string InvoiceId { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string IssuedBy { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Applied"; // Applied | Available | Cancelled
}

[Table("InsuranceClaimItems")]
public class InsuranceClaimItem : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ClaimId { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? ToothNumber { get; set; }
    public decimal BilledAmount { get; set; }
    public decimal AllowedAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal PatientResponsibility { get; set; }
    public string Status { get; set; } = "Approved"; // Pending | Approved | Rejected | Adjusted
}

#endregion

#region Inventory & Procurement Sub-Entities

[Table("InventoryBatches")]
public class InventoryBatch : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string InventoryItemId { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty; // YYYY-MM-DD
    public int QuantityOnHand { get; set; }
    public decimal UnitCost { get; set; }
    public string? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Active"; // Active | Depleted | Expired | Quarantined
}

[Table("Suppliers")]
public class Supplier : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? TaxNumber { get; set; }
    public string PaymentTerms { get; set; } = "Net 30"; // Immediate | Net 15 | Net 30 | Net 60
    public decimal Rating { get; set; } = 4.8m;
    public bool IsActive { get; set; } = true;
}

[Table("PurchaseOrderItems")]
public class PurchaseOrderItem : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PurchaseOrderId { get; set; } = string.Empty;
    public string InventoryItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int QuantityOrdered { get; set; }
    public int QuantityReceived { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
}

[Table("SterilizationLoads")]
public class SterilizationLoad : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string SterilizationCycleId { get; set; } = string.Empty;
    public string SetCode { get; set; } = string.Empty;
    public string SetName { get; set; } = string.Empty;
    public string PackagingType { get; set; } = "Pouches"; // Pouches | Cassettes | Wrapped Trays
    public int CassetteCount { get; set; } = 1;
    public string LoadStatus { get; set; } = "Passed"; // In Progress | Passed | Failed | Quarantined
}

#endregion

#region Record Integrity, Amendment & Reversal Entities

[Table("ClinicalNoteAmendments")]
public class ClinicalNoteAmendment : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string NoteId { get; set; } = string.Empty;
    public string EncounterId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string AmendingDoctorId { get; set; } = string.Empty;
    public string AmendingDoctorName { get; set; } = string.Empty;
    public string AmendingDoctorRole { get; set; } = string.Empty;
    public DateTime AmendmentTimestamp { get; set; } = DateTime.UtcNow;
    public string OriginalNoteContent { get; set; } = string.Empty;
    public string AmendedNoteContent { get; set; } = string.Empty;
    public string AmendmentReason { get; set; } = string.Empty;
    public string? SupervisedBy { get; set; }
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
    public string RecordChecksum { get; set; } = string.Empty;
}

[Table("PaymentReversals")]
public class PaymentReversal : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ReversalNumber { get; set; } = string.Empty; // e.g. REV-2026-0001
    public string OriginalPaymentId { get; set; } = string.Empty;
    public string OriginalReceiptNumber { get; set; } = string.Empty;
    public string? InvoiceId { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string ReversalMethod { get; set; } = "Cash"; // Cash | Card Refund | Bank Reversal | Credit Adjustment
    public string AuthorizedBy { get; set; } = string.Empty;
    public string ReversedBy { get; set; } = string.Empty;
    public DateTime ReversedAt { get; set; } = DateTime.UtcNow;
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
    public string RecordChecksum { get; set; } = string.Empty;
}

[Table("InvoiceVoidRecords")]
public class InvoiceVoidRecord : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string InvoiceId { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public decimal OriginalTotal { get; set; }
    public string VoidReason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public string VoidedBy { get; set; } = string.Empty;
    public DateTime VoidedAt { get; set; } = DateTime.UtcNow;
    public string? CreditNoteNumber { get; set; }
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
    public string RecordChecksum { get; set; } = string.Empty;
}

#endregion

#region Optional Controlled AI Integration Entities

[Table("AiProviderConfigurations")]
public class AiProviderConfiguration : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string? ClinicId { get; set; }
    public string Provider { get; set; } = "InternalHeuristic"; // Disabled | OpenAI | AzureOpenAI | AnthropicClaude | GoogleGemini | OllamaLocal | InternalHeuristic
    public bool IsEnabled { get; set; } = true;
    public string? ApiEndpoint { get; set; } = "https://api.openai.com/v1";
    public string ModelName { get; set; } = "gpt-4o-mini";
    public string? MaskedApiKey { get; set; } = "sk-proj-****-dentflow-secure";
    public string? ApiKeyEncrypted { get; set; }
    public int MaxTokens { get; set; } = 2048;
    public decimal Temperature { get; set; } = 0.20m;
    public bool RequireClinicianSignoff { get; set; } = true;
    public bool AnonymizeHealthData { get; set; } = true;
    public bool VerifyPatientConsent { get; set; } = true;
    public bool AllowExternalApiCalls { get; set; } = false;
    public string? AllowedFeaturesJson { get; set; } = "[\"visitSummary\",\"clinicalDraft\",\"reportSummary\",\"treatmentExplanation\",\"missingInfo\",\"adminReports\",\"recallDrafting\",\"docSearch\"]";
    public string LastHealthCheckStatus { get; set; } = "Healthy"; // Standby | Healthy | Degraded | Error
    public DateTime? LastHealthCheckAt { get; set; } = DateTime.UtcNow;
}

[Table("AiAuditRecords")]
public class AiAuditRecord : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string? BranchId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string FeatureKey { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? PromptSanitized { get; set; }
    public string AiOutputDraft { get; set; } = string.Empty;
    public bool IsDraft { get; set; } = true;
    public bool ClinicianReviewed { get; set; } = false;
    public string ClinicianAction { get; set; } = "PendingReview"; // PendingReview | ApprovedAndApplied | ModifiedAndApplied | Rejected
    public DateTime? AppliedAt { get; set; }
    public string? AppliedBy { get; set; }
    public string? TargetEntityId { get; set; }
    public bool DeidentificationApplied { get; set; } = true;
    public int PiiTokensMaskedCount { get; set; }
    public bool PatientConsentVerified { get; set; } = true;
    public int TokensPrompt { get; set; }
    public int TokensCompletion { get; set; }
    public int ExecutionDurationMs { get; set; }
    public string Status { get; set; } = "Success"; // Success | FallbackUsed | ProviderError | ConsentBlocked
    public string? ErrorMessage { get; set; }
    public string RecordChecksum { get; set; } = string.Empty;
}

[Table("ClinicDocumentationArticles")]
public class ClinicDocumentationArticle : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "ClinicalProtocols"; // InfectionControl | ClinicalProtocols | SterilizationSOP | EmergencyProtocols | BillingAndTariff | DrugFormulary
    public string Content { get; set; } = string.Empty;
    public string? Keywords { get; set; }
    public string Version { get; set; } = "v1.0";
    public bool IsApproved { get; set; } = true;
    public string ApprovedBy { get; set; } = "Chief Dental Officer";
    public DateTime ApprovedAt { get; set; } = DateTime.UtcNow;
}

#endregion


