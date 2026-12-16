using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

public class Branch : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string Status { get; set; } = "Active"; // Active | Inactive | Under Renovation
    public string? OperatingHoursJson { get; set; }
    public string? BranchSettingsJson { get; set; }
}

public class DentalChair : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string BranchId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Available"; // Available | In Use | Maintenance | Sanitizing
}

public class User : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Dentist";
    public string? AvatarUrl { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? LicenseNumber { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }

    // Security, Session & Abuse Prevention
    public int FailedLoginAttempts { get; set; } = 0;
    public DateTime? LockoutEndUtc { get; set; }
    public DateTime? LastLoginUtc { get; set; }
    public DateTime? LastPasswordChangeUtc { get; set; }
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshTokenExpiresUtc { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Patient : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PatientNumber { get; set; } = string.Empty; // e.g. PT-2026-0001
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string? PreferredName { get; set; }
    public string DateOfBirth { get; set; } = string.Empty; // YYYY-MM-DD
    public int Age { get; set; }
    public string Gender { get; set; } = "Male";
    public string? Nationality { get; set; }
    [Column("NationalIdOrPassport")]
    public string? NationalId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? SecondaryPhone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string MaritalStatus { get; set; } = "Single";
    public string? Occupation { get; set; }
    [Column("AddressStreet")]
    public string Address { get; set; } = string.Empty;
    [Column("AddressCity")]
    public string? City { get; set; }
    [Column("AddressState")]
    public string? District { get; set; }
    public string? AddressCountry { get; set; }
    [Column("AddressPostalCode")]
    public string? PostalCode { get; set; }

    // Emergency Contact
    public string EmergencyContactName { get; set; } = string.Empty;
    [Column("EmergencyContactRelation")]
    public string EmergencyContactRelationship { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string ChronicConditions { get; set; } = "[]";

    // Guardian
    public string? GuardianName { get; set; }
    public string? GuardianRelationship { get; set; }
    public string? GuardianPhone { get; set; }
    public string? GuardianNationalId { get; set; }
    public string? GuardianEmail { get; set; }

    public string? PreferredLanguage { get; set; }
    public string? BloodGroup { get; set; }
    public string MedicalAlertsJson { get; set; } = "[]";
    public string AllergiesJson { get; set; } = "[]";
    public string MedicationsJson { get; set; } = "[]";
    public string RegistrationDate { get; set; } = string.Empty;
    public string? ReferralSource { get; set; }
    public string PreferredBranchId { get; set; } = string.Empty;
    public string AssignedDentistId { get; set; } = string.Empty;
    public string? PatientCategory { get; set; }

    // Insurance
    public string? InsuranceProvider { get; set; }
    public string? InsurancePolicyNumber { get; set; }
    public string? InsuranceGroupNumber { get; set; }
    public string? InsuranceExpiryDate { get; set; }
    public decimal? InsuranceCoveragePercentage { get; set; }

    public string? PhotoUrl { get; set; }

    // Preferences & History JSONs
    public string? ConsentPreferencesJson { get; set; }
    public string? CommunicationPreferencesJson { get; set; }
    public string? MedicalHistoryJson { get; set; }
    public string? DentalHistoryJson { get; set; }
    public string? ProceduresJson { get; set; }
    public string? CommunicationLogsJson { get; set; }
    public string? AuditHistoryJson { get; set; }

    public decimal BalanceDue { get; set; }
    public string Status { get; set; } = "Active"; // Active | Archived | Inactive
}

public class Appointment : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string AppointmentNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty; // YYYY-MM-DD
    public string StartTime { get; set; } = string.Empty; // HH:mm
    public string EndTime { get; set; } = string.Empty; // HH:mm
    public int DurationMinutes { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = "Scheduled";
    public string? Notes { get; set; }
    public string? ChiefComplaint { get; set; }
    public string Priority { get; set; } = "Routine"; // Routine | Urgent | Emergency
    public string? CheckInKey { get; set; }
    public string? IncidentKey { get; set; }
    public int? IncidentNumber { get; set; }
    public string? CheckInNumber { get; set; }
}

public class ToothChartRecord : BaseEntity
{
    public string PatientId { get; set; } = string.Empty;
    public int ToothNumber { get; set; }
    public bool IsPrimary { get; set; }
    public string GeneralCondition { get; set; } = "Healthy";
    public string? SurfacesJson { get; set; } = "[]";
    public string? FindingsJson { get; set; } = "[]";
    public int? MobilityGrade { get; set; }
    public int? FurcationGrade { get; set; }
    public string? PeriodontalDepthsJson { get; set; }
    public string? Notes { get; set; }
    public string? HistoryJson { get; set; } = "[]";
}

public class ClinicalEncounter : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string EncounterNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string? AppointmentId { get; set; }
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string ChiefComplaint { get; set; } = string.Empty;
    public string? HistoryOfPresentIllness { get; set; }
    public string? PainAssessmentJson { get; set; }
    public string? OralHygieneStatus { get; set; }
    public string? VitalsJson { get; set; }
    public string ExaminationNotes { get; set; } = string.Empty;
    public string? ExtraoralJson { get; set; }
    public string? IntraoralJson { get; set; }
    public string? PeriodontalAssessmentJson { get; set; }
    public string? OcclusionJson { get; set; }
    public string? SoftTissueJson { get; set; }
    public string DiagnosesJson { get; set; } = "[]";
    public string? DifferentialDiagnosesJson { get; set; } = "[]";
    public string? RecommendedInvestigationsJson { get; set; } = "[]";
    public string? DentistAssessment { get; set; }
    public string? FollowUpRecommendations { get; set; }
    public int? RecallIntervalMonths { get; set; }
    public string ProceduresPerformedJson { get; set; } = "[]";
    public string MaterialsUsedJson { get; set; } = "[]";
    public string PrescriptionsIssuedJson { get; set; } = "[]";
    public string PostOpInstructions { get; set; } = string.Empty;
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public int? DurationMinutes { get; set; }
    public string VisitType { get; set; } = "Routine Dental Care";
    public string Status { get; set; } = "Completed"; // Scheduled, Checked in, Waiting, In consultation, Treatment in progress, Awaiting completion, Completed, Cancelled or no-show
    public bool MedicalHistoryReviewed { get; set; } = true;
    public string? MedicalHistoryReviewNotes { get; set; }
    public string? MedicalAlertsAcknowledgedJson { get; set; } = "[]";
    public string? AnesthesiaDetailsJson { get; set; }
    public string? ProcedureNotes { get; set; }
    public string? ConsentReferenceJson { get; set; }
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
    public string? AmendmentsJson { get; set; } = "[]";
}

public class TreatmentPlan : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PlanNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string? RelatedEncounterId { get; set; }
    public string? Diagnosis { get; set; }
    public string? AlternativeOption { get; set; } = "Option A";
    public string Version { get; set; } = "1.0";
    public string? VersionHistoryJson { get; set; } = "[]";
    public string Title { get; set; } = string.Empty;
    public string CreatedDate { get; set; } = string.Empty;
    public string? PhasesJson { get; set; } = "[]";
    public string ItemsJson { get; set; } = "[]";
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

public class Prescription : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PrescriptionNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public string? EncounterId { get; set; }
    public string? EncounterNumber { get; set; }
    public string Date { get; set; } = string.Empty;
    public string ItemsJson { get; set; } = "[]";
    public string DispensedStatus { get; set; } = "Pending";
    public string Status { get; set; } = "Active";
    public string? SpecialAdvice { get; set; }
    public string? PharmacyDetailsJson { get; set; }
    public string? RefillInstructions { get; set; }
    public string? ElectronicPrescribingJson { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancelledBy { get; set; }
    public string AmendmentsJson { get; set; } = "[]";
    public string InteractionsAcknowledgedJson { get; set; } = "[]";
    public string AllergiesAcknowledgedJson { get; set; } = "[]";
}

public class Medication : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string AllergyClassesJson { get; set; } = "[]";
    public string ContraindicationsJson { get; set; } = "[]";
    public string CommonInteractionsJson { get; set; } = "[]";
    public bool Refillable { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

public class Invoice : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string ItemsJson { get; set; } = "[]";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public string? DiscountType { get; set; } = "Fixed"; // Percentage | Fixed
    public string? DiscountReason { get; set; }
    public string? DiscountAuthorizedBy { get; set; }
    public decimal Tax { get; set; }
    public decimal TaxRatePercent { get; set; } = 0;
    public string? TaxRuleName { get; set; } = "Medical Exempt (0%)";
    public decimal Total { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal BalanceDue { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Finalized | Partially Paid | Paid | Overdue | Cancelled / Void | Refunded
    public string? CancellationReason { get; set; }
    public string? CancelledBy { get; set; }
    public string? CancelledAt { get; set; }
    public bool IsLocked { get; set; } = false;
    public string? PaymentPlanJson { get; set; }
    public string? Notes { get; set; }
}

public class Payment : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ReceiptNumber { get; set; } = string.Empty;
    public string? InvoiceId { get; set; }
    public string? InvoiceNumber { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string? PatientName { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash"; // Cash | Debit Card | Credit Card | Bank Transfer | Online Gateway | Insurance Claim | Advance Deposit Allocation
    public string TransactionType { get; set; } = "Payment"; // Payment | Deposit | Refund | Credit Note | Deposit Allocation | Reversal
    public string Date { get; set; } = string.Empty;
    public string RecordedBy { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public string? IdempotencyKey { get; set; }
    public string? AllocationDetailsJson { get; set; }
    public string? OriginalPaymentId { get; set; }
    public string? RefundReason { get; set; }
    public string? AuthorizedBy { get; set; }
    public string? Notes { get; set; }
}


public class InventoryItem : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
}

public class StockMovement : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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

public class ProcedureMaterialConfig : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string MaterialsJson { get; set; } = "[]";
    public bool IsActive { get; set; } = true;
}

public class PurchaseOrder : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PoNumber { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string? SupplierContact { get; set; }
    public string? BranchId { get; set; }
    public string OrderDate { get; set; } = string.Empty;
    public string? ExpectedDate { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Submitted | PartiallyReceived | Received | Cancelled
    public decimal TotalCost { get; set; }
    public string ItemsJson { get; set; } = "[]";
    public string? Notes { get; set; }
}

public class SterilizationCycle : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string CycleNumber { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string AutoclaveId { get; set; } = string.Empty;
    public string? CycleProgram { get; set; } = "134°C Class-B Pre-Vacuum";
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public decimal HoldTimeMinutes { get; set; } = 4.0m;
    public string OperatorName { get; set; } = string.Empty;
    public string? OperatorRole { get; set; } = "Dental Nurse";
    public decimal TemperatureCelsius { get; set; } = 134.5m;
    public decimal PressurePsi { get; set; } = 30.5m;
    public decimal ChamberPressureBar { get; set; } = 2.15m;
    public int VacuumPulsesCount { get; set; } = 3;
    public decimal DryingTimeMinutes { get; set; } = 15.0m;

    // Indicators
    public string? ChemicalIndicatorType { get; set; } = "Class 5 Chemical Integrator";
    public bool ChemicalIndicatorPassed { get; set; } = true;
    public string? ChemicalIndicatorLotNumber { get; set; }

    public string? BiologicalIndicatorType { get; set; } = "Geobacillus stearothermophilus 10^6";
    public bool BiologicalIndicatorPassed { get; set; } = true;
    public string? BiologicalIndicatorLotNumber { get; set; }
    public decimal BiologicalIncubationHours { get; set; } = 24.0m;
    public string? BiologicalIndicatorStatus { get; set; } = "Passed (Negative)";

    public bool BowieDickPassed { get; set; } = true;

    public string LoadDescription { get; set; } = string.Empty;
    public int CassettesProcessedCount { get; set; }
    public string? ProcessedSetsJson { get; set; } = "[]";

    public string? ReleasedBy { get; set; }
    public string? ReleaseDateTime { get; set; }
    public string Status { get; set; } = "Released (Passed)";
    public string? FailureReason { get; set; }
    public string? CorrectiveActionNotes { get; set; }
}

public class SterilizationEquipment : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string EquipmentCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string EquipmentType { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string ModelNumber { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string? Location { get; set; }
    public decimal ChamberCapacityLiters { get; set; } = 24.0m;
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

public class EquipmentMaintenanceRecord : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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

public class InstrumentSet : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string? InstrumentsJson { get; set; } = "[]";
    public string? Notes { get; set; }
}

public class InstrumentItem : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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

public class InstrumentEncounterUsage : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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

public class DentalLabCase : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string CaseNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string LaboratoryName { get; set; } = string.Empty;
    public string? LaboratoryProviderId { get; set; }
    public string ApplianceType { get; set; } = string.Empty;
    public string? Material { get; set; }
    public string ToothNumbersJson { get; set; } = "[]";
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
    public string? AttachmentsJson { get; set; } = "[]";
    public string? BranchId { get; set; }
}

public class LabProvider : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Specialties { get; set; }
    public int AverageTurnaroundDays { get; set; } = 5;
    public decimal Rating { get; set; } = 4.8m;
    public bool IsActive { get; set; } = true;
}

public class LabCaseCommunication : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string LabCaseId { get; set; } = string.Empty;
    public string SenderType { get; set; } = "Clinic";
    public string SenderName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
}

public class LabCaseStatusHistory : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string LabCaseId { get; set; } = string.Empty;
    public string? PreviousStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
}

public class ClinicalDocument : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string PatientId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public int? ToothNumber { get; set; }
    public string? Notes { get; set; }

    // Advanced Clinical Imaging & Document Management fields
    public string? EncounterId { get; set; }
    public string? EncounterNumber { get; set; }
    public string? ProcedureId { get; set; }
    public string? TreatmentPlanId { get; set; }
    public string? ToothNumbersJson { get; set; }
    public string? Modality { get; set; }
    public string? FileName { get; set; }
    public string? OriginalFileName { get; set; }
    public string? FileType { get; set; }
    public long? FileSize { get; set; }
    public string? StoragePath { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? CaptureDate { get; set; }
    public string? UploaderName { get; set; }
    public string? UploaderRole { get; set; }
    public string? AnnotationsJson { get; set; }
    public string? VersionsJson { get; set; }
    public string? DicomMetadataJson { get; set; }
    public bool IsMalwareScanned { get; set; } = true;
    public string? MalwareScanResult { get; set; } = "Clean";
    public string? DownloadToken { get; set; }
    public DateTime? DownloadTokenExpiry { get; set; }
}

[Table("Recalls")]
public class RecallRecord : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string? RecallNumber { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? PatientEmail { get; set; }
    public string RecallType { get; set; } = string.Empty; // Routine Checkup, Post-Operative Follow-Up, Periodontal Maintenance, Orthodontic Adjustment, Implant Follow-Up, Missed Appointment Recovery, Overdue Treatment Alert, Treatment Follow-Up
    public string IntervalDescription { get; set; } = "6 Months"; // 24 Hours, 48 Hours, 1 Week, 2 Weeks, 1 Month, 3 Months, 4 Months, 6 Months, 12 Months, Custom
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
    public bool IsEssentialCare { get; set; } = false; // Post-op safety & critical treatment alerts
    public int ContactCount { get; set; } = 0;
    public string? LastContactDate { get; set; }
    public string? BookedAppointmentDate { get; set; }
    public bool PatientOptOutBlocked { get; set; } = false;
}

[Table("RecallCommunicationLogs")]
public class RecallCommunicationLog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string RecallId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string Channel { get; set; } = "SMS"; // SMS, WhatsApp, Email, Phone Call, In-Clinic
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public string Message { get; set; } = string.Empty;
    public string? TemplateId { get; set; }
    public string? TemplateName { get; set; }
    public string DeliveryStatus { get; set; } = "Sent"; // Sent, Delivered, Failed, Blocked by Opt-Out, Responded
    public bool IsOptOutBlocked { get; set; } = false;
    public string? PatientResponse { get; set; }
    public string StaffName { get; set; } = "Automated Recall Engine";
}

[Table("RecallTemplates")]
public class RecallTemplate : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string RecallType { get; set; } = string.Empty;
    public string DefaultChannel { get; set; } = "SMS";
    public string Subject { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsEssential { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

[Table("AuditLogs")]
public class AuditLog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Timestamp { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // Create | Update | Delete | View | Amend | Reverse | Void | Override | Export | Sign
    public string EntityType { get; set; } = string.Empty; // ClinicalNote | ConsentRecord | Invoice | Payment | TreatmentPlan | Patient | Prescription | etc.
    public string EntityId { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string? BranchId { get; set; }
    public string TenantId { get; set; } = "tenant-dentflow";
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
    public string? ChangeSummaryJson { get; set; } // Before & After changes / diff
    public string? OverrideReason { get; set; } // Reason for sensitive overrides, where required
    public bool IsSensitiveOverride { get; set; } = false;
    public bool IsAccessTracking { get; set; } = false; // Track access to sensitive records
    public string? AccessJustification { get; set; }
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string RecordChecksum { get; set; } = string.Empty; // SHA-256 seal for tamper evidence
}

[Table("InsuranceProviders")]
public class InsuranceProvider : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
}

[Table("InsuranceBenefitPlans")]
public class InsurancePlan : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string CoveragePercentagesJson { get; set; } = "{}";
    public string ProcedureRulesJson { get; set; } = "[]";
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

[Table("PatientInsurancePolicies")]
public class PatientInsurancePolicy : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public decimal AnnualMaximum { get; set; }
    public decimal AnnualBenefitUsed { get; set; }
    public string VerificationStatus { get; set; } = "Verified"; // Verified | Pending Verification | Requires Re-verification | Expired | Terminated
    public string? VerifiedDate { get; set; }
    public string? VerifiedBy { get; set; }
    public string? VerificationNotes { get; set; }
    public string? CardFrontPhotoUrl { get; set; }
    public string? CardBackPhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;
}

[Table("Preauthorizations")]
public class PreauthorizationRequest : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string ProposedItemsJson { get; set; } = "[]";
    public decimal TotalProposedFee { get; set; }
    public decimal TotalEstimatedInsurance { get; set; }
    public decimal TotalApprovedAmount { get; set; }
    public decimal TotalPatientResponsibility { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Submitted | Under Review | Approved | Partially Approved | Denied | Expired
    public string? PayerAuthCode { get; set; }
    public string? ValidUntilDate { get; set; }
    public string AttachmentsJson { get; set; } = "[]";
    public string? DecisionNotes { get; set; }
    public string? ResponseReceivedDate { get; set; }
}

[Table("DentalClaims")]
public class DentalClaim : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string ServiceLinesJson { get; set; } = "[]";
    public decimal TotalBilledAmount { get; set; }
    public decimal EstimatedInsuranceCoverage { get; set; }
    public decimal AllowedAmount { get; set; }
    public decimal DeductibleApplied { get; set; }
    public decimal ApprovedAmount { get; set; }
    public decimal RejectedAmount { get; set; }
    public decimal PatientResponsibility { get; set; }
    public decimal PaymentReceivedAmount { get; set; }
    public string Status { get; set; } = "Draft"; // Draft | Validated | Submitted | Acknowledged | Under Review | Approved | Partially Approved | Rejected | Denied | Appealed | Reconciled
    public string SubmissionMode { get; set; } = "EDI_837D"; // EDI_837D | DIRECT_API | CLEARINGHOUSE_PORTAL | PAPER_ADA
    public string? SubmissionDate { get; set; }
    public string? ClearinghouseTraceId { get; set; }
    public string? PayerClaimControlNumber { get; set; }
    public string AttachmentsJson { get; set; } = "[]";
    public string? RejectionReason { get; set; }
    public string RejectionReasonCodesJson { get; set; } = "[]";
    public int ResubmissionCount { get; set; } = 0;
    public string ResubmissionHistoryJson { get; set; } = "[]";
    public string PaymentReconciliationStatus { get; set; } = "Unreconciled"; // Unreconciled | Reconciled | Discrepancy / Overpayment | Underpayment
    public string? PayerPaymentReference { get; set; }
    public string? PaymentReconciledDate { get; set; }
    public string? PaymentReconciledBy { get; set; }
    public string? Notes { get; set; }
}

[Table("DentalReferrals")]
public class DentalReferral : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string? ToothNumbersJson { get; set; } = "[]";
    public string Priority { get; set; } = "Routine"; // Routine | Urgent | Emergency | Two-Week Wait
    public string ReferralDate { get; set; } = string.Empty;
    public string RequestedService { get; set; } = string.Empty;
    public string? SupportingDocumentsJson { get; set; } = "[]";
    public string Status { get; set; } = "Submitted"; // Draft | Submitted | Acknowledged | Appointment Scheduled | Consultation Completed | Report Received | Treatment Completed | Declined | Closed
    public string? AppointmentDate { get; set; }
    public string? AppointmentOutcome { get; set; }
    public string? SpecialistReport { get; set; }
    public string? FollowUpRecommendations { get; set; }
    public string? ReferralLetterHtml { get; set; }
    public string? BranchId { get; set; }
}

[Table("ReferralCommunications")]
public class ReferralCommunication : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ReferralId { get; set; } = string.Empty;
    public string SenderType { get; set; } = "Referring Clinic";
    public string SenderName { get; set; } = string.Empty;
    public string MessageType { get; set; } = "General Note";
    public string Message { get; set; } = string.Empty;
    public string? AttachmentUrl { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

[Table("SpecialistDirectory")]
public class SpecialistDirectoryEntry : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Type { get; set; } = "External"; // Internal | External
    public string? FacilityName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string PreferredReferralMethod { get; set; } = "Secure Email";
    public bool IsActive { get; set; } = true;
}

#region Staff, Dentist, and Clinic Management Entities

[Table("DentistProfiles")]
public class DentistProfile : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public string LicenseStatus { get; set; } = "Active"; // Active | Expired | PendingVerification
    public string Specialization { get; set; } = "General Dentistry";
    public string? SubSpecialtiesJson { get; set; } = "[]";
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string PrimaryBranchId { get; set; } = string.Empty;
    public string? AssignedBranchesJson { get; set; } = "[]";
    public string? WorkingDaysJson { get; set; } = "[]";
    public string? WorkingHoursJson { get; set; } = "[]";
    public string BreakStartTime { get; set; } = "13:00";
    public string BreakEndTime { get; set; } = "14:00";
    public int DefaultAppointmentDurationMinutes { get; set; } = 30;
    public string? TreatmentPermissionsJson { get; set; } = "[]";
    public decimal ConsultationFee { get; set; } = 0.00m;
    public decimal FollowUpFee { get; set; } = 0.00m;
    public decimal EmergencyFee { get; set; } = 0.00m;
    public string CommissionType { get; set; } = "Percentage"; // Percentage | Fixed | Tiered | None
    public decimal CommissionRate { get; set; } = 35.00m;
    public string? CommissionRulesJson { get; set; }
    public string AvailabilityStatus { get; set; } = "Available"; // Available | In Surgery | In Consultation | On Leave | Off-Duty | Inactive
    public string? EmergencyContactJson { get; set; }
    public bool IsActive { get; set; } = true;
}

[Table("StaffProfiles")]
public class StaffProfile : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Gender { get; set; } = "Unspecified";
    public string? DateOfBirth { get; set; }
    public string? NationalId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Department { get; set; } = "Clinical Support"; // Clinical Support | Front Desk & Patient Relations | Billing & Finance | Inventory & Sterilization | Clinic Administration & HR | Dental Laboratory
    public string Designation { get; set; } = string.Empty;
    public string Role { get; set; } = "Dental Nurse";
    public string EmploymentType { get; set; } = "Full-Time"; // Full-Time | Part-Time | Locum | Contract | Intern
    public string HireDate { get; set; } = string.Empty;
    public string? TerminationDate { get; set; }
    public string PrimaryBranchId { get; set; } = string.Empty;
    public string? AssignedBranchesJson { get; set; } = "[]";
    public string? ReportingManagerId { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelation { get; set; }
    public decimal BaseSalary { get; set; } = 0.00m;
    public decimal HourlyRate { get; set; } = 0.00m;
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string Status { get; set; } = "Active"; // Active | On Leave | Suspended | Resigned | Terminated
    public string AccountAccessStatus { get; set; } = "Active"; // Active | Suspended | Locked
}

[Table("StaffWorkSchedules")]
public class StaffWorkSchedule : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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

[Table("StaffLeaves")]
public class StaffLeave : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string LeaveNumber { get; set; } = string.Empty;
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string LeaveType { get; set; } = "Annual"; // Annual | Sick | Casual | Maternity | Clinical Conference | Unpaid
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public int TotalDays { get; set; } = 1;
    public string Reason { get; set; } = string.Empty;
    public string? CoveringStaffId { get; set; }
    public string? CoveringStaffName { get; set; }
    public string Status { get; set; } = "Pending"; // Pending | Approved | Rejected | Cancelled
    public string? ApprovedByUserId { get; set; }
    public string? ApprovedByName { get; set; }
    public string? DecisionNotes { get; set; }
    public string AppliedDate { get; set; } = string.Empty;
    public string? DecisionDate { get; set; }
}

[Table("StaffAttendances")]
public class StaffAttendance : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string? ClockInTime { get; set; }
    public string? ClockOutTime { get; set; }
    public decimal TotalHoursWorked { get; set; } = 0.00m;
    public decimal OvertimeHours { get; set; } = 0.00m;
    public int BreakMinutes { get; set; } = 0;
    public string Status { get; set; } = "Present"; // Present | Late | Half-Day | Early Departure | Absent | On Leave
    public string VerificationMethod { get; set; } = "Web Portal"; // Web Portal | Biometric Scanner | Mobile App | Admin Manual
    public string? Notes { get; set; }
}

[Table("StaffPayrolls")]
public class StaffPayroll : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public decimal BaseSalary { get; set; } = 0.00m;
    public decimal Allowances { get; set; } = 0.00m;
    public decimal CommissionAmount { get; set; } = 0.00m;
    public decimal OvertimePay { get; set; } = 0.00m;
    public decimal GrossSalary { get; set; } = 0.00m;
    public decimal TaxDeductions { get; set; } = 0.00m;
    public decimal OtherDeductions { get; set; } = 0.00m;
    public decimal NetSalary { get; set; } = 0.00m;
    public string PaymentStatus { get; set; } = "Draft"; // Draft | Approved | Paid
    public string PaymentMethod { get; set; } = "Bank Transfer"; // Bank Transfer | Cheque | Cash
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? PaymentDate { get; set; }
    public string? ApprovedBy { get; set; }
    public string? PayslipNotes { get; set; }
    public string? ItemsBreakdownJson { get; set; }
}

[Table("StaffDocuments")]
public class StaffDocument : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string StaffId { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "Other"; // Employment Contract | License/Registration | Academic Degree | ID/Passport | Hep-B Immunization | Performance Review | Other
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileSize { get; set; } = "1.2 MB";
    public string UploadedBy { get; set; } = string.Empty;
    public string UploadedAt { get; set; } = string.Empty;
    public string? ExpiryDate { get; set; }
    public bool IsConfidential { get; set; } = false;
}

#endregion

#region Multi-Branch and Multi-Tenant Operations

[Table("BranchPricingRules")]
public class BranchPricingRule : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string BranchId { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public decimal BasePrice { get; set; }
    public decimal OverridePrice { get; set; }
    public string EffectiveFrom { get; set; } = string.Empty; // YYYY-MM-DD
    public string? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

[Table("StockTransfers")]
public class StockTransfer : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string TransferNumber { get; set; } = string.Empty; // e.g. TRF-202611-001
    public string SourceBranchId { get; set; } = string.Empty;
    public string SourceBranchName { get; set; } = string.Empty;
    public string DestinationBranchId { get; set; } = string.Empty;
    public string DestinationBranchName { get; set; } = string.Empty;
    public string RequestDate { get; set; } = string.Empty;
    public string? DispatchDate { get; set; }
    public string? ReceivedDate { get; set; }
    public string Status { get; set; } = "Requested"; // Draft | Requested | Approved | Dispatched | Received | Cancelled | Rejected
    public string RequestedBy { get; set; } = string.Empty;
    public string? ApprovedBy { get; set; }
    public string? DispatchedBy { get; set; }
    public string? ReceivedBy { get; set; }
    public string ItemsJson { get; set; } = "[]";
    public decimal TotalValue { get; set; }
    public string? TrackingNumber { get; set; }
    public string? Notes { get; set; }
}

[Table("CrossBranchAccessLogs")]
public class CrossBranchAccessLog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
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
    public DateTime AccessTimestamp { get; set; } = DateTime.UtcNow;
    public string ClinicalModulesViewed { get; set; } = string.Empty; // e.g. Odontogram,ImagingPACS,MedicalAlerts
}

#endregion

#region Notifications & Communication Center

[Table("NotificationMessages")]
public class NotificationMessage : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string Event { get; set; } = string.Empty; // 16 events e.g. AppointmentCreated, PaymentReceived, LowInventory, etc.
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty; // Sanitized public message (no PHI)
    public string? SecureDetailsJson { get; set; } // Internal clinical/staff metadata only shown in authenticated EMR
    public string? PatientId { get; set; }
    public string? PatientName { get; set; }
    public string? RecipientUserId { get; set; }
    public string? RecipientUserName { get; set; }
    public string? RecipientPhone { get; set; }
    public string? RecipientEmail { get; set; }
    public string? TargetRole { get; set; } // Dentist, Receptionist, Practice Manager, Billing Specialist, Inventory Manager, Patient, All
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string ChannelsJson { get; set; } = "[\"InApp\"]"; // InApp, Email, Sms, WhatsApp
    public string Priority { get; set; } = "Normal"; // Low, Normal, High, Urgent
    public string Status { get; set; } = "Pending"; // Pending, Processing, Sent, Delivered, Failed, PartiallyFailed
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAtUtc { get; set; }
    public DateTime? DeliveredAtUtc { get; set; }
    public string? RelatedEntityType { get; set; } // Appointment, Invoice, Prescription, TreatmentPlan, Inventory, LabCase, Claim, Schedule, Recall
    public string? RelatedEntityId { get; set; }
    public bool IsSanitized { get; set; } = true;
    public string CreatedBy { get; set; } = "System";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

[Table("NotificationDeliveryLogs")]
public class NotificationDeliveryLog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string NotificationMessageKey { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Channel { get; set; } = "InApp"; // InApp, Email, Sms, WhatsApp
    public string Recipient { get; set; } = string.Empty; // UserID, Email address, or Phone Number
    public string Provider { get; set; } = string.Empty; // SignalR WebSocket, SendGrid/SMTP, Twilio SMS, Meta WhatsApp Cloud API
    public string Status { get; set; } = "Queued"; // Queued, Sending, Delivered, Failed, Retrying
    public int AttemptCount { get; set; } = 1;
    public int MaxRetries { get; set; } = 3;
    public DateTime? NextRetryUtc { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public DateTime? DeliveredAtUtc { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ProviderMessageId { get; set; }
    public string? ResponsePayload { get; set; }
    public bool IsSanitized { get; set; } = true;
}

[Table("NotificationTemplates")]
public class NotificationTemplate : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Event { get; set; } = string.Empty; // One of the 16 events
    public string Channel { get; set; } = "All"; // All, InApp, Email, Sms, WhatsApp
    public string Name { get; set; } = string.Empty;
    public string SubjectTemplate { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty; // Rich internal or full template
    public string SanitizedBodyTemplate { get; set; } = string.Empty; // Safe external template without PHI
    public bool ContainsSensitiveDataWarning { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string LastUpdatedBy { get; set; } = "System";
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
}

[Table("UserNotificationPreferences")]
public class UserNotificationPreference : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty; // Staff ID or Patient ID
    public string UserType { get; set; } = "Staff"; // Staff, Patient
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool InAppEnabled { get; set; } = true;
    public bool EmailEnabled { get; set; } = true;
    public bool SmsEnabled { get; set; } = true;
    public bool WhatsAppEnabled { get; set; } = true;
    public bool DoNotDisturbEnabled { get; set; } = false;
    public string? DoNotDisturbStart { get; set; } = "21:00";
    public string? DoNotDisturbEnd { get; set; } = "08:00";
    public string EventSettingsJson { get; set; } = "{}"; // JSON map of Event -> bool
    public bool OptOutPromotional { get; set; } = false;
    public DateTime? ConsentRecordedDate { get; set; }
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
}

#endregion

#region Consent, Compliance & Clinical Safety Entities

[Table("ConsentFormTemplates")]
public class ConsentFormTemplate : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string Category { get; set; } = "GeneralTreatment"; // GeneralTreatment, SpecificProcedures, AnesthesiaOrSedation, Photography, DataProcessing, ExternalReferrals, ElectronicCommunications, GuardianConsentForMinors
    public string Title { get; set; } = string.Empty;
    public string FormCode { get; set; } = string.Empty; // e.g. "CF-GEN-01", "CF-SURG-02"
    public string Version { get; set; } = "v1.0";
    public string Language { get; set; } = "en"; // en, si, ta
    public string Summary { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public string RiskDisclosures { get; set; } = string.Empty;
    public string AlternativeTreatments { get; set; } = string.Empty;
    public string StatutoryNotice { get; set; } = string.Empty; // Sri Lanka PDPA No. 9 of 2022 / SLMC guidelines reference
    public bool RequiresGuardianForMinors { get; set; } = true;
    public int DefaultRetentionYears { get; set; } = 10; // Adults 10 yrs, minors until age 25
    public bool IsMandatory { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System Administrator";
}

[Table("PatientConsentRecords")]
public class PatientConsentRecord : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string BranchId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public string FormVersion { get; set; } = "v1.0";
    public string Category { get; set; } = "GeneralTreatment";
    public string Title { get; set; } = string.Empty;
    public string? SpecificProcedureName { get; set; }
    public string? ToothOrSite { get; set; }
    public string Scope { get; set; } = "PerProcedure"; // GeneralCare, PerProcedure, PerVisit, Annual
    public string Status { get; set; } = "Granted"; // Granted, Withdrawn, Expired, Superseded
    public DateTime GrantedDateTime { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiryDateTime { get; set; }
    public DateTime RetentionUntilDateTime { get; set; }
    public string RetentionStatus { get; set; } = "ActiveRetention"; // ActiveRetention, ArchivalScheduled, PermanentHold, LegalHold
    public bool LegalHold { get; set; } = false;
    public string? LegalHoldReason { get; set; }

    // Signatory / Identity Details
    public bool IsMinor { get; set; } = false;
    public int PatientAgeAtConsent { get; set; } = 25;
    public string SignerType { get; set; } = "Patient"; // Patient, Guardian, AuthorizedRepresentative
    public string SignerName { get; set; } = string.Empty;
    public string? GuardianName { get; set; }
    public string? GuardianRelationship { get; set; } // Father, Mother, Legal Guardian
    public string? GuardianIdNumber { get; set; } // NIC or Passport
    public string? GuardianPhone { get; set; }

    // Signatures & Verification
    public string? SignatureData { get; set; } // Base64 canvas stroke image or cryptographic digital token
    public string SignatureType { get; set; } = "DigitalCanvas"; // DigitalCanvas, TypedVerification, CryptographicHash
    public string? SignerIpAddress { get; set; }
    public string? SignerDeviceInfo { get; set; }
    public bool ConfirmedUnderstanding { get; set; } = true;
    public bool CopyProvidedToPatient { get; set; } = true;

    // Clinical Witness Details
    public string WitnessStaffName { get; set; } = string.Empty;
    public string WitnessStaffRole { get; set; } = "Dentist";
    public string? WitnessStaffLicense { get; set; } // e.g. SLMC License #
    public string? ClinicalNotes { get; set; }

    // Revocation / Withdrawal Lifecycle
    public DateTime? WithdrawalDateTime { get; set; }
    public string? WithdrawalReason { get; set; }
    public string? WithdrawnBy { get; set; }
    public string? WithdrawalAcknowledgedByStaff { get; set; }
    public string? WithdrawalClinicalImpactNotes { get; set; }

    // Jurisdiction & Compliance Notice
    public string JurisdictionLegalNotice { get; set; } = "Sri Lanka Personal Data Protection Act No. 9 of 2022 & SLMC Medical Ethics Standard Workflow";
    public string ComplianceDisclaimer { get; set; } = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment.";
}

[Table("ConsentAuditEntries")]
public class ConsentAuditEntry : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string ConsentRecordId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string Action { get; set; } = "Signed"; // Created, Signed, Viewed, ExportedPDF, Withdrawn, LegalHoldApplied, LegalHoldReleased, RetentionExtended, Archived
    public string ActorName { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
    public string Details { get; set; } = string.Empty;
}

[Table("ClinicalSafetyComplianceRecords")]
public class ClinicalSafetyComplianceRecord : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "tenant-dentflow";
    public string BranchId { get; set; } = string.Empty;
    public string StandardName { get; set; } = string.Empty; // "Sri Lanka PDPA No. 9 of 2022", "SLMC Informed Consent Guidelines", "Electronic Transactions Act No. 19 of 2006", "Clinical Audit Standard"
    public string Category { get; set; } = "HealthcarePrivacy"; // HealthcarePrivacy, ClinicalInformedConsent, DigitalSignatures, RecordRetention
    public string Status { get; set; } = "AuditReady"; // FullyImplemented, PartialSelfAssessed, AuditReady, NeedsReview
    public string RequirementsSummary { get; set; } = string.Empty;
    public string ImplementedSafeguards { get; set; } = string.Empty;
    public string JurisdictionNotes { get; set; } = string.Empty;
    public DateTime LastAssessmentDate { get; set; } = DateTime.UtcNow;
    public string AssessorName { get; set; } = "Compliance Officer";
    public string ComplianceNotice { get; set; } = "Conduct a formal institutional legal & compliance assessment prior to production clinical deployment.";
}

#endregion

#region Settings and Configuration Entities

[Table("ClinicSystemSettings")]
public class ClinicSystemSetting : BaseEntity
{
    public string Key { get; set; } = "config-global";
    public string TenantId { get; set; } = "tenant-dentflow";
    public string ClinicName { get; set; } = "DentFlow Dental Care Network";
    public string LogoUrl { get; set; } = "https://images.unsplash.com/photo-1629909613654-28e377c37b09?w=300";
    public string Address { get; set; } = "No. 45, Dharmapala Mawatha, Colombo 07, Sri Lanka";
    public string Phone { get; set; } = "+94 11 234 5678";
    public string Email { get; set; } = "info@dentflow.clinic";
    public string Website { get; set; } = "https://dentflow.clinic";
    public string RegistrationInformation { get; set; } = "PHSRC/OMI/742 (Private Health Services Regulatory Council Sri Lanka)";
    public string TaxRegistrationNumber { get; set; } = "TIN-98421039-7000";
    public string Timezone { get; set; } = "Asia/Colombo";
    public string Currency { get; set; } = "LKR";
    public string CurrencySymbol { get; set; } = "Rs.";
    public string DateFormat { get; set; } = "DD/MM/YYYY";
    public string TimeFormat { get; set; } = "12-hour";

    // Sequence Numbering Rules
    public string PatientPrefix { get; set; } = "PT-";
    public int PatientNextNumber { get; set; } = 1001;
    public string InvoicePrefix { get; set; } = "INV-2026-";
    public int InvoiceNextNumber { get; set; } = 1001;
    public string ReceiptPrefix { get; set; } = "RCT-";
    public int ReceiptNextNumber { get; set; } = 1001;

    // Rich JSON configurations for the 3 sub-pillars
    public string ClinicalConfigJson { get; set; } = "{}";
    public string FinancialConfigJson { get; set; } = "{}";
    public string SystemConfigJson { get; set; } = "{}";
    public string RolePermissionsJson { get; set; } = "{}";

    public string LastUpdatedBy { get; set; } = "Super Administrator";
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
}

#endregion


