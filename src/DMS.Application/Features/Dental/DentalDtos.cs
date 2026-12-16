namespace DMS.Application.Features.Dental;

public class BranchDto
{
    public string Id { get; set; } = string.Empty;
    public string TenantId { get; set; } = "tenant-dentflow";
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string OperatingHours { get; set; } = string.Empty;
    public int ChairsCount { get; set; }
    public string? ManagerName { get; set; }
    public string? ManagerPhone { get; set; }
    public string? TaxRegistrationNumber { get; set; }
    public string Currency { get; set; } = "LKR";
    public string Timezone { get; set; } = "Asia/Colombo";
    public string Status { get; set; } = "Active";
    public string? OperatingHoursJson { get; set; }
    public string? BranchSettingsJson { get; set; }
    public List<BranchOperatingHourDto>? OperatingHoursSchedule { get; set; }
    public BranchSettingsDto? Settings { get; set; }
    public List<DentalChairDto>? Chairs { get; set; }
    public int ActiveDentistsCount { get; set; }
    public int ActiveStaffCount { get; set; }
}

public class DentalChairDto
{
    public string Id { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? LicenseNumber { get; set; }
    public string Phone { get; set; } = string.Empty;
}

public class EmergencyContactDto
{
    public string Name { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class GuardianDto
{
    public string Name { get; set; } = string.Empty;
    public string Relationship { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? Email { get; set; }
}

public class PatientDto
{
    public string Id { get; set; } = string.Empty;
    public string PatientNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string? PreferredName { get; set; }
    public string DateOfBirth { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? Nationality { get; set; }
    public string? NationalId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? SecondaryPhone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? District { get; set; }
    public string? PostalCode { get; set; }
    public EmergencyContactDto EmergencyContact { get; set; } = new();
    public GuardianDto? Guardian { get; set; }
    public string? PreferredLanguage { get; set; }
    public string? BloodGroup { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Occupation { get; set; }
    public string? AddressCountry { get; set; }
    public List<string>? ChronicConditions { get; set; }
    public List<string> MedicalAlerts { get; set; } = new();
    public List<string> Allergies { get; set; } = new();
    public List<string> Medications { get; set; } = new();
    public string RegistrationDate { get; set; } = string.Empty;
    public string? ReferralSource { get; set; }
    public string PreferredBranchId { get; set; } = string.Empty;
    public string AssignedDentistId { get; set; } = string.Empty;
    public string? PatientCategory { get; set; }
    public string? InsuranceProvider { get; set; }
    public string? InsurancePolicyNumber { get; set; }
    public string? InsuranceGroupNumber { get; set; }
    public string? InsuranceExpiryDate { get; set; }
    public decimal? InsuranceCoveragePercentage { get; set; }
    public string? PhotoUrl { get; set; }
    public object? ConsentPreferences { get; set; }
    public object? CommunicationPreferences { get; set; }
    public object? MedicalHistory { get; set; }
    public object? DentalHistory { get; set; }
    public List<object>? CommunicationLogs { get; set; }
    public List<object>? Procedures { get; set; }
    public List<object>? AuditHistory { get; set; }
    public decimal BalanceDue { get; set; }
    public string Status { get; set; } = "Active";
}

public class AppointmentDto
{
    public string Id { get; set; } = string.Empty;
    public string AppointmentNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ChiefComplaint { get; set; }
    public string Priority { get; set; } = "Routine";
    public string? CheckInId { get; set; }
    public string? CheckInNumber { get; set; }
    public string? IncidentId { get; set; }
    public int? IncidentNumber { get; set; }
}

public class ToothSurfaceFindingDto
{
    public string Surface { get; set; } = "occlusal";
    public string Condition { get; set; } = "Healthy";
    public string? Notes { get; set; }
    public string? DiagnosedDate { get; set; }
}

public class ToothFindingDto
{
    public string Id { get; set; } = string.Empty;
    public int ToothNumber { get; set; }
    public string Surface { get; set; } = "occlusal";
    public string Condition { get; set; } = "Healthy";
    public string Category { get; set; } = "ExistingCondition"; // ExistingCondition | PlannedTreatment | CompletedProcedure
    public string? Material { get; set; }
    public string? Notes { get; set; }
    public string DiagnosedDate { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string? EncounterId { get; set; }
    public string? AttachmentUrl { get; set; }
    public string Status { get; set; } = "Active";
}

public class ToothRecordDto
{
    public int ToothNumber { get; set; }
    public bool IsPrimary { get; set; }
    public string GeneralCondition { get; set; } = "Healthy";
    public List<object> Surfaces { get; set; } = new();
    public List<ToothFindingDto> Findings { get; set; } = new();
    public int? MobilityGrade { get; set; }
    public int? FurcationGrade { get; set; }
    public object? PeriodontalDepths { get; set; }
    public string? Notes { get; set; }
    public List<object> History { get; set; } = new();
}

public class ClinicalEncounterAmendmentDto
{
    public string Id { get; set; } = string.Empty;
    public string AmendedAt { get; set; } = string.Empty;
    public string AmendedBy { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string ReasonForAmendment { get; set; } = string.Empty;
    public string AmendedText { get; set; } = string.Empty;
}

public class ClinicalEncounterDto
{
    public string Id { get; set; } = string.Empty;
    public string EncounterNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public string? PatientNumber { get; set; }
    public string? AppointmentId { get; set; }
    public string? AppointmentNumber { get; set; }
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public int? DurationMinutes { get; set; }
    public string VisitType { get; set; } = "Routine Dental Care";
    public string Status { get; set; } = "Completed"; // Scheduled, Checked in, Waiting, In consultation, Treatment in progress, Awaiting completion, Completed, Cancelled or no-show
    public bool MedicalHistoryReviewed { get; set; } = true;
    public string? MedicalHistoryReviewNotes { get; set; }
    public List<string> MedicalAlertsAcknowledged { get; set; } = new();
    public string ChiefComplaint { get; set; } = string.Empty;
    public string? HistoryOfPresentIllness { get; set; }
    public object? PainAssessment { get; set; }
    public string? OralHygieneStatus { get; set; }
    public object? Vitals { get; set; }
    public string ExaminationNotes { get; set; } = string.Empty;
    public object? Extraoral { get; set; }
    public object? Intraoral { get; set; }
    public object? PeriodontalAssessment { get; set; }
    public object? Occlusion { get; set; }
    public object? SoftTissue { get; set; }
    public List<string> Diagnoses { get; set; } = new();
    public List<string> DifferentialDiagnoses { get; set; } = new();
    public List<string> RecommendedInvestigations { get; set; } = new();
    public string? DentistAssessment { get; set; }
    public string? FollowUpRecommendations { get; set; }
    public int? RecallIntervalMonths { get; set; }
    public List<string> ProceduresPerformed { get; set; } = new();
    public object? AnesthesiaDetails { get; set; }
    public string? ProcedureNotes { get; set; }
    public List<object> MaterialsUsed { get; set; } = new();
    public List<string> PrescriptionsIssued { get; set; } = new();
    public string PostOpInstructions { get; set; } = string.Empty;
    public object? ConsentReference { get; set; }
    public string? TreatmentPlanId { get; set; }
    public string? InvoiceId { get; set; }
    public string? PrescriptionId { get; set; }
    public string? FollowUpAppointmentId { get; set; }
    public string? TemplateId { get; set; }
    public bool IsDraft { get; set; }
    public string? LastAutosavedAt { get; set; }
    public bool IsSigned { get; set; }
    public string? SignedAt { get; set; }
    public string? SignedBy { get; set; }
    public string? DentistLicenseNumber { get; set; }
    public string? SignatureHash { get; set; }
    public string? NextFollowUpDate { get; set; }
    public List<ClinicalEncounterAmendmentDto> Amendments { get; set; } = new();
}

public class UpdateEncounterStatusRequestDto
{
    public string Status { get; set; } = string.Empty;
}

public class LinkEncounterModulesRequestDto
{
    public string? TreatmentPlanId { get; set; }
    public string? InvoiceId { get; set; }
    public string? PrescriptionId { get; set; }
    public string? FollowUpAppointmentId { get; set; }
    public object? ConsentReference { get; set; }
}

public class AmendEncounterRequestDto
{
    public string ReasonForAmendment { get; set; } = string.Empty;
    public string AmendedText { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
}

public class UpdateMedicalHistoryDto
{
    public object MedicalHistory { get; set; } = new();
    public List<string> MedicalAlerts { get; set; } = new();
    public List<string> Allergies { get; set; } = new();
    public List<string> Medications { get; set; } = new();
}

public class TreatmentPlanItemDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public int? ToothNumber { get; set; }
    public List<int> TeethInvolved { get; set; } = new();
    public List<string> Surfaces { get; set; } = new();
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Diagnosis { get; set; }
    public string Phase { get; set; } = "Phase 1 - Urgent / Acute Relief";
    public string Priority { get; set; } = "High";
    public int EstimatedDurationMinutes { get; set; } = 45;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal EstimatedTotal { get; set; }
    public decimal InsuranceEstimate { get; set; }
    public decimal PatientResponsibilityEstimate { get; set; }
    public string? PlannedAppointmentId { get; set; }
    public string? PlannedAppointmentDate { get; set; }
    public string Status { get; set; } = "Proposed"; // Proposed | Awaiting review | Approved | Declined | Scheduled | In progress | Completed | On hold | Cancelled
    public string? CompletedDate { get; set; }
    public string? CompletedBy { get; set; }
    public string? ClinicalNotes { get; set; }
    public string? BillingStatus { get; set; } = "Unbilled"; // Unbilled | Invoiced
    public string? InvoiceId { get; set; }
}

public class TreatmentPlanPhaseDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public int PhaseNumber { get; set; } = 1;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EstimatedDurationMinutes { get; set; }
    public decimal EstimatedCost { get; set; }
    public string Status { get; set; } = "Pending";
}

public class TreatmentPlanVersionSnapshotDto
{
    public string Version { get; set; } = "1.0";
    public string SnapshotDate { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ChangeReason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public int ItemsCount { get; set; }
    public List<TreatmentPlanItemDto> Items { get; set; } = new();
}

public class TreatmentPlanDto
{
    public string Id { get; set; } = string.Empty;
    public string PlanNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public string? PatientNumber { get; set; }
    public string DentistId { get; set; } = string.Empty;
    public string? DentistName { get; set; }
    public string? RelatedEncounterId { get; set; }
    public string? RelatedEncounterNumber { get; set; }
    public string? Diagnosis { get; set; }
    public string AlternativeOption { get; set; } = "Option A";
    public string Version { get; set; } = "1.0";
    public List<TreatmentPlanVersionSnapshotDto> VersionHistory { get; set; } = new();
    public string Title { get; set; } = string.Empty;
    public string CreatedDate { get; set; } = string.Empty;
    public List<TreatmentPlanPhaseDto> Phases { get; set; } = new();
    public List<TreatmentPlanItemDto> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalTax { get; set; }
    public decimal TotalCost { get; set; }
    public decimal TotalInsurance { get; set; }
    public decimal TotalPatientDue { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Awaiting review | Presented to patient | Awaiting consent | Approved | Partially approved | Scheduled | In progress | Completed | On hold | Cancelled | Declined
    public string? PatientConsentSignature { get; set; }
    public string? ApprovedDate { get; set; }
    public string? ConsentNotes { get; set; }
    public string? DeclinedReason { get; set; }
}

public class ApproveTreatmentPlanRequestDto
{
    public string Signature { get; set; } = string.Empty;
    public List<string>? AcceptedItemIds { get; set; }
    public List<string>? DeclinedItemIds { get; set; }
    public string? ConsentNotes { get; set; }
    public string? DeclinedReason { get; set; }
}

public class RecordProcedurePerformedRequestDto
{
    public string DatePerformed { get; set; } = string.Empty;
    public string? DentistName { get; set; }
    public int? ToothNumber { get; set; }
    public List<string>? Surfaces { get; set; }
    public List<string>? MaterialsUsed { get; set; }
    public string ClinicalNotes { get; set; } = string.Empty;
    public bool CreateBillableInvoice { get; set; } = true;
    public bool ScheduleFollowUp { get; set; } = false;
    public int? FollowUpIntervalDays { get; set; }
}

public class PrescriptionItemDto
{
    public string MedicationName { get; set; } = string.Empty;
    public string GenericName { get; set; } = string.Empty;
    public string Strength { get; set; } = string.Empty;
    public string DosageForm { get; set; } = "Tablet";
    public string Dose { get; set; } = string.Empty;
    public string Route { get; set; } = "Oral";
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Quantity { get; set; } = string.Empty;
    public int RefillsAllowed { get; set; } = 0;
    public string? RefillNotes { get; set; }
    public string Instructions { get; set; } = string.Empty;
}

public class PharmacyDetailsDto
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string DispenseMethod { get; set; } = "Clinic In-House Dispensary";
    public string? NcpdpId { get; set; }
    public string? PharmacistInCharge { get; set; }
}

public class ElectronicPrescribingDto
{
    public bool IsEPrescribed { get; set; } = false;
    public string? TransmittedAt { get; set; }
    public string TransmissionStatus { get; set; } = "Not Transmitted";
    public string? TransactionReference { get; set; }
    public string? DestinationPharmacyNcpdp { get; set; }
    public string? ClinicianAuthorizationRef { get; set; }
}

public class PrescriptionAmendmentDto
{
    public string Id { get; set; } = string.Empty;
    public string AmendedAt { get; set; } = string.Empty;
    public string AmendedBy { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PreviousItemsSummary { get; set; }
}

public class PrescriptionDto
{
    public string Id { get; set; } = string.Empty;
    public string PrescriptionNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? PatientNumber { get; set; }
    public string? PatientAge { get; set; }
    public string? PatientGender { get; set; }
    public List<string> PatientAllergies { get; set; } = new();
    public List<string> PatientMedicalAlerts { get; set; } = new();
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string? EncounterId { get; set; }
    public string? EncounterNumber { get; set; }
    public string Date { get; set; } = string.Empty;
    public List<PrescriptionItemDto> Items { get; set; } = new();
    public string DispensedStatus { get; set; } = "Pending";
    public string Status { get; set; } = "Active";
    public string? SpecialAdvice { get; set; }
    public string? RefillInstructions { get; set; }
    public PharmacyDetailsDto? PharmacyDetails { get; set; }
    public ElectronicPrescribingDto? ElectronicPrescribing { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancelledBy { get; set; }
    public List<PrescriptionAmendmentDto> Amendments { get; set; } = new();
    public List<string> InteractionsAcknowledged { get; set; } = new();
    public List<string> AllergiesAcknowledged { get; set; } = new();
}

public class MedicationCatalogItemDto
{
    public string Id { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string GenericName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string DrugClass { get; set; } = string.Empty;
    public string Strength { get; set; } = string.Empty;
    public string DosageForm { get; set; } = string.Empty;
    public string DefaultDose { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string DefaultFrequency { get; set; } = string.Empty;
    public string DefaultDuration { get; set; } = string.Empty;
    public string DefaultQuantity { get; set; } = string.Empty;
    public string DefaultInstructions { get; set; } = string.Empty;
    public List<string> AllergyClasses { get; set; } = new();
    public List<string> Contraindications { get; set; } = new();
    public List<string> CommonInteractions { get; set; } = new();
    public bool Refillable { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

public class CancelPrescriptionRequestDto
{
    public string Reason { get; set; } = string.Empty;
    public string CancelledBy { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
}

public class AmendPrescriptionRequestDto
{
    public string Reason { get; set; } = string.Empty;
    public string AmendedBy { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
    public List<PrescriptionItemDto> UpdatedItems { get; set; } = new();
    public string? UpdatedSpecialAdvice { get; set; }
}

public class CheckPrescriptionSafetyRequestDto
{
    public string PatientId { get; set; } = string.Empty;
    public List<PrescriptionItemDto> Items { get; set; } = new();
}

public class ClinicalWarningDto
{
    public string Severity { get; set; } = "Warning";
    public string Type { get; set; } = string.Empty;
    public string DrugName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
}

public class SafetyCheckResultDto
{
    public bool HasSevereContraindication { get; set; } = false;
    public List<ClinicalWarningDto> Warnings { get; set; } = new();
}

public class InvoiceItemDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Description { get; set; } = string.Empty;
    public string? ProcedureCode { get; set; }
    public int? ToothNumber { get; set; }
    public string? ToothSurfaces { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Discount { get; set; } = 0;
    public decimal Tax { get; set; } = 0;
    public decimal LineTotal { get; set; }
}

public class PaymentPlanInstallmentDto
{
    public int InstallmentNumber { get; set; }
    public string DueDate { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending | Paid
    public string? PaidDate { get; set; }
    public string? ReceiptNumber { get; set; }
}

public class PaymentPlanDto
{
    public string PlanId { get; set; } = Guid.NewGuid().ToString();
    public int TotalInstallments { get; set; } = 3;
    public string Frequency { get; set; } = "Monthly"; // Weekly | Bi-weekly | Monthly
    public List<PaymentPlanInstallmentDto> Installments { get; set; } = new();
}

public class PaymentAllocationDto
{
    public string InvoiceId { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class InvoiceDto
{
    public string Id { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? PatientNumber { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string? RelatedEncounterId { get; set; }
    public string? RelatedEncounterNumber { get; set; }
    public string Date { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
    public List<InvoiceItemDto> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public string DiscountType { get; set; } = "Fixed";
    public string? DiscountReason { get; set; }
    public string? DiscountAuthorizedBy { get; set; }
    public decimal Tax { get; set; }
    public decimal TaxRatePercent { get; set; } = 0;
    public string TaxRuleName { get; set; } = "Medical Exempt (0%)";
    public decimal Total { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal BalanceDue { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Finalized | Partially Paid | Paid | Overdue | Cancelled / Void | Refunded
    public string? CancellationReason { get; set; }
    public string? CancelledBy { get; set; }
    public string? CancelledAt { get; set; }
    public bool IsLocked { get; set; } = false;
    public PaymentPlanDto? PaymentPlan { get; set; }
    public string? Notes { get; set; }
}

public class PaymentDto
{
    public string Id { get; set; } = string.Empty;
    public string ReceiptNumber { get; set; } = string.Empty;
    public string? InvoiceId { get; set; }
    public string? InvoiceNumber { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string TransactionType { get; set; } = "Payment"; // Payment | Deposit | Refund | Credit Note | Deposit Allocation | Reversal
    public string Date { get; set; } = string.Empty;
    public string RecordedBy { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public string? IdempotencyKey { get; set; }
    public List<PaymentAllocationDto> Allocations { get; set; } = new();
    public string? OriginalPaymentId { get; set; }
    public string? RefundReason { get; set; }
    public string? AuthorizedBy { get; set; }
    public string? Notes { get; set; }
}

public class RecordPaymentRequestDto
{
    public string PatientId { get; set; } = string.Empty;
    public string? InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string TransactionType { get; set; } = "Payment"; // Payment | Deposit
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public string? IdempotencyKey { get; set; }
    public List<PaymentAllocationDto>? Allocations { get; set; }
}

public class FinalizeInvoiceRequestDto
{
    public decimal? Discount { get; set; }
    public string? DiscountType { get; set; }
    public string? DiscountReason { get; set; }
    public string? DiscountAuthorizedBy { get; set; }
    public decimal? TaxRatePercent { get; set; }
    public string? TaxRuleName { get; set; }
    public string? DueDate { get; set; }
    public string? Notes { get; set; }
}

public class CancelInvoiceRequestDto
{
    public string Reason { get; set; } = string.Empty;
    public string? AuthorizedBy { get; set; }
}

public class ProcessRefundRequestDto
{
    public string PaymentId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string RefundReason { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Cash";
    public string? AuthorizedBy { get; set; }
}

public class AllocateDepositRequestDto
{
    public string DepositPaymentId { get; set; } = string.Empty;
    public List<PaymentAllocationDto> Allocations { get; set; } = new();
}

public class SetupPaymentPlanRequestDto
{
    public int TotalInstallments { get; set; } = 3;
    public string Frequency { get; set; } = "Monthly"; // Weekly | Bi-weekly | Monthly
    public string FirstDueDate { get; set; } = string.Empty;
}

public class PatientBillingSummaryDto
{
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public decimal TotalBilled { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalOutstanding { get; set; }
    public decimal UnallocatedDeposits { get; set; }
    public decimal NetBalanceDue { get; set; }
    public List<InvoiceDto> Invoices { get; set; } = new();
    public List<PaymentDto> Transactions { get; set; } = new();
}


public class InventoryItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string? Manufacturer { get; set; }
    public decimal CurrentStock { get; set; }
    public string Unit { get; set; } = string.Empty;
    public int MinStockLevel { get; set; }
    public int ReorderLevel { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? StorageLocation { get; set; }
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? WarehouseLocation { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    public string StockStatus { get; set; } = "In Stock"; // In Stock | Low Stock | Critical Low | Out of Stock
    public string ExpiryStatus { get; set; } = "Valid"; // Valid | Expiring Soon | Expired
    public decimal ValuationCost => CurrentStock * CostPrice;
    public decimal ValuationRetail => CurrentStock * SellingPrice;
}

public class StockMovementDto
{
    public string Id { get; set; } = string.Empty;
    public string InventoryItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? BatchNumber { get; set; }
    public string MovementType { get; set; } = "Adjustment"; // PurchaseReceived | ProcedureConsumption | TransferOut | TransferIn | Adjustment | SupplierReturn | WasteDisposal
    public decimal QuantityDelta { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? RelatedEncounterId { get; set; }
    public string? PatientName { get; set; }
    public string? BranchId { get; set; }
    public string? DestinationBranchId { get; set; }
    public string? Reason { get; set; }
    public string? OperatorName { get; set; }
    public string Date { get; set; } = string.Empty;
}

public class StockTransferRequestDto
{
    public string InventoryItemId { get; set; } = string.Empty;
    public string SourceBranchId { get; set; } = string.Empty;
    public string DestinationBranchId { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? BatchNumber { get; set; }
    public string? Reason { get; set; }
}

public class ProcedureMaterialItemDto
{
    public string InventoryItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal DefaultQuantity { get; set; } = 1;
    public string Unit { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = false;
}

public class ProcedureMaterialConfigDto
{
    public string Id { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public List<ProcedureMaterialItemDto> Materials { get; set; } = new();
    public bool IsActive { get; set; } = true;
}

public class MaterialUsageRecordItemDto
{
    public string InventoryItemId { get; set; } = string.Empty;
    public decimal QuantityUsed { get; set; }
    public string? BatchNumber { get; set; }
    public string? Notes { get; set; }
}

public class RecordClinicalMaterialUsageDto
{
    public string EncounterId { get; set; } = string.Empty;
    public string? EncounterNumber { get; set; }
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? ProcedureCode { get; set; }
    public string? ProcedureName { get; set; }
    public string? BranchId { get; set; }
    public List<MaterialUsageRecordItemDto> MaterialsUsed { get; set; } = new();
}

public class PurchaseOrderItemDto
{
    public string InventoryItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal QuantityOrdered { get; set; }
    public decimal QuantityReceived { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public string? BatchNumber { get; set; }
    public string? ExpiryDate { get; set; }
}

public class PurchaseOrderDto
{
    public string Id { get; set; } = string.Empty;
    public string PoNumber { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? SupplierContact { get; set; }
    public string? BranchId { get; set; }
    public string OrderDate { get; set; } = string.Empty;
    public string? ExpectedDate { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Submitted | PartiallyReceived | Received | Cancelled
    public decimal TotalCost { get; set; }
    public List<PurchaseOrderItemDto> Items { get; set; } = new();
    public string? Notes { get; set; }
}

public class ReceiveGoodsItemDto
{
    public string InventoryItemId { get; set; } = string.Empty;
    public decimal QuantityReceived { get; set; }
    public string? BatchNumber { get; set; }
    public string? ExpiryDate { get; set; }
    public decimal? UnitCost { get; set; }
}

public class ReceiveGoodsRequestDto
{
    public string PurchaseOrderId { get; set; } = string.Empty;
    public string? GrnNumber { get; set; }
    public List<ReceiveGoodsItemDto> ItemsReceived { get; set; } = new();
    public string? Notes { get; set; }
}

public class CategoryValuationDto
{
    public string Category { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public decimal TotalUnits { get; set; }
    public decimal ValuationCost { get; set; }
}

public class InventoryValuationSummaryDto
{
    public int TotalItemsCount { get; set; }
    public decimal TotalValuationCost { get; set; }
    public decimal TotalRetailValue { get; set; }
    public int LowStockCount { get; set; }
    public int CriticalStockCount { get; set; }
    public int ExpiredCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public List<CategoryValuationDto> CategoryValuations { get; set; } = new();
}

public class SterilizationCycleDto
{
    public string Id { get; set; } = string.Empty;
    public string CycleNumber { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string AutoclaveId { get; set; } = string.Empty;
    public string CycleProgram { get; set; } = "134°C Class-B Pre-Vacuum";
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public decimal HoldTimeMinutes { get; set; } = 4.0m;
    public string OperatorName { get; set; } = string.Empty;
    public string OperatorRole { get; set; } = "Dental Nurse";
    public decimal TemperatureCelsius { get; set; } = 134.5m;
    public decimal PressurePsi { get; set; } = 30.5m;
    public decimal ChamberPressureBar { get; set; } = 2.15m;
    public int VacuumPulsesCount { get; set; } = 3;
    public decimal DryingTimeMinutes { get; set; } = 15.0m;

    // Indicators
    public string ChemicalIndicatorType { get; set; } = "Class 5 Chemical Integrator";
    public bool ChemicalIndicatorPassed { get; set; } = true;
    public string? ChemicalIndicatorLotNumber { get; set; }

    public string BiologicalIndicatorType { get; set; } = "Geobacillus stearothermophilus 10^6";
    public bool BiologicalIndicatorPassed { get; set; } = true;
    public string? BiologicalIndicatorLotNumber { get; set; }
    public decimal BiologicalIncubationHours { get; set; } = 24.0m;
    public string BiologicalIndicatorStatus { get; set; } = "Passed (Negative)";

    public bool BowieDickPassed { get; set; } = true;

    public string LoadDescription { get; set; } = string.Empty;
    public int CassettesProcessedCount { get; set; }
    public List<string> ProcessedSetCodes { get; set; } = new();

    public string? ReleasedBy { get; set; }
    public string? ReleaseDateTime { get; set; }
    public string Status { get; set; } = "Released (Passed)";
    public string? FailureReason { get; set; }
    public string? CorrectiveActionNotes { get; set; }
}

public class ReleaseSterilizationCycleRequestDto
{
    public string CycleId { get; set; } = string.Empty;
    public string ReleasedBy { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class FailSterilizationCycleRequestDto
{
    public string CycleId { get; set; } = string.Empty;
    public string FailureReason { get; set; } = string.Empty;
    public string CorrectiveActionNotes { get; set; } = string.Empty;
    public bool RecallProcessedSets { get; set; } = true;
}

public class SterilizationEquipmentDto
{
    public string Id { get; set; } = string.Empty;
    public string EquipmentCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string EquipmentType { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string ModelNumber { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string? Location { get; set; }
    public decimal ChamberCapacityLiters { get; set; }
    public string Status { get; set; } = "Active (Operational)";
    public string? InstallationDate { get; set; }
    public string? LastMaintenanceDate { get; set; }
    public string? NextMaintenanceDueDate { get; set; }
    public string? LastCalibrationDate { get; set; }
    public string? NextCalibrationDueDate { get; set; }
    public string? CalibrationCertificateNumber { get; set; }
    public int TotalCyclesRun { get; set; }
    public string? Notes { get; set; }
}

public class EquipmentMaintenanceRecordDto
{
    public string Id { get; set; } = string.Empty;
    public string EquipmentKey { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string MaintenanceType { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public string PerformedDate { get; set; } = string.Empty;
    public string? NextDueDate { get; set; }
    public string Status { get; set; } = "Passed";
    public decimal? CalibrationTemperatureOffset { get; set; }
    public decimal? CalibrationPressureOffset { get; set; }
    public string? CertificateNumber { get; set; }
    public string? Findings { get; set; }
    public string? ActionsTaken { get; set; }
    public string? BranchId { get; set; }
}

public class InstrumentSetDto
{
    public string Id { get; set; } = string.Empty;
    public string SetCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string PackagingType { get; set; } = "Rigid Cassette (Filter)";
    public string Status { get; set; } = "Sterilized (Ready)";
    public string BranchId { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string? StorageLocation { get; set; }
    public int ShelfLifeDays { get; set; } = 30;
    public string? LastSterilizationDate { get; set; }
    public string? ExpirationDate { get; set; }
    public string? LastSterilizationCycleNumber { get; set; }
    public string? LastAutoclaveName { get; set; }
    public string? ReleasedBy { get; set; }
    public string? CurrentEncounterId { get; set; }
    public string? CurrentPatientName { get; set; }
    public int TotalCycleCount { get; set; }
    public List<string> ContainedInstruments { get; set; } = new();
    public string? Notes { get; set; }
}

public class InstrumentItemDto
{
    public string Id { get; set; } = string.Empty;
    public string InstrumentCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Manufacturer { get; set; }
    public string? ModelOrPartNumber { get; set; }
    public string? SerialNumber { get; set; }
    public string? CurrentSetKey { get; set; }
    public string? CurrentSetName { get; set; }
    public string Status { get; set; } = "Available / Clean";
    public string BranchId { get; set; } = string.Empty;
    public string? DateAcquired { get; set; }
    public int TotalCycleCount { get; set; }
    public int MaxCycleLifespan { get; set; } = 500;
    public int SharpeningCount { get; set; }
    public string Condition { get; set; } = "Good";
    public string? Notes { get; set; }
}

public class InstrumentEncounterUsageDto
{
    public string Id { get; set; } = string.Empty;
    public string EncounterId { get; set; } = string.Empty;
    public string? EncounterNumber { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string SetKey { get; set; } = string.Empty;
    public string SetCode { get; set; } = string.Empty;
    public string SetName { get; set; } = string.Empty;
    public string SterilizationCycleNumber { get; set; } = string.Empty;
    public string AutoclaveName { get; set; } = string.Empty;
    public string SterilizationDate { get; set; } = string.Empty;
    public string? ExpirationDate { get; set; }
    public string UsageDateTime { get; set; } = string.Empty;
    public string UsageStatus { get; set; } = "Used In Treatment";
    public string? NurseOrAssistantName { get; set; }
    public string? Notes { get; set; }
    public string? BranchId { get; set; }
}

public class RecordInstrumentUsageRequestDto
{
    public string EncounterId { get; set; } = string.Empty;
    public string SetKeyOrCode { get; set; } = string.Empty;
    public string? NurseOrAssistantName { get; set; }
    public string? Notes { get; set; }
}

public class SterilizationOverviewSummaryDto
{
    public int OperationalEquipmentCount { get; set; }
    public int MaintenanceDueCount { get; set; }
    public int TotalInstrumentSetsCount { get; set; }
    public int SterilizedReadySetsCount { get; set; }
    public int InUseSetsCount { get; set; }
    public int ContaminatedPendingCleaningCount { get; set; }
    public int QuarantinedCount { get; set; }
    public int TotalInstrumentsCount { get; set; }
    public int TotalCyclesLoggedCount { get; set; }
    public int PassedCyclesCount { get; set; }
    public int FailedCyclesCount { get; set; }
    public int PendingBiologicalVerificationCount { get; set; }
    public int PatientEncounterUsagesCount { get; set; }
}

public class DentalLabCaseDto
{
    public string Id { get; set; } = string.Empty;
    public string CaseNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string LaboratoryName { get; set; } = string.Empty;
    public string? LaboratoryProviderId { get; set; }
    public string ApplianceType { get; set; } = string.Empty;
    public string? Material { get; set; }
    public List<int> ToothNumbers { get; set; } = new();
    public string Shade { get; set; } = string.Empty;
    public string? TreatmentPlanId { get; set; }
    public string? TreatmentPlanTitle { get; set; }
    public string? ImpressionOrScanDate { get; set; }
    public string? DispatchDate { get; set; }
    public string SentDate { get; set; } = string.Empty;
    public string ExpectedDate { get; set; } = string.Empty;
    public string? ExpectedCompletionDate { get; set; }
    public string? ActualCompletionDate { get; set; }
    public decimal Cost { get; set; }
    public decimal PatientCharge { get; set; }
    public string LabPaymentStatus { get; set; } = "Pending";
    public string Status { get; set; } = "Case created";
    public string? RemakeReason { get; set; }
    public int RemakeCount { get; set; } = 0;
    public bool? QualityReviewPassed { get; set; }
    public string? QualityReviewNotes { get; set; }
    public string? QualityReviewBy { get; set; }
    public string? Notes { get; set; }
    public List<string> Attachments { get; set; } = new();
    public string? BranchId { get; set; }
    public string DueUrgency { get; set; } = "On Track";
    public int DaysRemaining { get; set; } = 0;
}

public class LabProviderDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Specialties { get; set; }
    public int AverageTurnaroundDays { get; set; } = 5;
    public decimal Rating { get; set; } = 4.8m;
    public bool IsActive { get; set; } = true;
    public int ActiveCasesCount { get; set; } = 0;
}

public class LabCaseCommunicationDto
{
    public string Id { get; set; } = string.Empty;
    public string LabCaseId { get; set; } = string.Empty;
    public string SenderType { get; set; } = "Clinic";
    public string SenderName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsRead { get; set; }
}

public class LabCaseStatusHistoryDto
{
    public string Id { get; set; } = string.Empty;
    public string LabCaseId { get; set; } = string.Empty;
    public string? PreviousStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? Notes { get; set; }
}

public class LabCaseOverviewSummaryDto
{
    public int TotalCasesCount { get; set; }
    public int ActiveCasesCount { get; set; }
    public int InProductionCount { get; set; }
    public int ReadyForDeliveryCount { get; set; }
    public int ReceivedAtClinicCount { get; set; }
    public int OverdueCasesCount { get; set; }
    public int DueTodayCount { get; set; }
    public int RemakesCount { get; set; }
    public decimal TotalLabExpenses { get; set; }
    public decimal TotalPatientBillings { get; set; }
    public decimal OutstandingLabInvoices { get; set; }
}

public class UpdateLabCaseStatusRequestDto
{
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? RemakeReason { get; set; }
    public bool? QualityReviewPassed { get; set; }
    public string? QualityReviewNotes { get; set; }
    public string? OperatorName { get; set; }
}

public class AddLabCommunicationRequestDto
{
    public string LabCaseId { get; set; } = string.Empty;
    public string SenderType { get; set; } = "Clinic";
    public string SenderName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
}

public class DocumentAnnotationDto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = "arrow"; // arrow, circle, rect, ruler, text, caries, fracture
    public double X { get; set; }
    public double Y { get; set; }
    public double? Width { get; set; }
    public double? Height { get; set; }
    public double? EndX { get; set; }
    public double? EndY { get; set; }
    public string? Label { get; set; }
    public double? MeasurementMm { get; set; }
    public string Color { get; set; } = "#EF4444";
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");
    public string CreatedBy { get; set; } = string.Empty;
}

public class DocumentVersionDto
{
    public int Version { get; set; } = 1;
    public string FileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string UploadedAt { get; set; } = string.Empty;
    public string UploadedBy { get; set; } = string.Empty;
    public string ChangeNotes { get; set; } = string.Empty;
    public string? DownloadToken { get; set; }
}

public class DicomMetadataDto
{
    public string Modality { get; set; } = "DX"; // DX (Digital Radiography), IO (Intraoral), CT (CBCT), PX (Panoramic)
    public string? StudyInstanceUid { get; set; }
    public string? SeriesInstanceUid { get; set; }
    public string? SopClassUid { get; set; }
    public string? PatientOrientation { get; set; }
    public double? WindowCenter { get; set; } = 2048;
    public double? WindowWidth { get; set; } = 4096;
    public double? SliceThickness { get; set; }
    public string? PixelSpacing { get; set; }
    public int? Rows { get; set; }
    public int? Columns { get; set; }
    public double? Kvp { get; set; }
    public double? ExposureMas { get; set; }
}

public class ClinicalDocumentDto
{
    public string Id { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string? CaptureDate { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? DownloadUrl { get; set; }
    public int? ToothNumber { get; set; }
    public List<int> ToothNumbers { get; set; } = new();
    public string? EncounterId { get; set; }
    public string? EncounterNumber { get; set; }
    public string? ProcedureId { get; set; }
    public string? TreatmentPlanId { get; set; }
    public string? FileName { get; set; }
    public string? OriginalFileName { get; set; }
    public string? FileType { get; set; }
    public long? FileSize { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? UploaderName { get; set; }
    public string? UploaderRole { get; set; }
    public string? Notes { get; set; }
    public List<DocumentAnnotationDto> Annotations { get; set; } = new();
    public List<DocumentVersionDto> Versions { get; set; } = new();
    public DicomMetadataDto? DicomMetadata { get; set; }
    public bool IsMalwareScanned { get; set; } = true;
    public string MalwareScanResult { get; set; } = "Clean";
    public string? DownloadToken { get; set; }
    public DateTime? DownloadTokenExpiry { get; set; }
}

public class UploadDocumentRequestDto
{
    public string PatientId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "Dental X-Ray";
    public string? Modality { get; set; }
    public int? ToothNumber { get; set; }
    public List<int>? ToothNumbers { get; set; }
    public string? EncounterId { get; set; }
    public string? ProcedureId { get; set; }
    public string? TreatmentPlanId { get; set; }
    public string? CaptureDate { get; set; }
    public string? Notes { get; set; }
    public DicomMetadataDto? DicomMetadata { get; set; }
}

public class UpdateAnnotationsRequestDto
{
    public List<DocumentAnnotationDto> Annotations { get; set; } = new();
}

public class GenerateDownloadTokenResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string DownloadUrl { get; set; } = string.Empty;
    public DateTime Expiry { get; set; }
}


public class RecallRecordDto
{
    public string Id { get; set; } = string.Empty;
    public string? RecallNumber { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? PatientEmail { get; set; }
    public string RecallType { get; set; } = string.Empty;
    public string IntervalDescription { get; set; } = "6 Months";
    public int IntervalDays { get; set; } = 180;
    public string DueDate { get; set; } = string.Empty;
    public string Status { get; set; } = "Scheduled"; // Scheduled, Due Soon, Overdue, Contacted, Booked, Completed, Dismissed
    public string LastVisitDate { get; set; } = string.Empty;
    public string? DentistId { get; set; }
    public string? DentistName { get; set; }
    public string? BranchId { get; set; }
    public string? RelatedEncounterId { get; set; }
    public string? RelatedTreatmentPlanId { get; set; }
    public string? RelatedAppointmentId { get; set; }
    public string? ClinicalNotes { get; set; }
    public string ClinicalRiskLevel { get; set; } = "Routine Risk"; // Routine Risk, Moderate Risk, High Risk, Post-Surgical Essential
    public bool IsEssentialCare { get; set; } = false;
    public int ContactCount { get; set; } = 0;
    public string? LastContactDate { get; set; }
    public string? BookedAppointmentDate { get; set; }
    public bool PatientOptOutBlocked { get; set; } = false;
    public int DaysUntilDue { get; set; }
    public bool IsOverdue { get; set; }
    public string PatientConsentStatus { get; set; } = "Consent Verified";
    public string PatientPreferredChannel { get; set; } = "SMS";
}

public class RecallCommunicationLogDto
{
    public string Id { get; set; } = string.Empty;
    public string RecallId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Channel { get; set; } = "SMS";
    public DateTime SentAt { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? TemplateId { get; set; }
    public string? TemplateName { get; set; }
    public string DeliveryStatus { get; set; } = "Sent";
    public bool IsOptOutBlocked { get; set; }
    public string? PatientResponse { get; set; }
    public string StaffName { get; set; } = "Automated Recall Engine";
}

public class RecallTemplateDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string RecallType { get; set; } = string.Empty;
    public string DefaultChannel { get; set; } = "SMS";
    public string Subject { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsEssential { get; set; }
    public bool IsActive { get; set; } = true;
}

public class RecallOverviewSummaryDto
{
    public int TotalRecallsCount { get; set; }
    public int DueSoonCount { get; set; }
    public int OverdueCount { get; set; }
    public int PostOpFollowUpsCount { get; set; }
    public int MissedAppointmentRecoveriesCount { get; set; }
    public int OverdueTreatmentsCount { get; set; }
    public int PeriodontalRecallsCount { get; set; }
    public int OrthodonticRecallsCount { get; set; }
    public int CompletedCount { get; set; }
    public int OptedOutBlockedCount { get; set; }
}

public class SendRecallReminderRequestDto
{
    public string? Channel { get; set; }
    public string? TemplateId { get; set; }
    public string? CustomMessage { get; set; }
    public string? OperatorName { get; set; }
}

public class UpdateRecallStatusRequestDto
{
    public string Status { get; set; } = string.Empty;
    public string? BookedAppointmentDate { get; set; }
    public string? ClinicalNotes { get; set; }
    public string? OperatorName { get; set; }
}

public class AutomatedRecallScanResultDto
{
    public int ScannedRecallsCount { get; set; }
    public int RemindersDispatchedCount { get; set; }
    public int BlockedOptOutCount { get; set; }
    public int NewMissedApptRecallsCreated { get; set; }
    public int NewOverdueTreatmentRecallsCreated { get; set; }
    public List<string> ExecutionLog { get; set; } = new();
}

public class AuditLogDto
{
    public string Id { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string? BranchId { get; set; }
}

public class DashboardMetricsDto
{
    public int TotalPatients { get; set; }
    public int TodayAppointments { get; set; }
    public int InChair { get; set; }
    public int Waiting { get; set; }
    public int CompletedToday { get; set; }
    public int ScheduledUpcoming { get; set; }
    public decimal TotalRevenueBilled { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalOutstanding { get; set; }
    public int LowStockCount { get; set; }
    public int ActiveLabCases { get; set; }
    public int AvailableDentistsCount { get; set; }
    public int TotalChairs { get; set; }
}

// ==========================================
// Insurance & Claims Management DTOs
// ==========================================

public class EligibilityVerificationResult
{
    public bool IsEligible { get; set; }
    public string Status { get; set; } = "Verified";
    public string Message { get; set; } = string.Empty;
    public decimal DeductibleMet { get; set; }
    public decimal RemainingAnnualBenefit { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public DateTime VerifiedAt { get; set; } = DateTime.UtcNow;
}

public class ClaimSubmissionResult
{
    public bool IsSuccess { get; set; }
    public string Status { get; set; } = "Submitted";
    public string TrackingTraceId { get; set; } = string.Empty;
    public string PayerClaimControlNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public string SubmissionMode { get; set; } = string.Empty;
}

public class PreauthSubmissionResult
{
    public bool IsSuccess { get; set; }
    public string Status { get; set; } = "Submitted";
    public string TrackingTraceId { get; set; } = string.Empty;
    public string? PayerAuthCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}

public class FormattedClaimPayload
{
    public string FormatType { get; set; } = "EDI_837D"; // EDI_837D | JSON_REST | CLEARINGHOUSE_BATCH | ADA_PAPER_TEXT
    public string PayloadData { get; set; } = string.Empty;
    public string ContentType { get; set; } = "text/plain";
    public string GeneratedAt { get; set; } = DateTime.UtcNow.ToString("o");
}

public class InsuranceProviderDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PayerId { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ClaimsMailingAddress { get; set; } = string.Empty;
    public string ClaimsPortalUrl { get; set; } = string.Empty;
    public string SubmissionMode { get; set; } = "EDI_837D"; // EDI_837D | DIRECT_API | CLEARINGHOUSE_PORTAL | PAPER_ADA
    public string IntegrationConfigJson { get; set; } = "{}";
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    public int ActivePlansCount { get; set; }
    public int EnrolledPatientsCount { get; set; }
}

public class ProcedureCoverageRuleDto
{
    public string Category { get; set; } = string.Empty; // Diagnostic | Preventative | Basic Restorative | Endodontics | Periodontics | Major / Prosthodontics | Orthodontics
    public decimal CoveragePercent { get; set; } // e.g. 100, 80, 50
    public bool DeductibleApplies { get; set; } = true;
    public bool RequiresPreauthorization { get; set; } = false;
    public string? FrequencyLimit { get; set; } // e.g. "2 per 12 months", "1 per 60 months"
    public string? WaitingPeriodMonths { get; set; }
}

public class InsurancePlanDto
{
    public string Id { get; set; } = string.Empty;
    public string InsuranceProviderId { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string PlanType { get; set; } = "PPO"; // PPO | HMO | EPO | Fee-For-Service | Government
    public string GroupNumber { get; set; } = string.Empty;
    public string SponsorOrEmployer { get; set; } = string.Empty;
    public string EffectiveStartDate { get; set; } = string.Empty;
    public string EffectiveEndDate { get; set; } = string.Empty;
    public decimal AnnualMaximum { get; set; }
    public decimal LifetimeMaximum { get; set; }
    public decimal IndividualDeductible { get; set; }
    public decimal FamilyDeductible { get; set; }
    public bool PreventativeDeductibleWaived { get; set; } = true;
    public Dictionary<string, decimal> CoveragePercentages { get; set; } = new();
    public List<ProcedureCoverageRuleDto> ProcedureRules { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

public class PatientInsurancePolicyDto
{
    public string Id { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? PatientNumber { get; set; }
    public string InsuranceProviderId { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string InsurancePlanId { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string MemberId { get; set; } = string.Empty;
    public string? GroupNumber { get; set; }
    public string RelationshipToSubscriber { get; set; } = "Self"; // Self | Spouse | Child | Dependent | Other
    public string SubscriberName { get; set; } = string.Empty;
    public string? SubscriberDob { get; set; }
    public string? SubscriberNationalId { get; set; }
    public string PolicyStartDate { get; set; } = string.Empty;
    public string PolicyEndDate { get; set; } = string.Empty;
    public string CoveragePriority { get; set; } = "Primary"; // Primary | Secondary | Tertiary
    public decimal IndividualDeductible { get; set; }
    public decimal DeductibleMet { get; set; }
    public decimal RemainingDeductible => Math.Max(0, IndividualDeductible - DeductibleMet);
    public decimal AnnualMaximum { get; set; }
    public decimal AnnualBenefitUsed { get; set; }
    public decimal RemainingAnnualBenefit => Math.Max(0, AnnualMaximum - AnnualBenefitUsed);
    public string VerificationStatus { get; set; } = "Verified"; // Verified | Pending Verification | Requires Re-verification | Expired | Terminated
    public string? VerifiedDate { get; set; }
    public string? VerifiedBy { get; set; }
    public string? VerificationNotes { get; set; }
    public string? CardFrontPhotoUrl { get; set; }
    public string? CardBackPhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PreauthorizationItemDto
{
    public string LineId { get; set; } = Guid.NewGuid().ToString();
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public int? ToothNumber { get; set; }
    public string? ToothSurfaces { get; set; }
    public decimal BilledFee { get; set; }
    public decimal EstimatedCoveragePercent { get; set; }
    public decimal EstimatedInsuranceAmount { get; set; }
    public decimal EstimatedPatientPortion { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal RejectedAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending | Approved | Partially Approved | Denied
    public string? RejectionReason { get; set; }
}

public class PreauthorizationRequestDto
{
    public string Id { get; set; } = string.Empty;
    public string PreauthNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string PatientPolicyId { get; set; } = string.Empty;
    public string InsuranceProviderId { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string? RelatedTreatmentPlanId { get; set; }
    public string? RelatedEncounterId { get; set; }
    public string SubmissionDate { get; set; } = string.Empty;
    public string SubmissionMode { get; set; } = "EDI_837D";
    public string? TrackingReference { get; set; }
    public string ClinicalNarrative { get; set; } = string.Empty;
    public string? MedicalNecessityNotes { get; set; }
    public List<PreauthorizationItemDto> ProposedItems { get; set; } = new();
    public decimal TotalProposedFee { get; set; }
    public decimal TotalEstimatedInsurance { get; set; } // Distinct ESTIMATE
    public decimal TotalApprovedAmount { get; set; } // Distinct CONFIRMED
    public decimal TotalPatientResponsibility { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Submitted | Under Review | Approved | Partially Approved | Denied | Expired
    public string? PayerAuthCode { get; set; }
    public string? ValidUntilDate { get; set; }
    public List<ClaimAttachmentDto> Attachments { get; set; } = new();
    public string? DecisionNotes { get; set; }
    public string? ResponseReceivedDate { get; set; }
}

public class PreauthDecisionDto
{
    public string PreauthId { get; set; } = string.Empty;
    public string Status { get; set; } = "Approved"; // Approved | Partially Approved | Denied
    public string? PayerAuthCode { get; set; }
    public string? ValidUntilDate { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal PatientResponsibility { get; set; }
    public string? DecisionNotes { get; set; }
    public List<PreauthorizationItemDto>? Items { get; set; }
}

public class ClaimServiceLineDto
{
    public string LineId { get; set; } = Guid.NewGuid().ToString();
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public int? ToothNumber { get; set; }
    public string? ToothSurfaces { get; set; }
    public decimal BilledFee { get; set; }
    public decimal AllowedAmount { get; set; }
    public decimal DeductibleApplied { get; set; }
    public decimal CoPayAmount { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal RejectedAmount { get; set; }
    public decimal PatientResponsibility { get; set; }
    public string? RejectionReasonCode { get; set; }
    public string? RejectionReasonDescription { get; set; }
    public string Status { get; set; } = "Pending"; // Pending | Approved | Partially Approved | Rejected
}

public class ClaimAttachmentDto
{
    public string FileId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ImageType { get; set; } = "Periapical X-Ray"; // Periapical X-Ray | Bitewing | Panorex | Intraoral Photo | Periodontal Chart | Narrative
    public string Url { get; set; } = string.Empty;
    public string? CaptureDate { get; set; }
    public string? AttachmentControlNumber { get; set; }
    public long? FileSizeBytes { get; set; }
}

public class ResubmissionRecordDto
{
    public int Iteration { get; set; }
    public string SubmittedAt { get; set; } = string.Empty;
    public string SubmittedBy { get; set; } = string.Empty;
    public string SubmissionMode { get; set; } = "EDI_837D";
    public string? TraceId { get; set; }
    public string PriorStatus { get; set; } = string.Empty;
    public string ChangesSummary { get; set; } = string.Empty;
    public string? PayerResponseNotes { get; set; }
}

public class DentalClaimDto
{
    public string Id { get; set; } = string.Empty;
    public string ClaimNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string PatientPolicyId { get; set; } = string.Empty;
    public string InsuranceProviderId { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string PayerId { get; set; } = string.Empty;
    public string ClaimType { get; set; } = "Primary"; // Primary | Secondary | Preauthorization Follow-up
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string BranchId { get; set; } = "b-central";
    public string? RelatedEncounterId { get; set; }
    public string? RelatedInvoiceId { get; set; }
    public string? RelatedPreauthId { get; set; }
    public string DateOfService { get; set; } = string.Empty;
    public List<ClaimServiceLineDto> ServiceLines { get; set; } = new();
    public decimal TotalBilledAmount { get; set; }
    
    // Separation of: ESTIMATED vs CONFIRMED APPROVED vs ACTUAL PAYMENT
    public decimal EstimatedInsuranceCoverage { get; set; } // 1. ESTIMATE
    public decimal AllowedAmount { get; set; }
    public decimal DeductibleApplied { get; set; }
    public decimal ApprovedAmount { get; set; } // 2. CONFIRMED COVERAGE
    public decimal RejectedAmount { get; set; }
    public decimal PatientResponsibility { get; set; }
    public decimal PaymentReceivedAmount { get; set; } // 3. ACTUAL PAYMENT REMITTED
    
    public string Status { get; set; } = "Draft"; // Draft | Validated | Submitted | Acknowledged | Under Review | Approved | Partially Approved | Rejected | Denied | Appealed | Reconciled
    public string SubmissionMode { get; set; } = "EDI_837D";
    public string? SubmissionDate { get; set; }
    public string? ClearinghouseTraceId { get; set; }
    public string? PayerClaimControlNumber { get; set; }
    public List<ClaimAttachmentDto> Attachments { get; set; } = new();
    public string? RejectionReason { get; set; }
    public List<string> RejectionReasonCodes { get; set; } = new();
    public int ResubmissionCount { get; set; } = 0;
    public List<ResubmissionRecordDto> ResubmissionHistory { get; set; } = new();
    public string PaymentReconciliationStatus { get; set; } = "Unreconciled"; // Unreconciled | Reconciled | Discrepancy / Overpayment | Underpayment
    public string? PayerPaymentReference { get; set; }
    public string? PaymentReconciledDate { get; set; }
    public string? PaymentReconciledBy { get; set; }
    public string? Notes { get; set; }
}

public class AdjudicateClaimDto
{
    public string ClaimId { get; set; } = string.Empty;
    public string PayerClaimControlNumber { get; set; } = string.Empty;
    public decimal AllowedAmount { get; set; }
    public decimal DeductibleApplied { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal RejectedAmount { get; set; }
    public decimal PatientResponsibility { get; set; }
    public string Status { get; set; } = "Approved"; // Approved | Partially Approved | Rejected | Denied
    public string? RejectionReason { get; set; }
    public List<string>? RejectionReasonCodes { get; set; }
    public List<ClaimServiceLineDto>? AdjudicatedLines { get; set; }
    public string? AdjudicationNotes { get; set; }
}

public class ResubmitClaimDto
{
    public string ClaimId { get; set; } = string.Empty;
    public string ChangesSummary { get; set; } = string.Empty;
    public List<ClaimServiceLineDto>? UpdatedLines { get; set; }
    public List<ClaimAttachmentDto>? AddedAttachments { get; set; }
    public string? Notes { get; set; }
}

public class ReconcileClaimPaymentDto
{
    public string ClaimId { get; set; } = string.Empty;
    public decimal PaymentReceivedAmount { get; set; }
    public string PayerPaymentReference { get; set; } = string.Empty; // EFT Trace # / Check #
    public string PaymentDate { get; set; } = string.Empty;
    public string ReconciledBy { get; set; } = string.Empty;
    public bool AutoPostToInvoice { get; set; } = true;
    public string? Notes { get; set; }
}

public class InsuranceEstimateItemRequestDto
{
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public decimal Fee { get; set; }
    public int? ToothNumber { get; set; }
    public string? ToothSurfaces { get; set; }
}

public class InsuranceEstimateRequestDto
{
    public string PatientId { get; set; } = string.Empty;
    public string? PatientPolicyId { get; set; }
    public List<InsuranceEstimateItemRequestDto> Items { get; set; } = new();
}

public class InsuranceEstimateLineResultDto
{
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public decimal Fee { get; set; }
    public decimal CoveragePercent { get; set; }
    public decimal EstimatedInsurance { get; set; }
    public decimal EstimatedPatientPortion { get; set; }
    public bool DeductibleApplied { get; set; }
    public decimal DeductibleAmount { get; set; }
    public bool RequiresPreauthorization { get; set; }
    public string BenefitCategory { get; set; } = string.Empty;
    public string? RuleNotes { get; set; }
}

public class InsuranceEstimateResultDto
{
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public decimal TotalBilledFee { get; set; }
    public decimal TotalEstimatedInsurance { get; set; } // Clear ESTIMATE
    public decimal TotalEstimatedPatientPortion { get; set; }
    public decimal EstimatedDeductibleUsed { get; set; }
    public decimal RemainingAnnualMaximum { get; set; }
    public bool PreauthRecommended { get; set; }
    public List<InsuranceEstimateLineResultDto> LineEstimates { get; set; } = new();
    public string Disclaimer { get; set; } = "Notice: This calculation is an estimate based on recorded dental benefit plan rules and is NOT a guarantee of payment. Confirmed coverage is established only upon payer preauthorization or final claim adjudication.";
}

public class InsuranceOverviewSummaryDto
{
    public int ActiveProvidersCount { get; set; }
    public int ActivePlansCount { get; set; }
    public int EnrolledPoliciesCount { get; set; }
    public int PendingPreauthsCount { get; set; }
    public int TotalClaimsCount { get; set; }
    public int PendingClaimsCount { get; set; }
    public int ApprovedClaimsCount { get; set; }
    public int RejectedClaimsCount { get; set; }
    public decimal TotalClaimedAmount { get; set; }
    public decimal TotalEstimatedInsurance { get; set; } // Distinct ESTIMATE
    public decimal TotalApprovedInsurance { get; set; } // Distinct CONFIRMED
    public decimal TotalPaymentReceived { get; set; } // Distinct REMITTED
    public decimal TotalOutstandingUnreconciled { get; set; }
}

public class DentalReferralDto
{
    public string Id { get; set; } = string.Empty;
    public string ReferralNumber { get; set; } = string.Empty;
    public string ReferralType { get; set; } = "External"; // Internal | External
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? PatientPhone { get; set; }
    public string? PatientEmail { get; set; }
    public string? ReferringDentistId { get; set; }
    public string ReferringDentistName { get; set; } = string.Empty;
    public string ReceivingSpecialistName { get; set; } = string.Empty;
    public string ReceivingSpecialistSpecialty { get; set; } = string.Empty;
    public string? ReceivingProviderFacility { get; set; }
    public string? ReceivingProviderPhone { get; set; }
    public string? ReceivingProviderEmail { get; set; }
    public string? ReceivingProviderAddress { get; set; }
    public string ReasonForReferral { get; set; } = string.Empty;
    public string RelevantDiagnosis { get; set; } = string.Empty;
    public string? ToothDetails { get; set; }
    public List<int> ToothNumbers { get; set; } = new();
    public string Priority { get; set; } = "Routine"; // Routine | Urgent | Emergency | Two-Week Wait
    public string ReferralDate { get; set; } = string.Empty;
    public string RequestedService { get; set; } = string.Empty;
    public List<string> SupportingDocuments { get; set; } = new();
    public string Status { get; set; } = "Submitted"; // Draft | Submitted | Acknowledged | Appointment Scheduled | Consultation Completed | Report Received | Treatment Completed | Declined | Closed
    public string? AppointmentDate { get; set; }
    public string? AppointmentOutcome { get; set; }
    public string? SpecialistReport { get; set; }
    public string? FollowUpRecommendations { get; set; }
    public string? ReferralLetterHtml { get; set; }
    public string? BranchId { get; set; }
    public bool IsOutstanding { get; set; }
    public int DaysOutstanding { get; set; }
}

public class ReferralCommunicationDto
{
    public string Id { get; set; } = string.Empty;
    public string ReferralId { get; set; } = string.Empty;
    public string SenderType { get; set; } = "Referring Clinic";
    public string SenderName { get; set; } = string.Empty;
    public string MessageType { get; set; } = "General Note";
    public string Message { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public DateTime Timestamp { get; set; }
}

public class SpecialistDirectoryEntryDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Type { get; set; } = "External"; // Internal | External
    public string? FacilityName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string PreferredReferralMethod { get; set; } = "Secure Email";
    public bool IsActive { get; set; } = true;
    public int ActiveReferralsCount { get; set; }
}

public class ReferralOverviewSummaryDto
{
    public int TotalReferralsCount { get; set; }
    public int OutstandingReferralsCount { get; set; }
    public int UrgentReferralsCount { get; set; }
    public int AwaitingReportCount { get; set; }
    public int CompletedReferralsCount { get; set; }
    public int InternalReferralsCount { get; set; }
    public int ExternalReferralsCount { get; set; }
}

public class UpdateReferralStatusRequestDto
{
    public string Status { get; set; } = string.Empty;
    public string? AppointmentDate { get; set; }
    public string? AppointmentOutcome { get; set; }
    public string? SpecialistReport { get; set; }
    public string? FollowUpRecommendations { get; set; }
    public string? Notes { get; set; }
    public string? OperatorName { get; set; }
}

public class AddReferralCommunicationRequestDto
{
    public string ReferralId { get; set; } = string.Empty;
    public string SenderType { get; set; } = "Referring Clinic";
    public string SenderName { get; set; } = string.Empty;
    public string MessageType { get; set; } = "General Note";
    public string Message { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
}

#region Staff, Dentist, and Clinic Management DTOs

public class DentistProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string Title { get; set; } = "Dr.";
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Qualifications { get; set; } = string.Empty;
    public string? EducationDetailsJson { get; set; } = "[]";
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseAuthority { get; set; } = string.Empty;
    public string? LicenseExpiryDate { get; set; }
    public string LicenseStatus { get; set; } = "Active";
    public string Specialization { get; set; } = "General Dentistry";
    public string? SubSpecialtiesJson { get; set; } = "[]";
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string PrimaryBranchId { get; set; } = string.Empty;
    public string? PrimaryBranchName { get; set; }
    public string? AssignedBranchesJson { get; set; } = "[]";
    public string? WorkingDaysJson { get; set; } = "[]";
    public string? WorkingHoursJson { get; set; } = "[]";
    public string BreakStartTime { get; set; } = "13:00";
    public string BreakEndTime { get; set; } = "14:00";
    public int DefaultAppointmentDurationMinutes { get; set; } = 30;
    public string? TreatmentPermissionsJson { get; set; } = "[]";
    public decimal ConsultationFee { get; set; }
    public decimal FollowUpFee { get; set; }
    public decimal EmergencyFee { get; set; }
    public string CommissionType { get; set; } = "Percentage";
    public decimal CommissionRate { get; set; }
    public string? CommissionRulesJson { get; set; }
    public string AvailabilityStatus { get; set; } = "Available";
    public string? EmergencyContactJson { get; set; }
    public bool IsActive { get; set; } = true;
    public int CompletedTreatmentsCount { get; set; }
    public decimal MonthlyRevenueGenerated { get; set; }
}

public class CreateOrUpdateDentistProfileDto
{
    public string? UserId { get; set; }
    public string? EmployeeId { get; set; }
    public string Title { get; set; } = "Dr.";
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Qualifications { get; set; } = string.Empty;
    public string? EducationDetailsJson { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseAuthority { get; set; } = string.Empty;
    public string? LicenseExpiryDate { get; set; }
    public string LicenseStatus { get; set; } = "Active";
    public string Specialization { get; set; } = "General Dentistry";
    public string? SubSpecialtiesJson { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string PrimaryBranchId { get; set; } = string.Empty;
    public string? AssignedBranchesJson { get; set; }
    public string? WorkingDaysJson { get; set; }
    public string? WorkingHoursJson { get; set; }
    public string BreakStartTime { get; set; } = "13:00";
    public string BreakEndTime { get; set; } = "14:00";
    public int DefaultAppointmentDurationMinutes { get; set; } = 30;
    public string? TreatmentPermissionsJson { get; set; }
    public decimal ConsultationFee { get; set; }
    public decimal FollowUpFee { get; set; }
    public decimal EmergencyFee { get; set; }
    public string CommissionType { get; set; } = "Percentage";
    public decimal CommissionRate { get; set; } = 35.00m;
    public string? CommissionRulesJson { get; set; }
    public string AvailabilityStatus { get; set; } = "Available";
    public string? EmergencyContactJson { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateDentistAvailabilityDto
{
    public string AvailabilityStatus { get; set; } = "Available"; // Available | In Surgery | In Consultation | On Leave | Off-Duty | Inactive
    public string? Notes { get; set; }
}

public class StaffProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = "Unspecified";
    public string? DateOfBirth { get; set; }
    public string? NationalId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Department { get; set; } = "Clinical Support";
    public string Designation { get; set; } = string.Empty;
    public string Role { get; set; } = "Dental Nurse";
    public string EmploymentType { get; set; } = "Full-Time";
    public string HireDate { get; set; } = string.Empty;
    public string? TerminationDate { get; set; }
    public string PrimaryBranchId { get; set; } = string.Empty;
    public string? PrimaryBranchName { get; set; }
    public string? AssignedBranchesJson { get; set; } = "[]";
    public string? ReportingManagerId { get; set; }
    public string? ReportingManagerName { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelation { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal HourlyRate { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string Status { get; set; } = "Active";
    public string AccountAccessStatus { get; set; } = "Active";
    public int PendingLeavesCount { get; set; }
    public string? TodayAttendanceStatus { get; set; }
}

public class CreateOrUpdateStaffProfileDto
{
    public string? UserId { get; set; }
    public string? EmployeeNumber { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = "Unspecified";
    public string? DateOfBirth { get; set; }
    public string? NationalId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Department { get; set; } = "Clinical Support";
    public string Designation { get; set; } = string.Empty;
    public string Role { get; set; } = "Dental Nurse";
    public string EmploymentType { get; set; } = "Full-Time";
    public string HireDate { get; set; } = string.Empty;
    public string PrimaryBranchId { get; set; } = string.Empty;
    public string? AssignedBranchesJson { get; set; }
    public string? ReportingManagerId { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelation { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal HourlyRate { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string Status { get; set; } = "Active";
    public string AccountAccessStatus { get; set; } = "Active";
}

public class UpdateStaffAccountAccessDto
{
    public string AccountAccessStatus { get; set; } = "Active"; // Active | Suspended | Locked
    public string? Role { get; set; }
    public string? Reason { get; set; }
}

public class StaffWorkScheduleDto
{
    public string Id { get; set; } = string.Empty;
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = "Monday";
    public string ShiftName { get; set; } = "General Day Shift";
    public string StartTime { get; set; } = "08:30";
    public string EndTime { get; set; } = "17:00";
    public int BreakMinutes { get; set; } = 60;
    public bool IsWorkingDay { get; set; } = true;
    public string? EffectiveFrom { get; set; }
    public string? EffectiveTo { get; set; }
    public string? Notes { get; set; }
}

public class SaveStaffWorkScheduleDto
{
    public string? Id { get; set; }
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = "Monday";
    public string ShiftName { get; set; } = "General Day Shift";
    public string StartTime { get; set; } = "08:30";
    public string EndTime { get; set; } = "17:00";
    public int BreakMinutes { get; set; } = 60;
    public bool IsWorkingDay { get; set; } = true;
    public string? Notes { get; set; }
}

public class StaffLeaveDto
{
    public string Id { get; set; } = string.Empty;
    public string LeaveNumber { get; set; } = string.Empty;
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string LeaveType { get; set; } = "Annual";
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public int TotalDays { get; set; } = 1;
    public string Reason { get; set; } = string.Empty;
    public string? CoveringStaffId { get; set; }
    public string? CoveringStaffName { get; set; }
    public string Status { get; set; } = "Pending";
    public string? ApprovedByUserId { get; set; }
    public string? ApprovedByName { get; set; }
    public string? DecisionNotes { get; set; }
    public string AppliedDate { get; set; } = string.Empty;
    public string? DecisionDate { get; set; }
}

public class ApplyLeaveRequestDto
{
    public string StaffId { get; set; } = string.Empty;
    public string LeaveType { get; set; } = "Annual";
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public int TotalDays { get; set; } = 1;
    public string Reason { get; set; } = string.Empty;
    public string? CoveringStaffId { get; set; }
    public string? CoveringStaffName { get; set; }
    public string? BranchId { get; set; }
}

public class ReviewLeaveRequestDto
{
    public string Decision { get; set; } = "Approved"; // Approved | Rejected
    public string? DecisionNotes { get; set; }
    public string? ReviewerUserId { get; set; }
    public string? ReviewerName { get; set; }
}

public class StaffAttendanceDto
{
    public string Id { get; set; } = string.Empty;
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string? ClockInTime { get; set; }
    public string? ClockOutTime { get; set; }
    public decimal TotalHoursWorked { get; set; }
    public decimal OvertimeHours { get; set; }
    public int BreakMinutes { get; set; }
    public string Status { get; set; } = "Present";
    public string VerificationMethod { get; set; } = "Web Portal";
    public string? Notes { get; set; }
}

public class ClockInOutRequestDto
{
    public string StaffId { get; set; } = string.Empty;
    public string Action { get; set; } = "ClockIn"; // ClockIn | ClockOut
    public string? BranchId { get; set; }
    public string? Method { get; set; } = "Web Portal";
    public string? Notes { get; set; }
}

public class ManualAttendanceRequestDto
{
    public string StaffId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string? ClockInTime { get; set; }
    public string? ClockOutTime { get; set; }
    public decimal TotalHoursWorked { get; set; }
    public decimal OvertimeHours { get; set; }
    public int BreakMinutes { get; set; }
    public string Status { get; set; } = "Present";
    public string? BranchId { get; set; }
    public string? Notes { get; set; }
}

public class StaffPayrollDto
{
    public string Id { get; set; } = string.Empty;
    public string PayrollNumber { get; set; } = string.Empty;
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public int PayPeriodMonth { get; set; }
    public int PayPeriodYear { get; set; }
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public decimal BaseSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal TaxDeductions { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public string PaymentStatus { get; set; } = "Draft";
    public string PaymentMethod { get; set; } = "Bank Transfer";
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? PaymentDate { get; set; }
    public string? ApprovedBy { get; set; }
    public string? PayslipNotes { get; set; }
    public string? ItemsBreakdownJson { get; set; }
}

public class GeneratePayrollRequestDto
{
    public int Month { get; set; }
    public int Year { get; set; }
    public string? BranchId { get; set; }
    public string? GeneratedBy { get; set; }
}

public class UpdatePayrollStatusDto
{
    public string PaymentStatus { get; set; } = "Paid"; // Draft | Approved | Paid
    public string? PaymentMethod { get; set; }
    public string? PaymentDate { get; set; }
    public string? ApprovedBy { get; set; }
    public string? Notes { get; set; }
}

public class StaffDocumentDto
{
    public string Id { get; set; } = string.Empty;
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "Other";
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileSize { get; set; } = "1.2 MB";
    public string UploadedBy { get; set; } = string.Empty;
    public string UploadedAt { get; set; } = string.Empty;
    public string? ExpiryDate { get; set; }
    public bool IsConfidential { get; set; }
}

public class UploadStaffDocumentDto
{
    public string StaffId { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "Other";
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileSize { get; set; } = "1.5 MB";
    public string UploadedBy { get; set; } = string.Empty;
    public string? ExpiryDate { get; set; }
    public bool IsConfidential { get; set; }
}

public class StaffPerformanceReportDto
{
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int TotalAppointments { get; set; }
    public int CompletedTreatments { get; set; }
    public decimal TotalRevenueGenerated { get; set; }
    public decimal PunctualityRatePercentage { get; set; }
    public decimal TotalHoursLoggedThisMonth { get; set; }
    public int LeavesTakenThisYear { get; set; }
    public decimal PatientSatisfactionRating { get; set; } = 4.8m;
}

public class StaffOverviewSummaryDto
{
    public int TotalDentistsCount { get; set; }
    public int ActiveDentistsCount { get; set; }
    public int TotalStaffCount { get; set; }
    public int ActiveStaffCount { get; set; }
    public int PresentTodayCount { get; set; }
    public int OnLeaveTodayCount { get; set; }
    public int PendingLeavesCount { get; set; }
    public decimal TotalMonthlyPayroll { get; set; }
    public int UnpaidPayrollCount { get; set; }
    public int ExpiringLicensesCount { get; set; }
}

#endregion

#region Multi-Branch and Multi-Tenant Operations

public class BranchOperatingHourDto
{
    public string Day { get; set; } = string.Empty;
    public string OpenTime { get; set; } = "08:30";
    public string CloseTime { get; set; } = "17:30";
    public string BreakStart { get; set; } = "13:00";
    public string BreakEnd { get; set; } = "14:00";
    public bool IsClosed { get; set; }
    public bool EmergencyOnCall { get; set; }
}

public class BranchSettingsDto
{
    public string InvoicePrefix { get; set; } = "INV-";
    public string PatientPrefix { get; set; } = "PT-";
    public int AppointmentIntervalMinutes { get; set; } = 30;
    public decimal TaxRatePercentage { get; set; } = 8.0m;
    public bool AllowCrossBranchBooking { get; set; } = true;
    public decimal AutoApproveTransfersBelow { get; set; } = 50000.0m;
    public bool RequireCrossBranchVerification { get; set; } = false;
    public string ReceiptHeader { get; set; } = "Apex Dental Clinic";
    public string ReceiptFooter { get; set; } = "Thank you for choosing our dental services.";
}

public class CreateOrUpdateBranchDto
{
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string OperatingHours { get; set; } = string.Empty;
    public int ChairsCount { get; set; }
    public string? ManagerName { get; set; }
    public string? ManagerPhone { get; set; }
    public string? TaxRegistrationNumber { get; set; }
    public string Currency { get; set; } = "LKR";
    public string Timezone { get; set; } = "Asia/Colombo";
    public string Status { get; set; } = "Active";
    public List<BranchOperatingHourDto>? OperatingHoursSchedule { get; set; }
    public BranchSettingsDto? Settings { get; set; }
}

public class BranchPricingRuleDto
{
    public string Id { get; set; } = string.Empty;
    public string TenantId { get; set; } = "tenant-dentflow";
    public string BranchId { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public decimal BasePrice { get; set; }
    public decimal OverridePrice { get; set; }
    public string EffectiveFrom { get; set; } = string.Empty;
    public string? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

public class SaveBranchPricingRuleDto
{
    public string? Id { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public decimal BasePrice { get; set; }
    public decimal OverridePrice { get; set; }
    public string EffectiveFrom { get; set; } = string.Empty;
    public string? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

public class ResolvedProcedurePriceDto
{
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }
    public bool HasBranchOverride { get; set; }
    public string? OverrideRuleId { get; set; }
    public string? OverrideNotes { get; set; }
}

public class StockTransferItemDto
{
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? BatchNumber { get; set; }
    public string? ExpiryDate { get; set; }
    public int Quantity { get; set; }
    public string Unit { get; set; } = "Piece";
    public decimal CostPrice { get; set; }
}

public class StockTransferDto
{
    public string Id { get; set; } = string.Empty;
    public string TenantId { get; set; } = "tenant-dentflow";
    public string TransferNumber { get; set; } = string.Empty;
    public string SourceBranchId { get; set; } = string.Empty;
    public string SourceBranchName { get; set; } = string.Empty;
    public string DestinationBranchId { get; set; } = string.Empty;
    public string DestinationBranchName { get; set; } = string.Empty;
    public string RequestDate { get; set; } = string.Empty;
    public string? DispatchDate { get; set; }
    public string? ReceivedDate { get; set; }
    public string Status { get; set; } = "Requested";
    public string RequestedBy { get; set; } = string.Empty;
    public string? ApprovedBy { get; set; }
    public string? DispatchedBy { get; set; }
    public string? ReceivedBy { get; set; }
    public string ItemsJson { get; set; } = "[]";
    public List<StockTransferItemDto> Items { get; set; } = new();
    public decimal TotalValue { get; set; }
    public string? TrackingNumber { get; set; }
    public string? Notes { get; set; }
}

public class CreateStockTransferRequestDto
{
    public string SourceBranchId { get; set; } = string.Empty;
    public string DestinationBranchId { get; set; } = string.Empty;
    public string RequestedBy { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<StockTransferItemDto> Items { get; set; } = new();
}

public class UpdateStockTransferStatusDto
{
    public string Status { get; set; } = string.Empty; // Approved | Dispatched | Received | Cancelled | Rejected
    public string ActionBy { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }
    public string? Notes { get; set; }
}

public class CrossBranchAccessLogDto
{
    public string Id { get; set; } = string.Empty;
    public string TenantId { get; set; } = "tenant-dentflow";
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string HomeBranchId { get; set; } = string.Empty;
    public string AccessingBranchId { get; set; } = string.Empty;
    public string AccessingBranchName { get; set; } = string.Empty;
    public string AccessedByUserId { get; set; } = string.Empty;
    public string AccessedByUserName { get; set; } = string.Empty;
    public string AccessedByUserRole { get; set; } = string.Empty;
    public string AccessReason { get; set; } = string.Empty;
    public DateTime AccessTimestamp { get; set; }
    public string ClinicalModulesViewed { get; set; } = string.Empty;
}

public class LogCrossBranchAccessRequestDto
{
    public string PatientId { get; set; } = string.Empty;
    public string AccessingBranchId { get; set; } = string.Empty;
    public string AccessReason { get; set; } = string.Empty;
    public string ClinicalModulesViewed { get; set; } = string.Empty;
}

public class BranchPerformanceItemDto
{
    public string BranchId { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public string ManagerName { get; set; } = string.Empty;
    public int ChairsCount { get; set; }
    public int DentistsCount { get; set; }
    public int StaffCount { get; set; }
    public int ActivePatientsCount { get; set; }
    public int AppointmentsCount { get; set; }
    public int CompletedEncountersCount { get; set; }
    public decimal TotalBilledRevenue { get; set; }
    public decimal TotalCollectedRevenue { get; set; }
    public decimal TotalOutstandingDebt { get; set; }
    public decimal CollectionRatePercentage { get; set; }
    public decimal ChairUtilizationPercentage { get; set; }
    public decimal InventoryStockValue { get; set; }
    public int LowStockAlertsCount { get; set; }
    public int ActiveTransfersCount { get; set; }
}

public class ConsolidatedBranchPerformanceDto
{
    public List<BranchPerformanceItemDto> Branches { get; set; } = new();
    public int TotalActiveBranches { get; set; }
    public int TotalDentalChairs { get; set; }
    public int TotalDentists { get; set; }
    public int TotalStaffMembers { get; set; }
    public decimal AggregateRevenueBilled { get; set; }
    public decimal AggregateRevenueCollected { get; set; }
    public decimal AggregateOutstandingBalance { get; set; }
    public decimal OverallCollectionRatePercentage { get; set; }
    public decimal OverallChairUtilizationRate { get; set; }
    public string TopPerformingBranchName { get; set; } = string.Empty;
    public decimal TopBranchRevenue { get; set; }
    public int TotalSystemAppointments { get; set; }
    public int TotalCrossBranchAccessesLogged { get; set; }
}

#endregion

#region Reports and Business Analytics

public class ReportFilterDto
{
    public string? StartDate { get; set; } // YYYY-MM-DD
    public string? EndDate { get; set; } // YYYY-MM-DD
    public string? BranchId { get; set; }
    public string? DentistId { get; set; }
    public string? Category { get; set; }
    public string? Status { get; set; }
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class ReportExportRequestDto
{
    public string ReportType { get; set; } = string.Empty; // Patients | Appointments | Clinical | Financial | Inventory
    public string Format { get; set; } = "CSV"; // CSV | Excel | PDF
    public string ExportFormat { get => Format; set => Format = value; }
    public ReportFilterDto Filter { get; set; } = new();
    public string OperatorName { get; set; } = "Clinic Administrator";
    public string OperatorRole { get; set; } = "Clinic Owner";
}

public class ExportResultDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "text/csv";
    public string FileContentBase64 { get; set; } = string.Empty;
    public string Base64Content { get => FileContentBase64; set => FileContentBase64 = value; }
    public int RecordsCount { get; set; }
    public int RecordCount { get => RecordsCount; set => RecordsCount = value; }
    public string ExportedAt { get; set; } = string.Empty;
}

// 1. Patient Reports DTOs
public class DateCountPointDto
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CategoryCountDto
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Percentage { get; set; }
    public decimal Amount { get; set; }
    public decimal TotalAmount { get => Amount; set => Amount = value; }
}

public class PatientDemographicsDto
{
    public List<CategoryCountDto> AgeGroups { get; set; } = new();
    public List<CategoryCountDto> GenderBreakdown { get; set; } = new();
    public List<CategoryCountDto> CityDistribution { get; set; } = new();
}

public class PatientRetentionDto
{
    public int FirstTimePatients { get; set; }
    public int ReturningPatients { get; set; }
    public decimal RetentionRatePercentage { get; set; }
}

public class PatientReportRowDto
{
    public string PatientNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string RegistrationDate { get; set; } = string.Empty;
    public string ReferralSource { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TotalVisits { get; set; }
    public decimal OutstandingBalance { get; set; }
}

public class PatientAnalyticsReportDto
{
    public int TotalPatients { get; set; }
    public int NewRegistrationsCount { get; set; }
    public int ActivePatientsCount { get; set; }
    public int InactivePatientsCount { get; set; }
    public List<DateCountPointDto> RegistrationsTrend { get; set; } = new();
    public PatientDemographicsDto Demographics { get; set; } = new();
    public PatientRetentionDto Retention { get; set; } = new();
    public List<CategoryCountDto> ReferralSources { get; set; } = new();
    public List<PatientReportRowDto> Patients { get; set; } = new();
}

// 2. Appointment Reports DTOs
public class AppointmentScheduleItemDto
{
    public string Id { get; set; } = string.Empty;
    public string AppointmentNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string ChairName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = "Routine";
    public string Procedure { get; set; } = string.Empty;
}

public class DentistUtilizationItemDto
{
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int TotalAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public int BookedHours { get; set; }
    public int AvailableHours { get; set; }
    public decimal TotalScheduledHours { get; set; }
    public decimal CompletedHours { get; set; }
    public decimal UtilizationPercentage { get; set; }
    public decimal UtilizationRatePercentage { get => UtilizationPercentage; set => UtilizationPercentage = value; }
}

public class ChairUtilizationItemDto
{
    public string ChairId { get; set; } = string.Empty;
    public string ChairName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int TotalAppointments { get; set; }
    public int OccupiedHours { get; set; }
    public int CapacityHours { get; set; }
    public decimal TotalOccupiedHours { get; set; }
    public decimal UtilizationPercentage { get; set; }
    public decimal UtilizationRatePercentage { get => UtilizationPercentage; set => UtilizationPercentage = value; }
}

public class AppointmentAnalyticsReportDto
{
    public int TotalAppointments { get; set; }
    public int CompletedCount { get; set; }
    public decimal CompletedRatePercentage { get; set; }
    public int CancelledCount { get; set; }
    public decimal CancellationRatePercentage { get; set; }
    public int NoShowCount { get; set; }
    public decimal NoShowRatePercentage { get; set; }
    public int InChairCount { get; set; }
    public int ScheduledCount { get; set; }
    public decimal AverageWaitingTimeMinutes { get; set; }
    public List<AppointmentScheduleItemDto> DailySchedule { get; set; } = new();
    public List<CategoryCountDto> CancellationReasons { get; set; } = new();
    public List<DentistUtilizationItemDto> DentistUtilization { get; set; } = new();
    public List<ChairUtilizationItemDto> ChairUtilization { get; set; } = new();
}

// 3. Clinical Reports DTOs
public class ProcedureBreakdownDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalBilledAmount { get; set; }
}

public class TreatmentPlanStatusSummaryDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalValue { get; set; }
    public decimal PatientDue { get; set; }
}

public class OutstandingTreatmentPlanItemDto
{
    public string PlanId { get; set; } = string.Empty;
    public string PlanNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalCost { get; set; }
    public decimal TotalPatientDue { get; set; }
    public string CreatedDate { get; set; } = string.Empty;
    public int AgeInDays { get; set; }
}

public class FollowUpCompletionSummaryDto
{
    public int TotalRecallsScheduled { get; set; }
    public int CompletedAppointmentsCount { get; set; }
    public int PendingRecallsCount { get; set; }
    public decimal CompletionRatePercentage { get; set; }
}

public class ReferralOutcomeSummaryDto
{
    public int TotalReferrals { get; set; }
    public int CompletedReferrals { get; set; }
    public int PendingReferrals { get; set; }
    public int SpecialistReportsReceived { get; set; }
    public decimal ResolutionRatePercentage { get; set; }
}

public class ClinicalAnalyticsReportDto
{
    public int TotalProceduresPerformed { get; set; }
    public int TotalCompletedEncounters { get; set; }
    public int TotalTreatmentPlansCount { get; set; }
    public decimal TotalTreatmentValuePipeline { get; set; }
    public List<ProcedureBreakdownDto> ProceduresPerformed { get; set; } = new();
    public List<TreatmentPlanStatusSummaryDto> TreatmentPlansByStatus { get; set; } = new();
    public List<OutstandingTreatmentPlanItemDto> OutstandingTreatmentPlans { get; set; } = new();
    public List<CategoryCountDto> ProcedureCategories { get; set; } = new();
    public FollowUpCompletionSummaryDto FollowUpCompletion { get; set; } = new();
    public ReferralOutcomeSummaryDto ReferralOutcomes { get; set; } = new();
}

// 4. Financial Reports DTOs
public class DailyRevenuePointDto
{
    public string Date { get; set; } = string.Empty;
    public decimal InvoicedAmount { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal RefundsAmount { get; set; }
    public decimal NetRevenue { get; set; }
}

public class DentistRevenueItemDto
{
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public int EncountersCount { get; set; }
    public decimal TotalInvoiced { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal EstimatedCommission { get; set; }
}

public class BranchRevenueItemDto
{
    public string BranchId { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public decimal TotalInvoiced { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal OutstandingReceivables { get; set; }
    public decimal CollectionRatePercentage { get; set; }
}

public class ProcedureRevenueItemDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int VolumeCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class PaymentMethodBreakdownDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int TransactionsCount { get; set; }
    public decimal Percentage { get; set; }
}

public class OutstandingAgingSummaryDto
{
    public decimal Current0To30 { get; set; }
    public decimal Aging31To60 { get; set; }
    public decimal Aging61To90 { get; set; }
    public decimal Aging90Plus { get; set; }
    public decimal TotalOutstanding { get; set; }
}

public class RefundTransactionItemDto
{
    public string ReceiptNumber { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Date { get; set; } = string.Empty;
    public string RefundReason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
}

public class DiscountReportItemDto
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public decimal InvoiceTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public string DiscountType { get; set; } = "Fixed";
    public string DiscountReason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}

public class CashierClosingSummaryDto
{
    public string Date { get; set; } = string.Empty;
    public string CashierName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public decimal CashCollected { get; set; }
    public decimal CardCollected { get; set; }
    public decimal BankTransferCollected { get; set; }
    public decimal InsuranceCollected { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal RefundsIssued { get; set; }
    public decimal NetCashInDrawer { get; set; }
    public string Status { get; set; } = "Balanced";
}

public class FinancialAnalyticsReportDto
{
    public decimal TotalInvoicedRevenue { get; set; }
    public decimal TotalCollectedPayments { get; set; }
    public decimal TotalRefunds { get; set; }
    public decimal TotalDiscountsGranted { get; set; }
    public decimal NetCashFlow { get; set; }
    public decimal TotalOutstandingReceivables { get; set; }
    public decimal TotalInsuranceReceivables { get; set; }
    public List<DailyRevenuePointDto> RevenueByDate { get; set; } = new();
    public List<DentistRevenueItemDto> RevenueByDentist { get; set; } = new();
    public List<BranchRevenueItemDto> RevenueByBranch { get; set; } = new();
    public List<ProcedureRevenueItemDto> RevenueByProcedure { get; set; } = new();
    public List<PaymentMethodBreakdownDto> PaymentMethods { get; set; } = new();
    public OutstandingAgingSummaryDto OutstandingAging { get; set; } = new();
    public List<RefundTransactionItemDto> RefundsAndCreditNotes { get; set; } = new();
    public List<DiscountReportItemDto> DiscountsSummary { get; set; } = new();
    public List<CashierClosingSummaryDto> CashierClosingSummaries { get; set; } = new();
}

// 5. Inventory Reports DTOs
public class InventoryStockReportItemDto
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public string Unit { get; set; } = string.Empty;
    public int MinStockLevel { get; set; }
    public decimal CostPrice { get; set; }
    public decimal Valuation { get; set; }
    public string Status { get; set; } = "Normal";
}

public class StockMovementLedgerItemDto
{
    public string Date { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public decimal QuantityDelta { get; set; }
    public decimal BalanceAfter { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
}

public class ExpiringProductItemDto
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public string ExpiryDate { get; set; } = string.Empty;
    public int DaysUntilExpiry { get; set; }
    public decimal CurrentStock { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public decimal ValueAtRisk { get; set; }
}

public class PurchaseHistoryItemDto
{
    public string OrderNumber { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string OrderDate { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ExpectedDeliveryDate { get; set; }
    public string? ActualDeliveryDate { get; set; }
}

public class MaterialConsumptionItemDto
{
    public string ItemName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal TotalQuantityUsed { get; set; }
    public int EncountersCount { get; set; }
    public decimal TotalCost { get; set; }
}

public class SupplierPerformanceItemDto
{
    public string SupplierName { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public int CompletedOrders { get; set; }
    public decimal OnTimeDeliveryRatePercentage { get; set; }
    public decimal TotalSpend { get; set; }
}

public class InventoryCategoryBreakdownDto
{
    public string Category { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public decimal TotalValuation { get; set; }
    public decimal PercentageOfTotal { get; set; }
}

public class InventoryAnalyticsReportDto
{
    public int TotalStockItemsCount { get; set; }
    public decimal TotalInventoryValuation { get; set; }
    public int LowStockItemsCount { get; set; }
    public int ExpiringWithin60DaysCount { get; set; }
    public int ExpiredItemsCount { get; set; }
    public List<InventoryStockReportItemDto> CurrentStockList { get; set; } = new();
    public List<StockMovementLedgerItemDto> StockMovementLedger { get; set; } = new();
    public List<InventoryStockReportItemDto> LowStockProducts { get; set; } = new();
    public List<ExpiringProductItemDto> ExpiringProducts { get; set; } = new();
    public List<ExpiringProductItemDto> ExpiredStock { get; set; } = new();
    public List<PurchaseHistoryItemDto> PurchaseHistory { get; set; } = new();
    public List<MaterialConsumptionItemDto> MaterialConsumption { get; set; } = new();
    public List<SupplierPerformanceItemDto> SupplierPerformance { get; set; } = new();
    public List<InventoryCategoryBreakdownDto> CategoryValuation { get; set; } = new();
}

#endregion

#region Notifications & Communication Center DTOs

public class NotificationMessageDto
{
    public string Id { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? SecureDetailsJson { get; set; }
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? RecipientUserId { get; set; }
    public string? RecipientUserName { get; set; }
    public string? RecipientPhone { get; set; }
    public string? RecipientEmail { get; set; }
    public string? TargetRole { get; set; }
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public List<string> Channels { get; set; } = new();
    public string Priority { get; set; } = "Normal";
    public string Status { get; set; } = "Pending";
    public bool IsRead { get; set; }
    public string? ReadAtUtc { get; set; }
    public string? DeliveredAtUtc { get; set; }
    public string? RelatedEntityType { get; set; }
    public string? RelatedEntityId { get; set; }
    public bool IsSanitized { get; set; } = true;
    public string CreatedBy { get; set; } = "System";
    public string CreatedAtUtc { get; set; } = string.Empty;
    public List<NotificationDeliveryLogDto> DeliveryLogs { get; set; } = new();
}

public class NotificationDeliveryLogDto
{
    public string Id { get; set; } = string.Empty;
    public string NotificationMessageKey { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Channel { get; set; } = "InApp";
    public string Recipient { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string Status { get; set; } = "Queued";
    public int AttemptCount { get; set; } = 1;
    public int MaxRetries { get; set; } = 3;
    public string? NextRetryUtc { get; set; }
    public string? SentAtUtc { get; set; }
    public string? DeliveredAtUtc { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ProviderMessageId { get; set; }
    public string? ResponsePayload { get; set; }
    public bool IsSanitized { get; set; } = true;
    public string CreatedAt { get; set; } = string.Empty;
}

public class NotificationTemplateDto
{
    public string Id { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Channel { get; set; } = "All";
    public string Name { get; set; } = string.Empty;
    public string SubjectTemplate { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public string SanitizedBodyTemplate { get; set; } = string.Empty;
    public bool ContainsSensitiveDataWarning { get; set; }
    public bool IsActive { get; set; } = true;
    public string LastUpdatedBy { get; set; } = "System";
    public string LastUpdatedAt { get; set; } = string.Empty;
}

public class UserNotificationPreferenceDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserType { get; set; } = "Staff";
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool InAppEnabled { get; set; } = true;
    public bool EmailEnabled { get; set; } = true;
    public bool SmsEnabled { get; set; } = true;
    public bool WhatsAppEnabled { get; set; } = true;
    public bool DoNotDisturbEnabled { get; set; }
    public string? DoNotDisturbStart { get; set; } = "21:00";
    public string? DoNotDisturbEnd { get; set; } = "08:00";
    public Dictionary<string, bool> EventSettings { get; set; } = new();
    public bool OptOutPromotional { get; set; }
    public string? ConsentRecordedDate { get; set; }
    public string LastUpdatedAt { get; set; } = string.Empty;
}

public class DispatchNotificationRequestDto
{
    public string Event { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? CustomMessage { get; set; }
    public string? PatientId { get; set; }
    public string? RecipientUserId { get; set; }
    public string? TargetRole { get; set; }
    public string? BranchId { get; set; }
    public List<string>? Channels { get; set; }
    public string Priority { get; set; } = "Normal";
    public string? RelatedEntityType { get; set; }
    public string? RelatedEntityId { get; set; }
    public Dictionary<string, string> Parameters { get; set; } = new();
    public string? ClinicalDetails { get; set; }
}

public class NotificationFilterDto
{
    public string? UserId { get; set; }
    public string? TargetRole { get; set; }
    public string? BranchId { get; set; }
    public string? Channel { get; set; }
    public string? Event { get; set; }
    public string? Status { get; set; }
    public bool? IsRead { get; set; }
    public string? Search { get; set; }
    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class NotificationProviderStatusDto
{
    public string Channel { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string Status { get; set; } = "Operational";
    public int LatencyMs { get; set; }
    public int TotalSentToday { get; set; }
    public decimal SuccessRate { get; set; }
    public string LastHeartbeat { get; set; } = string.Empty;
}

public class NotificationOverviewStatsDto
{
    public int TotalDispatched { get; set; }
    public int UnreadInAppCount { get; set; }
    public decimal DeliverySuccessRatePercent { get; set; }
    public int PendingRetryCount { get; set; }
    public int DispatchedToday { get; set; }
    public Dictionary<string, int> ChannelBreakdown { get; set; } = new();
    public Dictionary<string, int> EventBreakdown { get; set; } = new();
    public List<NotificationProviderStatusDto> ProviderStatus { get; set; } = new();
}

public class RetryDeliveryResultDto
{
    public string LogId { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int AttemptCount { get; set; }
    public string? NextRetryUtc { get; set; }
}

public class NotificationEventDefinitionDto
{
    public string EventKey { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Appointments, Clinical, Inventory, Billing, Operations
    public string DefaultTargetRole { get; set; } = string.Empty;
    public List<string> SupportedChannels { get; set; } = new();
    public bool ContainsPhiRisk { get; set; }
    public string Description { get; set; } = string.Empty;
}

#endregion

#region Consent, Compliance & Clinical Safety DTOs

public class ConsentFormTemplateDto
{
    public string Id { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FormCode { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Language { get; set; } = "en";
    public string Summary { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public string RiskDisclosures { get; set; } = string.Empty;
    public string AlternativeTreatments { get; set; } = string.Empty;
    public string StatutoryNotice { get; set; } = string.Empty;
    public bool RequiresGuardianForMinors { get; set; } = true;
    public int DefaultRetentionYears { get; set; } = 10;
    public bool IsMandatory { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string EffectiveDate { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}

public class PatientConsentRecordDto
{
    public string Id { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public string FormVersion { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? SpecificProcedureName { get; set; }
    public string? ToothOrSite { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // Granted, Withdrawn, Expired, Superseded
    public string GrantedDateTime { get; set; } = string.Empty;
    public string? ExpiryDateTime { get; set; }
    public string RetentionUntilDateTime { get; set; } = string.Empty;
    public string RetentionStatus { get; set; } = string.Empty;
    public bool LegalHold { get; set; }
    public string? LegalHoldReason { get; set; }

    // Signatory
    public bool IsMinor { get; set; }
    public int PatientAgeAtConsent { get; set; }
    public string SignerType { get; set; } = string.Empty;
    public string SignerName { get; set; } = string.Empty;
    public string? GuardianName { get; set; }
    public string? GuardianRelationship { get; set; }
    public string? GuardianIdNumber { get; set; }
    public string? GuardianPhone { get; set; }

    // Signatures
    public string? SignatureData { get; set; }
    public string SignatureType { get; set; } = string.Empty;
    public string? SignerIpAddress { get; set; }
    public string? SignerDeviceInfo { get; set; }
    public bool ConfirmedUnderstanding { get; set; }
    public bool CopyProvidedToPatient { get; set; }

    // Witness
    public string WitnessStaffName { get; set; } = string.Empty;
    public string WitnessStaffRole { get; set; } = string.Empty;
    public string? WitnessStaffLicense { get; set; }
    public string? ClinicalNotes { get; set; }

    // Withdrawal
    public string? WithdrawalDateTime { get; set; }
    public string? WithdrawalReason { get; set; }
    public string? WithdrawnBy { get; set; }
    public string? WithdrawalAcknowledgedByStaff { get; set; }
    public string? WithdrawalClinicalImpactNotes { get; set; }

    // Compliance notices
    public string JurisdictionLegalNotice { get; set; } = string.Empty;
    public string ComplianceDisclaimer { get; set; } = string.Empty;
}

public class ConsentAuditEntryDto
{
    public string Id { get; set; } = string.Empty;
    public string ConsentRecordId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string Details { get; set; } = string.Empty;
}

public class CreateConsentRecordRequest
{
    public string BranchId { get; set; } = "b-central";
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public string Category { get; set; } = "GeneralTreatment";
    public string Title { get; set; } = string.Empty;
    public string? SpecificProcedureName { get; set; }
    public string? ToothOrSite { get; set; }
    public string Scope { get; set; } = "PerProcedure"; // GeneralCare, PerProcedure, PerVisit, Annual
    public bool IsMinor { get; set; }
    public int PatientAgeAtConsent { get; set; } = 25;
    public string SignerType { get; set; } = "Patient"; // Patient, Guardian, AuthorizedRepresentative
    public string SignerName { get; set; } = string.Empty;
    public string? GuardianName { get; set; }
    public string? GuardianRelationship { get; set; }
    public string? GuardianIdNumber { get; set; }
    public string? GuardianPhone { get; set; }
    public string? SignatureData { get; set; }
    public string SignatureType { get; set; } = "DigitalCanvas";
    public string? SignerIpAddress { get; set; }
    public string? SignerDeviceInfo { get; set; }
    public bool ConfirmedUnderstanding { get; set; } = true;
    public bool CopyProvidedToPatient { get; set; } = true;
    public string WitnessStaffName { get; set; } = string.Empty;
    public string WitnessStaffRole { get; set; } = "Dentist";
    public string? WitnessStaffLicense { get; set; }
    public string? ClinicalNotes { get; set; }
    public int RetentionYearsOverride { get; set; } = 0;
}

public class WithdrawConsentRequest
{
    public string WithdrawalReason { get; set; } = string.Empty;
    public string WithdrawnBy { get; set; } = string.Empty;
    public string AcknowledgedByStaff { get; set; } = string.Empty;
    public string? ClinicalImpactNotes { get; set; }
}

public class LegalHoldRequest
{
    public bool Enable { get; set; } = true;
    public string Reason { get; set; } = string.Empty;
}

public class SaveConsentTemplateRequest
{
    public string? Id { get; set; }
    public string Category { get; set; } = "GeneralTreatment";
    public string Title { get; set; } = string.Empty;
    public string FormCode { get; set; } = string.Empty;
    public string Version { get; set; } = "v1.0";
    public string Language { get; set; } = "en";
    public string Summary { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public string RiskDisclosures { get; set; } = string.Empty;
    public string AlternativeTreatments { get; set; } = string.Empty;
    public string StatutoryNotice { get; set; } = string.Empty;
    public bool RequiresGuardianForMinors { get; set; } = true;
    public int DefaultRetentionYears { get; set; } = 10;
    public bool IsMandatory { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

public class ComplianceStandardItemDto
{
    public string StandardCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Jurisdiction { get; set; } = "Sri Lanka";
    public string Authority { get; set; } = string.Empty;
    public string Status { get; set; } = "Operational";
    public string RequirementsSummary { get; set; } = string.Empty;
    public List<string> ImplementedSafeguards { get; set; } = new();
    public string LegalCitation { get; set; } = string.Empty;
}

public class RetentionScheduleItemDto
{
    public string RecordType { get; set; } = string.Empty;
    public string TargetCohort { get; set; } = string.Empty;
    public int MinimumYears { get; set; }
    public string RuleDescription { get; set; } = string.Empty;
    public string LegalBasis { get; set; } = string.Empty;
    public int ActiveRecordsCount { get; set; }
    public int LegalHoldCount { get; set; }
}

public class ConsentComplianceOverviewDto
{
    public int TotalConsentRecords { get; set; }
    public int ActiveGrantedConsents { get; set; }
    public int WithdrawnConsents { get; set; }
    public int MinorGuardianConsents { get; set; }
    public int UnderLegalHold { get; set; }
    public int TemplatesCount { get; set; }
    public Dictionary<string, int> CategoryBreakdown { get; set; } = new();
    public List<ComplianceStandardItemDto> Standards { get; set; } = new();
    public List<RetentionScheduleItemDto> RetentionSchedules { get; set; } = new();
    public string MandatoryDisclaimer { get; set; } = "Notice: Automated consent management workflows reflect jurisdiction-specific privacy (Sri Lanka PDPA No. 9 of 2022) and clinical safety protocols. Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment.";
}

#endregion

#region Settings and Configuration DTOs

public class ClinicSettingsDto
{
    public string ClinicName { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string RegistrationInformation { get; set; } = string.Empty;
    public string TaxRegistrationNumber { get; set; } = string.Empty;
    public string Timezone { get; set; } = "Asia/Colombo";
    public string Currency { get; set; } = "LKR";
    public string CurrencySymbol { get; set; } = "Rs.";
    public string DateFormat { get; set; } = "DD/MM/YYYY";
    public string TimeFormat { get; set; } = "12-hour";
    public string PatientPrefix { get; set; } = "PT-";
    public int PatientNextNumber { get; set; } = 1001;
    public string InvoicePrefix { get; set; } = "INV-2026-";
    public int InvoiceNextNumber { get; set; } = 1001;
    public string ReceiptPrefix { get; set; } = "RCT-";
    public int ReceiptNextNumber { get; set; } = 1001;
}

public class DentalChartSettingsDto
{
    public bool ShowMixedDentition { get; set; } = false;
    public string DefaultChartMode { get; set; } = "Adult"; // Adult, Pediatric
    public int HighlightPeriodontalPocketsAboveMm { get; set; } = 4;
    public bool ShowRootCanalFillingShading { get; set; } = true;
    public string ColorBleedingOnProbing { get; set; } = "#e11d48";
}

public class ProcedureCatalogItemDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal DefaultFee { get; set; }
    public int DurationMinutes { get; set; } = 30;
    public bool IsCommon { get; set; } = true;
    public bool IsActive { get; set; } = true;
}

public class DiagnosisCatalogItemDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = "Low";
}

public class ClinicalTemplateItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ContentText { get; set; } = string.Empty;
}

public class MedicalHistoryQuestionDto
{
    public string Id { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string Category { get; set; } = "Cardiovascular";
    public bool RequiresDetails { get; set; } = true;
    public string AlertSeverity { get; set; } = "High";
    public bool IsActive { get; set; } = true;
}

public class PrescriptionTemplateItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string DrugName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
}

public class RecallIntervalItemDto
{
    public string Name { get; set; } = string.Empty;
    public int IntervalMonths { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

public class ClinicalConfigurationDto
{
    public string ToothNumberingSystem { get; set; } = "FDI";
    public DentalChartSettingsDto DentalChartSettings { get; set; } = new();
    public List<string> TreatmentCategories { get; set; } = new();
    public List<ProcedureCatalogItemDto> ProcedureCatalog { get; set; } = new();
    public List<DiagnosisCatalogItemDto> DiagnosisCatalog { get; set; } = new();
    public List<ClinicalTemplateItemDto> ClinicalTemplates { get; set; } = new();
    public List<MedicalHistoryQuestionDto> MedicalHistoryQuestions { get; set; } = new();
    public List<PrescriptionTemplateItemDto> PrescriptionTemplates { get; set; } = new();
    public List<RecallIntervalItemDto> RecallIntervals { get; set; } = new();
}

public class PriceListItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal MarkupPercent { get; set; }
    public bool IsDefault { get; set; }
    public string EffectiveDate { get; set; } = string.Empty;
}

public class DiscountRuleDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Percentage";
    public decimal Value { get; set; }
    public decimal MaxCashierDiscountPercent { get; set; } = 10;
    public decimal RequiresApprovalAbove { get; set; } = 5000;
}

public class TaxRuleDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal RatePercent { get; set; }
    public bool IsInclusive { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PaymentMethodConfigDto
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;
    public decimal SurchargePercent { get; set; }
    public bool RequiresReference { get; set; }
}

public class RefundApprovalRulesDto
{
    public decimal AutoApproveBelowAmount { get; set; } = 2500;
    public decimal RequireManagerApprovalAbove { get; set; } = 10000;
    public bool RequireDualSignoffForCash { get; set; } = true;
    public int MaxRefundWindowDays { get; set; } = 30;
}

public class InvoiceTemplateDto
{
    public string HeaderLogoUrl { get; set; } = string.Empty;
    public string BankName { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolderName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string SwiftCode { get; set; } = string.Empty;
    public string TermsAndConditions { get; set; } = string.Empty;
    public int DefaultPaymentDueDays { get; set; } = 0;
}

public class InsuranceProviderConfigDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string PayerId { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string PortalUrl { get; set; } = string.Empty;
    public bool IsPayerApiEnabled { get; set; }
}

public class PaymentGatewayConfigDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Provider { get; set; } = "PayHere";
    public bool IsEnabled { get; set; } = true;
    public bool IsSandbox { get; set; } = true;
    public string MerchantId { get; set; } = string.Empty;
    public string MaskedApiKey { get; set; } = string.Empty;
}

public class FinancialConfigurationDto
{
    public List<PriceListItemDto> PriceLists { get; set; } = new();
    public List<DiscountRuleDto> Discounts { get; set; } = new();
    public List<TaxRuleDto> Taxes { get; set; } = new();
    public List<PaymentMethodConfigDto> PaymentMethods { get; set; } = new();
    public RefundApprovalRulesDto RefundApprovalRules { get; set; } = new();
    public InvoiceTemplateDto InvoiceTemplate { get; set; } = new();
    public List<InsuranceProviderConfigDto> InsuranceProviders { get; set; } = new();
    public List<PaymentGatewayConfigDto> PaymentGateways { get; set; } = new();
}

public class EmailConfigDto
{
    public string SmtpHost { get; set; } = "smtp.sendgrid.net";
    public int SmtpPort { get; set; } = 587;
    public string SenderName { get; set; } = "DentFlow Clinic";
    public string SenderEmail { get; set; } = "notifications@dentflow.clinic";
    public bool UseTls { get; set; } = true;
    public bool IsConfigured { get; set; } = true;
}

public class SmsConfigDto
{
    public string Provider { get; set; } = "Twilio / Infobip";
    public string SenderId { get; set; } = "DENTFLOW";
    public string MaskedApiToken { get; set; } = "tw_tok_****_9812";
    public bool IsConfigured { get; set; } = true;
}

public class WhatsAppConfigDto
{
    public string Provider { get; set; } = "Meta Business Cloud API";
    public string PhoneNumberId { get; set; } = "1098412894129";
    public string BusinessAccountId { get; set; } = "7412894129481";
    public bool IsConfigured { get; set; } = true;
}

public class FileStorageConfigDto
{
    public string Provider { get; set; } = "LocalSecureStorage";
    public int MaxUploadMb { get; set; } = 50;
    public List<string> AllowedExtensions { get; set; } = new();
    public string StorageBasePath { get; set; } = "C:\\DentFlowData\\Storage";
}

public class AuditRetentionConfigDto
{
    public int RetentionYears { get; set; } = 10;
    public bool TamperEvidentChecksumsEnabled { get; set; } = true;
    public string AutoArchivalSchedule { get; set; } = "Monthly on 1st";
}

public class BackupConfigDto
{
    public bool AutoBackupEnabled { get; set; } = true;
    public string BackupScheduleCron { get; set; } = "0 2 * * * (Daily at 02:00 AM)";
    public int RetentionDays { get; set; } = 30;
    public string LastBackupDate { get; set; } = string.Empty;
    public string BackupDestination { get; set; } = "Encrypted Local & Offsite S3 Bucket";
}

public class IntegrationCredentialItemDto
{
    public string ServiceName { get; set; } = string.Empty;
    public string MaskedKey { get; set; } = string.Empty;
    public string LastRotatedDate { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
}

public class SystemConfigurationDto
{
    public EmailConfigDto EmailConfiguration { get; set; } = new();
    public SmsConfigDto SmsConfiguration { get; set; } = new();
    public WhatsAppConfigDto WhatsAppConfiguration { get; set; } = new();
    public FileStorageConfigDto FileStorage { get; set; } = new();
    public AuditRetentionConfigDto AuditRetention { get; set; } = new();
    public BackupConfigDto BackupConfiguration { get; set; } = new();
    public List<IntegrationCredentialItemDto> IntegrationCredentials { get; set; } = new();
    public Dictionary<string, bool> FeatureFlags { get; set; } = new();
}

public class RolePermissionsMatrixDto
{
    public List<string> Roles { get; set; } = new();
    public List<string> Modules { get; set; } = new();
    public Dictionary<string, List<string>> Matrix { get; set; } = new();
}

public class ClinicMasterSettingsDto
{
    public ClinicSettingsDto Clinic { get; set; } = new();
    public ClinicalConfigurationDto Clinical { get; set; } = new();
    public FinancialConfigurationDto Financial { get; set; } = new();
    public SystemConfigurationDto System { get; set; } = new();
    public RolePermissionsMatrixDto RolePermissions { get; set; } = new();
    public List<BranchDto> Branches { get; set; } = new();
    public string LastUpdatedBy { get; set; } = string.Empty;
    public string LastUpdatedAt { get; set; } = string.Empty;
}

public class UpdateClinicSettingsRequest
{
    public ClinicSettingsDto? Clinic { get; set; }
    public ClinicalConfigurationDto? Clinical { get; set; }
    public FinancialConfigurationDto? Financial { get; set; }
    public SystemConfigurationDto? System { get; set; }
    public RolePermissionsMatrixDto? RolePermissions { get; set; }
}

public class TriggerBackupResultDto
{
    public bool Success { get; set; } = true;
    public string BackupId { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

#endregion

#region Normalized Core Entities & Schema Audit DTOs

public class EntityAuditItemDto
{
    public string RequestedEntity { get; set; } = string.Empty;
    public string PhysicalTableName { get; set; } = string.Empty;
    public bool IsImplemented { get; set; } = true;
    public int RowCount { get; set; }
    public string ArchitectureLayer { get; set; } = "Domain Entity + EF Core DbSet + SQL Server Table";
    public string Category { get; set; } = "Core Clinical / Administrative";
}

public class SchemaAuditReportDto
{
    public int TotalRequestedEntities { get; set; }
    public int TotalImplementedTables { get; set; }
    public double CompliancePercentage { get; set; }
    public string DatabaseEngine { get; set; } = "Microsoft SQL Server 2022";
    public string DatabaseName { get; set; } = "DentFlowDb";
    public string AuditTimestamp { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
    public List<EntityAuditItemDto> Entities { get; set; } = new();
}

public class TenantDto
{
    public string Key { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public string PlanTier { get; set; } = "Enterprise";
    public int MaxBranches { get; set; }
    public int MaxUsers { get; set; }
}

public class ClinicDto
{
    public string Key { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public string LegalRegistrationNumber { get; set; } = string.Empty;
    public string TaxRegistrationNumber { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
}

public class RoleDto
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSystemRole { get; set; } = true;
}

public class PermissionDto
{
    public string Key { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class SupplierDto
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string PaymentTerms { get; set; } = "Net 30";
    public decimal Rating { get; set; } = 5.0m;
    public bool IsActive { get; set; } = true;
}

#endregion

#region Audit Trail and Record Integrity DTOs

public class AuditFilterDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? UserId { get; set; }
    public string? Action { get; set; }
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public string? BranchId { get; set; }
    public string? TenantId { get; set; }
    public string? PatientId { get; set; }
    public string? CorrelationId { get; set; }
    public bool? IsSensitiveOverrideOnly { get; set; }
    public bool? IsAccessTrackingOnly { get; set; }
    public string? SearchTerm { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class AuditLogEntryDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public string TenantId { get; set; } = "tenant-dentflow";
    public string CorrelationId { get; set; } = string.Empty;
    public string? ChangeSummaryJson { get; set; }
    public string? OverrideReason { get; set; }
    public bool IsSensitiveOverride { get; set; }
    public bool IsAccessTracking { get; set; }
    public string? AccessJustification { get; set; }
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string RecordChecksum { get; set; } = string.Empty;
    public bool IsValidSeal { get; set; } = true;
}

public class CreateAuditLogRequest
{
    public string Action { get; set; } = "Update";
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? ChangeSummaryJson { get; set; }
    public string? OverrideReason { get; set; }
    public bool IsSensitiveOverride { get; set; } = false;
    public bool IsAccessTracking { get; set; } = false;
    public string? AccessJustification { get; set; }
    public string? CorrelationId { get; set; }
}

public class TrackSensitiveAccessRequest
{
    public string EntityType { get; set; } = "PatientChart";
    public string EntityId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public string? BranchId { get; set; }
    public string AccessReason { get; set; } = "Clinical Consultation";
    public string? CorrelationId { get; set; }
}

public class AmendClinicalNoteRequest
{
    public string EncounterId { get; set; } = string.Empty;
    public string? NoteId { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string AmendedContent { get; set; } = string.Empty;
    public string AmendmentReason { get; set; } = string.Empty;
    public string? SupervisedBy { get; set; }
}

public class ClinicalNoteAmendmentDto
{
    public string Key { get; set; } = string.Empty;
    public string NoteId { get; set; } = string.Empty;
    public string EncounterId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string AmendingDoctorId { get; set; } = string.Empty;
    public string AmendingDoctorName { get; set; } = string.Empty;
    public string AmendingDoctorRole { get; set; } = string.Empty;
    public DateTime AmendmentTimestamp { get; set; }
    public string OriginalNoteContent { get; set; } = string.Empty;
    public string AmendedNoteContent { get; set; } = string.Empty;
    public string AmendmentReason { get; set; } = string.Empty;
    public string? SupervisedBy { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string RecordChecksum { get; set; } = string.Empty;
    public DateTime CreatedDateTime { get; set; }
}

public class ReversePaymentRequest
{
    public string PaymentId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string ReversalMethod { get; set; } = "Cash";
    public string AuthorizedBy { get; set; } = string.Empty;
}

public class PaymentReversalDto
{
    public string Key { get; set; } = string.Empty;
    public string ReversalNumber { get; set; } = string.Empty;
    public string OriginalPaymentId { get; set; } = string.Empty;
    public string OriginalReceiptNumber { get; set; } = string.Empty;
    public string? InvoiceId { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string ReversalMethod { get; set; } = "Cash";
    public string AuthorizedBy { get; set; } = string.Empty;
    public string ReversedBy { get; set; } = string.Empty;
    public DateTime ReversedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string RecordChecksum { get; set; } = string.Empty;
}

public class VoidInvoiceRequest
{
    public string InvoiceId { get; set; } = string.Empty;
    public string VoidReason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public bool GenerateCreditNote { get; set; } = true;
}

public class InvoiceVoidRecordDto
{
    public string Key { get; set; } = string.Empty;
    public string InvoiceId { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public decimal OriginalTotal { get; set; }
    public string VoidReason { get; set; } = string.Empty;
    public string AuthorizedBy { get; set; } = string.Empty;
    public string VoidedBy { get; set; } = string.Empty;
    public DateTime VoidedAt { get; set; }
    public string? CreditNoteNumber { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string RecordChecksum { get; set; } = string.Empty;
}

public class IntegrityCheckResultDto
{
    public int TotalLogsScanned { get; set; }
    public int ValidLogsCount { get; set; }
    public int TamperedLogsCount { get; set; }
    public int TotalAmendmentsScanned { get; set; }
    public int TotalReversalsScanned { get; set; }
    public int TotalVoidsScanned { get; set; }
    public bool IsLedgerIntact { get; set; } = true;
    public DateTime CheckPerformedAt { get; set; } = DateTime.UtcNow;
    public string SummaryMessage { get; set; } = string.Empty;
    public List<string> Violations { get; set; } = new();
}

public class AuditPagedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
}

#endregion

#region Optional Controlled AI Integration DTOs

public class AiProviderConfigDto
{
    public string Key { get; set; } = string.Empty;
    public string Provider { get; set; } = "InternalHeuristic"; // Disabled | OpenAI | AzureOpenAI | AnthropicClaude | GoogleGemini | OllamaLocal | InternalHeuristic
    public bool IsEnabled { get; set; } = true;
    public string? ApiEndpoint { get; set; }
    public string ModelName { get; set; } = "gpt-4o-mini";
    public string? MaskedApiKey { get; set; }
    public int MaxTokens { get; set; } = 2048;
    public decimal Temperature { get; set; } = 0.20m;
    public bool RequireClinicianSignoff { get; set; } = true;
    public bool AnonymizeHealthData { get; set; } = true;
    public bool VerifyPatientConsent { get; set; } = true;
    public bool AllowExternalApiCalls { get; set; } = false;
    public List<string> AllowedFeatures { get; set; } = new();
    public string LastHealthCheckStatus { get; set; } = "Healthy";
    public DateTime? LastHealthCheckAt { get; set; }
}

public class UpdateAiConfigPayload
{
    public string? Provider { get; set; }
    public bool? IsEnabled { get; set; }
    public string? ApiEndpoint { get; set; }
    public string? ModelName { get; set; }
    public string? ApiKey { get; set; }
    public int? MaxTokens { get; set; }
    public decimal? Temperature { get; set; }
    public bool? RequireClinicianSignoff { get; set; }
    public bool? AnonymizeHealthData { get; set; }
    public bool? VerifyPatientConsent { get; set; }
    public bool? AllowExternalApiCalls { get; set; }
    public List<string>? AllowedFeatures { get; set; }
}

public class AiDraftResultDto
{
    public string FeatureKey { get; set; } = string.Empty;
    public string DraftText { get; set; } = string.Empty;
    public object? StructuredContent { get; set; }
    public bool IsDraft { get; set; } = true;
    public bool RequiresClinicianReview { get; set; } = true;
    public string WarningDisclaimer { get; set; } = "[AI DRAFT - PRELIMINARY CLINICAL ASSISTANCE ONLY: Never automatically prescribed or executed. Requires qualified clinician review & verification before record entry]";
    public string Provider { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int PiiTokensMaskedCount { get; set; }
    public bool PatientConsentVerified { get; set; } = true;
    public string AuditRecordId { get; set; } = string.Empty;
    public int ExecutionDurationMs { get; set; }
    public List<string> GroundedSources { get; set; } = new();
    public List<string> MissingAlerts { get; set; } = new();
}

public class SummarizeVisitsRequest
{
    public string PatientId { get; set; } = string.Empty;
    public int MaxEncountersCount { get; set; } = 5;
    public string? FocusArea { get; set; }
}

public class DraftClinicalNoteRequest
{
    public string EncounterId { get; set; } = string.Empty;
    public string? ChiefComplaint { get; set; }
    public string? ProceduresPerformed { get; set; }
    public string? DentistObservations { get; set; }
    public string? ToothSurfaces { get; set; }
}

public class SummarizeDentalReportRequest
{
    public string ReportTitle { get; set; } = string.Empty;
    public string ReportText { get; set; } = string.Empty;
    public string ReportType { get; set; } = "Radiology";
    public string? PatientId { get; set; }
}

public class GeneratePatientFriendlyExplanationRequest
{
    public string TreatmentTitle { get; set; } = string.Empty;
    public string ClinicalTerminology { get; set; } = string.Empty;
    public string? AlternativeOptions { get; set; }
    public int? EstimatedVisits { get; set; }
}

public class DetectMissingClinicalInfoRequest
{
    public string ProcedureNotes { get; set; } = string.Empty;
    public string? VisitType { get; set; }
    public List<string>? Diagnoses { get; set; }
    public string? EncounterId { get; set; }
}

public class GenerateAdminReportInsightRequest
{
    public string ReportType { get; set; } = "RevenueByBranch";
    public string Timeframe { get; set; } = "CurrentMonth";
    public string? RawMetricsSummaryJson { get; set; }
}

public class DraftRecallMessageRequest
{
    public string PatientId { get; set; } = string.Empty;
    public string RecallType { get; set; } = "Routine6MonthRecall";
    public string PreferredChannel { get; set; } = "SMS";
    public int? DueDays { get; set; }
}

public class SearchApprovedDocumentationRequest
{
    public string Query { get; set; } = string.Empty;
    public string? Category { get; set; }
    public int TopK { get; set; } = 3;
}

public class ClinicDocumentationArticleDto
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Keywords { get; set; }
    public string Version { get; set; } = "v1.0";
    public bool IsApproved { get; set; } = true;
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime ApprovedAt { get; set; }
}

public class ApplyAiDraftToRecordRequest
{
    public string AuditRecordId { get; set; } = string.Empty;
    public string TargetEntity { get; set; } = "ClinicalEncounter"; // ClinicalEncounter | TreatmentPlan | Prescription | PatientRecall
    public string TargetEntityId { get; set; } = string.Empty;
    public string FinalClinicianContent { get; set; } = string.Empty;
    public string Action { get; set; } = "ApprovedAndApplied"; // ApprovedAndApplied | ModifiedAndApplied | Rejected
    public string? ClinicianNotes { get; set; }
}

public class AiAuditRecordDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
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
    public bool ClinicianReviewed { get; set; }
    public string ClinicianAction { get; set; } = "PendingReview";
    public DateTime? AppliedAt { get; set; }
    public string? AppliedBy { get; set; }
    public string? TargetEntityId { get; set; }
    public bool DeidentificationApplied { get; set; }
    public int PiiTokensMaskedCount { get; set; }
    public bool PatientConsentVerified { get; set; }
    public int TokensPrompt { get; set; }
    public int TokensCompletion { get; set; }
    public int ExecutionDurationMs { get; set; }
    public string Status { get; set; } = "Success";
    public string? ErrorMessage { get; set; }
    public string RecordChecksum { get; set; } = string.Empty;
    public DateTime CreatedDateTime { get; set; }
}

#endregion

#region Performance, Reliability & Diagnostics DTOs

public class BackupRestorationTestResultDto
{
    public bool Success { get; set; } = true;
    public string BackupId { get; set; } = string.Empty;
    public string TestedBy { get; set; } = string.Empty;
    public DateTime TestedAtUtc { get; set; } = DateTime.UtcNow;
    public string ArchiveIntegrityStatus { get; set; } = "VerifiedValid";
    public string SchemaValidationStatus { get; set; } = "MatchesProductionSchema";
    public int VerifiedTablesCount { get; set; }
    public long VerifiedRecordsCount { get; set; }
    public string EncryptionVerification { get; set; } = "AES-256 Checksum Valid";
    public double VerificationDurationMs { get; set; }
    public string SummaryMessage { get; set; } = string.Empty;
    public List<string> ChecksPassed { get; set; } = new();
}

public class SystemPerformanceMetricsDto
{
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public double UptimeSeconds { get; set; }
    public double WorkingSetMemoryMb { get; set; }
    public double GcAllocatedMemoryMb { get; set; }
    public int AvailableWorkerThreads { get; set; }
    public int AvailableIoThreads { get; set; }
    public CacheStatisticsDto Cache { get; set; } = new();
    public BackgroundQueueStatusDto BackgroundJobs { get; set; } = new();
    public DatabasePerformanceDto Database { get; set; } = new();
    public DiagnosticsTelemetryDto Telemetry { get; set; } = new();
}

public class CacheStatisticsDto
{
    public long Hits { get; set; }
    public long Misses { get; set; }
    public int ActiveKeysCount { get; set; }
    public double HitRatioPercent { get; set; }
    public string LastClearedAt { get; set; } = string.Empty;
}

public class BackgroundQueueStatusDto
{
    public int PendingJobsCount { get; set; }
    public long TotalEnqueued { get; set; }
    public long TotalCompleted { get; set; }
    public long TotalFailed { get; set; }
    public long TotalDuplicatesPrevented { get; set; }
}

public class DatabasePerformanceDto
{
    public string Provider { get; set; } = "SqlServer";
    public string Status { get; set; } = "Connected";
    public double ResponseTimeMs { get; set; }
    public int IndexedTablesCount { get; set; }
}

public class DiagnosticsTelemetryDto
{
    public long TotalRequests { get; set; }
    public long SlowRequestsCount { get; set; }
    public long TotalErrors { get; set; }
    public double AverageLatencyMs { get; set; }
}

#endregion




