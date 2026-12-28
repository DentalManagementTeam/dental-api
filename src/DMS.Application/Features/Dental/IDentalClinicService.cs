using DMS.Application.Common.Models;

namespace DMS.Application.Features.Dental;

public interface IDentalClinicService
{
    // Branches & Chairs
    Task<List<BranchDto>> GetBranchesAsync(CancellationToken ct = default);
    Task<List<DentalChairDto>> GetChairsAsync(string? branchId, CancellationToken ct = default);

    // Users
    Task<List<UserDto>> GetUsersAsync(string? branchId, CancellationToken ct = default);
    Task<UserDto?> GetUserByIdAsync(string id, CancellationToken ct = default);

    // Patients
    Task<List<PatientDto>> GetPatientsAsync(string? search, string? branchId, CancellationToken ct = default);
    Task<PatientDto?> GetPatientByIdAsync(string id, CancellationToken ct = default);
    Task<PatientDto> CreatePatientAsync(PatientDto dto, string operatorName, CancellationToken ct = default);
    Task<PatientDto> UpdatePatientAsync(string id, PatientDto dto, string operatorName, CancellationToken ct = default);
    Task<PatientDto> UpdateMedicalHistoryAsync(string patientId, UpdateMedicalHistoryDto dto, string operatorName, CancellationToken ct = default);
    Task<bool> DeletePatientAsync(string id, string operatorName, CancellationToken ct = default);

    // Appointments
    Task<List<AppointmentDto>> GetAppointmentsAsync(string? date, string? branchId, string? dentistId, string? status, CancellationToken ct = default);
    Task<AppointmentDto> CreateAppointmentAsync(AppointmentDto dto, string operatorName, CancellationToken ct = default);
    Task<AppointmentDto> UpdateAppointmentStatusAsync(string id, string status, string operatorName, CancellationToken ct = default);

    // Tooth Chart
    Task<List<ToothRecordDto>> GetPatientChartAsync(string patientId, CancellationToken ct = default);
    Task<ToothRecordDto> UpdateToothFindingAsync(string patientId, int toothNumber, ToothSurfaceFindingDto? surfaceFinding, string generalCondition, string notes, string operatorName, ToothFindingDto? finding = null, CancellationToken ct = default);
    Task<ToothRecordDto> DeleteToothFindingAsync(string patientId, int toothNumber, string findingId, string operatorName, CancellationToken ct = default);
    Task<ToothRecordDto> UpdatePeriodontalAsync(string patientId, int toothNumber, object depths, string operatorName, CancellationToken ct = default);

    // Encounters
    Task<List<ClinicalEncounterDto>> GetEncountersAsync(string? patientId, CancellationToken ct = default);
    Task<ClinicalEncounterDto?> GetEncounterByIdAsync(string id, CancellationToken ct = default);
    Task<ClinicalEncounterDto> CreateEncounterAsync(ClinicalEncounterDto dto, string operatorName, CancellationToken ct = default);
    Task<ClinicalEncounterDto> UpdateEncounterAsync(string id, ClinicalEncounterDto dto, string operatorName, CancellationToken ct = default);
    Task<ClinicalEncounterDto> UpdateEncounterStatusAsync(string id, string status, string operatorName, CancellationToken ct = default);
    Task<ClinicalEncounterDto> LinkEncounterModulesAsync(string id, LinkEncounterModulesRequestDto req, string operatorName, CancellationToken ct = default);
    Task<ClinicalEncounterDto> SignEncounterAsync(string id, string operatorName, string? licenseNumber = null, CancellationToken ct = default);
    Task<ClinicalEncounterDto> AmendEncounterAsync(string id, string reason, string amendedText, string operatorName, string? licenseNumber = null, CancellationToken ct = default);

    // Treatment Plans
    Task<List<TreatmentPlanDto>> GetTreatmentPlansAsync(string? patientId, CancellationToken ct = default);
    Task<TreatmentPlanDto?> GetTreatmentPlanByIdAsync(string id, CancellationToken ct = default);
    Task<TreatmentPlanDto> CreateTreatmentPlanAsync(TreatmentPlanDto dto, string operatorName, CancellationToken ct = default);
    Task<TreatmentPlanDto> UpdateTreatmentPlanAsync(string id, TreatmentPlanDto dto, string operatorName, string? changeReason = null, CancellationToken ct = default);
    Task<TreatmentPlanDto> ApproveTreatmentPlanAsync(string id, ApproveTreatmentPlanRequestDto req, string operatorName, CancellationToken ct = default);
    Task<TreatmentPlanDto> RecordProcedurePerformedAsync(string planId, string itemId, RecordProcedurePerformedRequestDto req, string operatorName, CancellationToken ct = default);

    // Prescriptions & Medications
    Task<List<PrescriptionDto>> GetPrescriptionsAsync(string? patientId, string? encounterId, string? status, CancellationToken ct = default);
    Task<PrescriptionDto?> GetPrescriptionByIdAsync(string id, CancellationToken ct = default);
    Task<PrescriptionDto> CreatePrescriptionAsync(PrescriptionDto dto, string operatorName, CancellationToken ct = default);
    Task<PrescriptionDto?> UpdatePrescriptionStatusAsync(string id, string status, string operatorName, CancellationToken ct = default);
    Task<PrescriptionDto?> CancelPrescriptionAsync(string id, CancelPrescriptionRequestDto req, string operatorName, CancellationToken ct = default);
    Task<PrescriptionDto?> AmendPrescriptionAsync(string id, AmendPrescriptionRequestDto req, string operatorName, CancellationToken ct = default);
    Task<List<MedicationCatalogItemDto>> GetMedicationCatalogAsync(string? search, string? category, CancellationToken ct = default);
    Task<SafetyCheckResultDto> CheckPrescriptionSafetyAsync(CheckPrescriptionSafetyRequestDto req, CancellationToken ct = default);

    // Invoices & Billing
    Task<List<InvoiceDto>> GetInvoicesAsync(string? patientId, string? branchId, string? status = null, CancellationToken ct = default);
    Task<InvoiceDto?> GetInvoiceByIdAsync(string id, CancellationToken ct = default);
    Task<InvoiceDto> CreateInvoiceAsync(InvoiceDto dto, string operatorName, CancellationToken ct = default);
    Task<InvoiceDto?> FinalizeInvoiceAsync(string id, FinalizeInvoiceRequestDto req, string operatorName, CancellationToken ct = default);
    Task<InvoiceDto?> CancelInvoiceAsync(string id, CancelInvoiceRequestDto req, string operatorName, CancellationToken ct = default);
    Task<InvoiceDto?> SetupPaymentPlanAsync(string id, SetupPaymentPlanRequestDto req, string operatorName, CancellationToken ct = default);

    // Payments, Deposits, Refunds & Ledger
    Task<List<PaymentDto>> GetPaymentsAsync(string? patientId, string? invoiceId = null, CancellationToken ct = default);
    Task<PaymentDto?> GetPaymentByIdAsync(string id, CancellationToken ct = default);
    Task<PaymentDto> RecordPaymentAsync(RecordPaymentRequestDto req, string operatorName, CancellationToken ct = default);
    Task<PaymentDto?> ProcessRefundAsync(ProcessRefundRequestDto req, string operatorName, CancellationToken ct = default);
    Task<PaymentDto?> AllocateDepositAsync(AllocateDepositRequestDto req, string operatorName, CancellationToken ct = default);
    Task<PatientBillingSummaryDto> GetPatientBillingSummaryAsync(string patientId, CancellationToken ct = default);


    // Inventory & Dental Supplies Management
    Task<List<InventoryItemDto>> GetInventoryAsync(string? category = null, string? branchId = null, string? status = null, string? search = null, CancellationToken ct = default);
    Task<InventoryItemDto?> GetInventoryItemByIdAsync(string id, CancellationToken ct = default);
    Task<InventoryItemDto> CreateInventoryItemAsync(InventoryItemDto dto, string operatorName, CancellationToken ct = default);
    Task<InventoryItemDto?> UpdateInventoryItemAsync(string id, InventoryItemDto dto, string operatorName, CancellationToken ct = default);
    Task<InventoryItemDto> AdjustStockAsync(string itemId, decimal delta, string reason, string operatorName, CancellationToken ct = default);
    Task<StockMovementDto> TransferStockAsync(StockTransferRequestDto req, string operatorName, CancellationToken ct = default);
    Task<List<StockMovementDto>> GetStockMovementsAsync(string? itemId = null, string? movementType = null, string? branchId = null, CancellationToken ct = default);
    Task<List<ProcedureMaterialConfigDto>> GetProcedureMaterialConfigsAsync(CancellationToken ct = default);
    Task<ProcedureMaterialConfigDto> SaveProcedureMaterialConfigAsync(ProcedureMaterialConfigDto dto, string operatorName, CancellationToken ct = default);
    Task<List<StockMovementDto>> RecordClinicalMaterialUsageAsync(RecordClinicalMaterialUsageDto req, string operatorName, CancellationToken ct = default);
    Task<List<PurchaseOrderDto>> GetPurchaseOrdersAsync(string? branchId = null, string? status = null, CancellationToken ct = default);
    Task<PurchaseOrderDto?> GetPurchaseOrderByIdAsync(string id, CancellationToken ct = default);
    Task<PurchaseOrderDto> CreatePurchaseOrderAsync(PurchaseOrderDto dto, string operatorName, CancellationToken ct = default);
    Task<PurchaseOrderDto> ReceiveGoodsAsync(ReceiveGoodsRequestDto req, string operatorName, CancellationToken ct = default);
    Task<InventoryValuationSummaryDto> GetInventoryValuationSummaryAsync(string? branchId = null, CancellationToken ct = default);

    // Sterilization
    // Sterilization & Instrument Tracking
    Task<List<SterilizationCycleDto>> GetSterilizationCyclesAsync(string? branchId, CancellationToken ct = default);
    Task<SterilizationCycleDto> RecordSterilizationCycleAsync(SterilizationCycleDto dto, string operatorName, CancellationToken ct = default);
    Task<SterilizationCycleDto> ReleaseSterilizationCycleAsync(ReleaseSterilizationCycleRequestDto dto, string operatorName, CancellationToken ct = default);
    Task<SterilizationCycleDto> FailSterilizationCycleAsync(FailSterilizationCycleRequestDto dto, string operatorName, CancellationToken ct = default);
    Task<List<SterilizationEquipmentDto>> GetSterilizationEquipmentAsync(string? branchId, CancellationToken ct = default);
    Task<SterilizationEquipmentDto> SaveSterilizationEquipmentAsync(SterilizationEquipmentDto dto, CancellationToken ct = default);
    Task<List<EquipmentMaintenanceRecordDto>> GetEquipmentMaintenanceRecordsAsync(string? equipmentKey, CancellationToken ct = default);
    Task<EquipmentMaintenanceRecordDto> RecordEquipmentMaintenanceAsync(EquipmentMaintenanceRecordDto dto, string operatorName, CancellationToken ct = default);
    Task<List<InstrumentSetDto>> GetInstrumentSetsAsync(string? branchId, string? status, CancellationToken ct = default);
    Task<InstrumentSetDto> SaveInstrumentSetAsync(InstrumentSetDto dto, CancellationToken ct = default);
    Task<List<InstrumentItemDto>> GetInstrumentsAsync(string? branchId, string? setKey, CancellationToken ct = default);
    Task<InstrumentItemDto> SaveInstrumentAsync(InstrumentItemDto dto, CancellationToken ct = default);
    Task<List<InstrumentEncounterUsageDto>> GetInstrumentEncounterUsagesAsync(string? encounterId, string? patientId, CancellationToken ct = default);
    Task<InstrumentEncounterUsageDto> RecordInstrumentUsageAsync(RecordInstrumentUsageRequestDto dto, string operatorName, CancellationToken ct = default);
    Task<SterilizationOverviewSummaryDto> GetSterilizationOverviewSummaryAsync(string? branchId, CancellationToken ct = default);

    // Dental Lab Cases & Providers
    Task<List<DentalLabCaseDto>> GetLabCasesAsync(string? branchId = null, string? status = null, string? providerId = null, string? patientId = null, CancellationToken ct = default);
    Task<DentalLabCaseDto?> GetLabCaseByIdAsync(string id, CancellationToken ct = default);
    Task<DentalLabCaseDto> SaveLabCaseAsync(DentalLabCaseDto dto, string operatorName, CancellationToken ct = default);
    Task<DentalLabCaseDto> UpdateLabCaseStatusAsync(string id, UpdateLabCaseStatusRequestDto req, string operatorName, CancellationToken ct = default);
    Task<List<LabProviderDto>> GetLabProvidersAsync(CancellationToken ct = default);
    Task<LabProviderDto> SaveLabProviderAsync(LabProviderDto dto, CancellationToken ct = default);
    Task<List<LabCaseCommunicationDto>> GetLabCommunicationsAsync(string labCaseId, CancellationToken ct = default);
    Task<LabCaseCommunicationDto> AddLabCommunicationAsync(AddLabCommunicationRequestDto req, CancellationToken ct = default);
    Task<List<LabCaseStatusHistoryDto>> GetLabCaseHistoryAsync(string labCaseId, CancellationToken ct = default);
    Task<LabCaseOverviewSummaryDto> GetLabOverviewSummaryAsync(string? branchId = null, CancellationToken ct = default);

    // Documents & Clinical Imaging
    Task<List<ClinicalDocumentDto>> GetDocumentsAsync(string? patientId, string? category = null, string? modality = null, int? toothNumber = null, string? encounterId = null, CancellationToken ct = default);
    Task<ClinicalDocumentDto?> GetDocumentByIdAsync(string id, CancellationToken ct = default);
    Task<ClinicalDocumentDto> AddDocumentAsync(ClinicalDocumentDto dto, string operatorName, CancellationToken ct = default);
    Task<ClinicalDocumentDto> UploadDocumentFileAsync(Stream fileStream, string fileName, string contentType, UploadDocumentRequestDto metadata, string operatorName, string operatorRole, CancellationToken ct = default);
    Task<ClinicalDocumentDto?> SaveAnnotationsAsync(string id, List<DocumentAnnotationDto> annotations, string operatorName, CancellationToken ct = default);
    Task<ClinicalDocumentDto?> AddDocumentVersionAsync(string id, Stream fileStream, string fileName, string contentType, string changeNotes, string operatorName, CancellationToken ct = default);
    Task<GenerateDownloadTokenResponseDto?> GenerateDownloadTokenAsync(string id, int expiryMinutes = 60, CancellationToken ct = default);
    Task<(Stream? Stream, string? ContentType, string? FileName)> GetDocumentStreamAsync(string id, string? token, CancellationToken ct = default);
    Task<bool> DeleteDocumentAsync(string id, string operatorName, CancellationToken ct = default);

    // Follow-ups, Recalls, and Preventive Care
    Task<List<RecallRecordDto>> GetRecallsAsync(string? branchId = null, string? status = null, string? recallType = null, string? patientId = null, CancellationToken ct = default);
    Task<RecallRecordDto?> GetRecallByIdAsync(string id, CancellationToken ct = default);
    Task<RecallRecordDto> SaveRecallAsync(RecallRecordDto dto, string operatorName, CancellationToken ct = default);
    Task<RecallRecordDto?> UpdateRecallStatusAsync(string id, UpdateRecallStatusRequestDto req, string operatorName, CancellationToken ct = default);
    Task<RecallCommunicationLogDto> SendRecallReminderAsync(string id, SendRecallReminderRequestDto req, string operatorName, CancellationToken ct = default);
    Task<AutomatedRecallScanResultDto> RunAutomatedRecallEngineAsync(string? branchId, string operatorName, CancellationToken ct = default);
    Task<List<RecallCommunicationLogDto>> GetRecallCommunicationsAsync(string recallId, CancellationToken ct = default);
    Task<List<RecallTemplateDto>> GetRecallTemplatesAsync(CancellationToken ct = default);
    Task<RecallTemplateDto> SaveRecallTemplateAsync(RecallTemplateDto dto, CancellationToken ct = default);
    Task<RecallOverviewSummaryDto> GetRecallOverviewSummaryAsync(string? branchId = null, CancellationToken ct = default);

    // Insurance & Claims Management
    Task<List<InsuranceProviderDto>> GetInsuranceProvidersAsync(CancellationToken ct = default);
    Task<InsuranceProviderDto?> GetInsuranceProviderByIdAsync(string id, CancellationToken ct = default);
    Task<InsuranceProviderDto> CreateInsuranceProviderAsync(InsuranceProviderDto dto, string operatorName, CancellationToken ct = default);
    Task<InsuranceProviderDto?> UpdateInsuranceProviderAsync(string id, InsuranceProviderDto dto, string operatorName, CancellationToken ct = default);

    Task<List<InsurancePlanDto>> GetInsurancePlansAsync(string? providerId = null, CancellationToken ct = default);
    Task<InsurancePlanDto?> GetInsurancePlanByIdAsync(string id, CancellationToken ct = default);
    Task<InsurancePlanDto> CreateInsurancePlanAsync(InsurancePlanDto dto, string operatorName, CancellationToken ct = default);
    Task<InsurancePlanDto?> UpdateInsurancePlanAsync(string id, InsurancePlanDto dto, string operatorName, CancellationToken ct = default);

    Task<List<PatientInsurancePolicyDto>> GetPatientPoliciesAsync(string? patientId = null, CancellationToken ct = default);
    Task<PatientInsurancePolicyDto?> GetPatientPolicyByIdAsync(string id, CancellationToken ct = default);
    Task<PatientInsurancePolicyDto> CreatePatientPolicyAsync(PatientInsurancePolicyDto dto, string operatorName, CancellationToken ct = default);
    Task<PatientInsurancePolicyDto?> UpdatePatientPolicyAsync(string id, PatientInsurancePolicyDto dto, string operatorName, CancellationToken ct = default);
    Task<EligibilityVerificationResult> VerifyPatientPolicyEligibilityAsync(string policyId, string operatorName, CancellationToken ct = default);

    Task<InsuranceEstimateResultDto> CalculateInsuranceEstimateAsync(InsuranceEstimateRequestDto req, CancellationToken ct = default);

    Task<List<PreauthorizationRequestDto>> GetPreauthorizationsAsync(string? patientId = null, string? status = null, CancellationToken ct = default);
    Task<PreauthorizationRequestDto?> GetPreauthorizationByIdAsync(string id, CancellationToken ct = default);
    Task<PreauthorizationRequestDto> CreatePreauthorizationAsync(PreauthorizationRequestDto dto, string operatorName, CancellationToken ct = default);
    Task<PreauthorizationRequestDto?> SubmitPreauthorizationAsync(string id, string operatorName, CancellationToken ct = default);
    Task<PreauthorizationRequestDto?> AdjudicatePreauthorizationAsync(string id, PreauthDecisionDto decision, string operatorName, CancellationToken ct = default);

    Task<List<DentalClaimDto>> GetDentalClaimsAsync(string? patientId = null, string? status = null, string? reconciliationStatus = null, CancellationToken ct = default);
    Task<DentalClaimDto?> GetDentalClaimByIdAsync(string id, CancellationToken ct = default);
    Task<DentalClaimDto> CreateDentalClaimAsync(DentalClaimDto dto, string operatorName, CancellationToken ct = default);
    Task<DentalClaimDto?> SubmitDentalClaimAsync(string id, string operatorName, CancellationToken ct = default);
    Task<DentalClaimDto?> AdjudicateDentalClaimAsync(AdjudicateClaimDto adjudication, string operatorName, CancellationToken ct = default);
    Task<DentalClaimDto?> ResubmitDentalClaimAsync(ResubmitClaimDto resubmit, string operatorName, CancellationToken ct = default);
    Task<DentalClaimDto?> ReconcileClaimPaymentAsync(ReconcileClaimPaymentDto reconcile, string operatorName, CancellationToken ct = default);
    Task<FormattedClaimPayload?> ExportClaimPayloadAsync(string claimId, CancellationToken ct = default);

    Task<InsuranceOverviewSummaryDto> GetInsuranceOverviewSummaryAsync(CancellationToken ct = default);

    // Dental Referral Management
    Task<List<DentalReferralDto>> GetReferralsAsync(string? branchId = null, string? status = null, string? priority = null, string? type = null, string? patientId = null, CancellationToken ct = default);
    Task<DentalReferralDto?> GetReferralByIdAsync(string id, CancellationToken ct = default);
    Task<DentalReferralDto> SaveReferralAsync(DentalReferralDto dto, string operatorName, CancellationToken ct = default);
    Task<DentalReferralDto> UpdateReferralStatusAsync(string id, UpdateReferralStatusRequestDto req, string operatorName, CancellationToken ct = default);
    Task<List<ReferralCommunicationDto>> GetReferralCommunicationsAsync(string referralId, CancellationToken ct = default);
    Task<ReferralCommunicationDto> AddReferralCommunicationAsync(AddReferralCommunicationRequestDto req, CancellationToken ct = default);
    Task<List<SpecialistDirectoryEntryDto>> GetSpecialistDirectoryAsync(CancellationToken ct = default);
    Task<SpecialistDirectoryEntryDto> SaveSpecialistDirectoryEntryAsync(SpecialistDirectoryEntryDto dto, CancellationToken ct = default);
    Task<ReferralOverviewSummaryDto> GetReferralOverviewSummaryAsync(string? branchId = null, CancellationToken ct = default);
    Task<string> GenerateReferralLetterHtmlAsync(string referralId, CancellationToken ct = default);

    // Staff, Dentist, and Clinic Management
    Task<List<DentistProfileDto>> GetDentistProfilesAsync(string? branchId = null, string? specialization = null, bool activeOnly = true, CancellationToken ct = default);
    Task<DentistProfileDto?> GetDentistProfileByIdAsync(string id, CancellationToken ct = default);
    Task<DentistProfileDto> SaveDentistProfileAsync(CreateOrUpdateDentistProfileDto dto, string operatorName, CancellationToken ct = default);
    Task<DentistProfileDto?> UpdateDentistAvailabilityAsync(string id, UpdateDentistAvailabilityDto req, string operatorName, CancellationToken ct = default);

    Task<List<StaffProfileDto>> GetStaffProfilesAsync(string? branchId = null, string? department = null, string? role = null, string? search = null, string? requestingUserRole = null, string? requestingUserId = null, CancellationToken ct = default);
    Task<StaffProfileDto?> GetStaffProfileByIdAsync(string id, string? requestingUserRole = null, string? requestingUserId = null, CancellationToken ct = default);
    Task<StaffProfileDto> SaveStaffProfileAsync(CreateOrUpdateStaffProfileDto dto, string operatorName, CancellationToken ct = default);
    Task<StaffProfileDto?> UpdateStaffAccountAccessAsync(string id, UpdateStaffAccountAccessDto req, string operatorName, CancellationToken ct = default);

    Task<List<StaffWorkScheduleDto>> GetStaffWorkSchedulesAsync(string? staffId = null, string? branchId = null, string? dayOfWeek = null, CancellationToken ct = default);
    Task<StaffWorkScheduleDto> SaveStaffWorkScheduleAsync(SaveStaffWorkScheduleDto dto, string operatorName, CancellationToken ct = default);
    Task<bool> DeleteStaffWorkScheduleAsync(string id, string operatorName, CancellationToken ct = default);

    Task<List<StaffLeaveDto>> GetStaffLeavesAsync(string? staffId = null, string? branchId = null, string? status = null, string? requestingUserRole = null, string? requestingUserId = null, CancellationToken ct = default);
    Task<StaffLeaveDto> ApplyStaffLeaveAsync(ApplyLeaveRequestDto req, string operatorName, CancellationToken ct = default);
    Task<StaffLeaveDto?> ReviewStaffLeaveAsync(string id, ReviewLeaveRequestDto req, string operatorName, CancellationToken ct = default);

    Task<List<StaffAttendanceDto>> GetStaffAttendancesAsync(string? date = null, string? staffId = null, string? branchId = null, CancellationToken ct = default);
    Task<StaffAttendanceDto> RecordClockInOutAsync(ClockInOutRequestDto req, string operatorName, CancellationToken ct = default);
    Task<StaffAttendanceDto> SaveManualAttendanceAsync(ManualAttendanceRequestDto req, string operatorName, CancellationToken ct = default);

    Task<List<StaffPayrollDto>> GetStaffPayrollsAsync(int? month = null, int? year = null, string? staffId = null, string? branchId = null, string? requestingUserRole = null, string? requestingUserId = null, CancellationToken ct = default);
    Task<StaffPayrollDto?> GetStaffPayrollByIdAsync(string id, string? requestingUserRole = null, string? requestingUserId = null, CancellationToken ct = default);
    Task<List<StaffPayrollDto>> GenerateMonthlyPayrollAsync(GeneratePayrollRequestDto req, string operatorName, CancellationToken ct = default);
    Task<StaffPayrollDto?> UpdatePayrollStatusAsync(string id, UpdatePayrollStatusDto req, string operatorName, CancellationToken ct = default);

    Task<List<StaffDocumentDto>> GetStaffDocumentsAsync(string? staffId = null, string? requestingUserRole = null, string? requestingUserId = null, CancellationToken ct = default);
    Task<StaffDocumentDto> UploadStaffDocumentAsync(UploadStaffDocumentDto req, string operatorName, CancellationToken ct = default);
    Task<bool> DeleteStaffDocumentAsync(string id, string operatorName, CancellationToken ct = default);

    Task<List<StaffPerformanceReportDto>> GetStaffPerformanceReportsAsync(string? branchId = null, int? month = null, int? year = null, CancellationToken ct = default);
    Task<StaffOverviewSummaryDto> GetStaffOverviewSummaryAsync(string? branchId = null, CancellationToken ct = default);

    // Metrics & Audit
    Task<DashboardMetricsDto> GetDashboardMetricsAsync(string? branchId, CancellationToken ct = default);
    Task<List<AuditLogDto>> GetAuditLogsAsync(CancellationToken ct = default);

    // Multi-Branch and Multi-Tenant Operations
    Task<BranchDto?> GetBranchByIdAsync(string id, CancellationToken ct = default);
    Task<BranchDto> SaveBranchAsync(CreateOrUpdateBranchDto dto, string operatorName, CancellationToken ct = default);
    Task<BranchDto?> UpdateBranchSettingsAsync(string branchId, BranchSettingsDto settings, string operatorName, CancellationToken ct = default);
    
    Task<List<BranchPricingRuleDto>> GetBranchPricingRulesAsync(string? branchId = null, string? procedureCode = null, CancellationToken ct = default);
    Task<BranchPricingRuleDto> SaveBranchPricingRuleAsync(SaveBranchPricingRuleDto dto, string operatorName, CancellationToken ct = default);
    Task<bool> DeleteBranchPricingRuleAsync(string id, string operatorName, CancellationToken ct = default);
    Task<ResolvedProcedurePriceDto> ResolveProcedurePriceAsync(string branchId, string procedureCode, decimal defaultBasePrice = 0, CancellationToken ct = default);

    Task<List<StockTransferDto>> GetStockTransfersAsync(string? sourceBranchId = null, string? destinationBranchId = null, string? status = null, CancellationToken ct = default);
    Task<StockTransferDto?> GetStockTransferByIdAsync(string id, CancellationToken ct = default);
    Task<StockTransferDto> CreateStockTransferAsync(CreateStockTransferRequestDto req, string operatorName, CancellationToken ct = default);
    Task<StockTransferDto?> UpdateStockTransferStatusAsync(string id, UpdateStockTransferStatusDto req, string operatorName, CancellationToken ct = default);

    Task<List<CrossBranchAccessLogDto>> GetCrossBranchAccessLogsAsync(string? patientId = null, string? accessingBranchId = null, CancellationToken ct = default);
    Task<CrossBranchAccessLogDto> LogCrossBranchAccessAsync(LogCrossBranchAccessRequestDto req, string userId, string userName, string userRole, CancellationToken ct = default);

    Task<ConsolidatedBranchPerformanceDto> GetConsolidatedBranchPerformanceAsync(CancellationToken ct = default);

    // Reports and Business Analytics
    Task<PatientAnalyticsReportDto> GetPatientAnalyticsReportAsync(ReportFilterDto filter, CancellationToken ct = default);
    Task<AppointmentAnalyticsReportDto> GetAppointmentAnalyticsReportAsync(ReportFilterDto filter, CancellationToken ct = default);
    Task<ClinicalAnalyticsReportDto> GetClinicalAnalyticsReportAsync(ReportFilterDto filter, CancellationToken ct = default);
    Task<FinancialAnalyticsReportDto> GetFinancialAnalyticsReportAsync(ReportFilterDto filter, string? requestingUserRole = null, CancellationToken ct = default);
    Task<InventoryAnalyticsReportDto> GetInventoryAnalyticsReportAsync(ReportFilterDto filter, CancellationToken ct = default);
    Task<ExportResultDto> ExportReportAsync(ReportExportRequestDto req, string userId, string userName, string userRole, CancellationToken ct = default);

    // Notifications and Communication Center
    Task<List<NotificationMessageDto>> GetNotificationsAsync(NotificationFilterDto filter, CancellationToken ct = default);
    Task<NotificationMessageDto?> GetNotificationByIdAsync(string id, CancellationToken ct = default);
    Task<bool> MarkNotificationReadAsync(string id, bool isRead, CancellationToken ct = default);
    Task<int> MarkAllNotificationsReadAsync(string? userId = null, string? role = null, string? branchId = null, CancellationToken ct = default);
    Task<NotificationMessageDto> DispatchNotificationAsync(DispatchNotificationRequestDto req, string operatorName, CancellationToken ct = default);
    Task<List<NotificationDeliveryLogDto>> GetDeliveryLogsAsync(string? notificationId = null, string? channel = null, string? status = null, CancellationToken ct = default);
    Task<RetryDeliveryResultDto> RetryDeliveryLogAsync(string logId, string operatorName, CancellationToken ct = default);
    Task<List<NotificationTemplateDto>> GetNotificationTemplatesAsync(string? eventName = null, string? channel = null, CancellationToken ct = default);
    Task<NotificationTemplateDto> SaveNotificationTemplateAsync(NotificationTemplateDto dto, string operatorName, CancellationToken ct = default);
    Task<bool> DeleteNotificationTemplateAsync(string id, string operatorName, CancellationToken ct = default);
    Task<UserNotificationPreferenceDto> GetUserNotificationPreferencesAsync(string userId, string? userType = null, CancellationToken ct = default);
    Task<UserNotificationPreferenceDto> SaveUserNotificationPreferencesAsync(UserNotificationPreferenceDto dto, string operatorName, CancellationToken ct = default);
    Task<NotificationOverviewStatsDto> GetNotificationOverviewStatsAsync(string? branchId = null, CancellationToken ct = default);
    Task<List<NotificationEventDefinitionDto>> GetNotificationEventDefinitionsAsync(CancellationToken ct = default);
    Task<int> ProcessPendingDeliveriesBackgroundAsync(CancellationToken ct = default);

    // Consent, Compliance, and Clinical Safety
    Task<List<ConsentFormTemplateDto>> GetConsentTemplatesAsync(string? category = null, bool activeOnly = true, CancellationToken ct = default);
    Task<ConsentFormTemplateDto?> GetConsentTemplateByIdAsync(string id, CancellationToken ct = default);
    Task<ConsentFormTemplateDto> SaveConsentTemplateAsync(SaveConsentTemplateRequest req, string operatorName, CancellationToken ct = default);
    Task<List<PatientConsentRecordDto>> GetPatientConsentsAsync(string? patientId = null, string? category = null, string? status = null, string? branchId = null, CancellationToken ct = default);
    Task<PatientConsentRecordDto?> GetConsentByIdAsync(string id, CancellationToken ct = default);
    Task<PatientConsentRecordDto> CreateConsentRecordAsync(CreateConsentRecordRequest req, string operatorName, CancellationToken ct = default);
    Task<PatientConsentRecordDto?> WithdrawConsentRecordAsync(string id, WithdrawConsentRequest req, string operatorName, CancellationToken ct = default);
    Task<PatientConsentRecordDto?> ToggleLegalHoldAsync(string id, LegalHoldRequest req, string operatorName, CancellationToken ct = default);
    Task<List<ConsentAuditEntryDto>> GetConsentAuditHistoryAsync(string? consentRecordId = null, string? patientId = null, CancellationToken ct = default);
    Task<ConsentComplianceOverviewDto> GetConsentComplianceOverviewAsync(string? branchId = null, CancellationToken ct = default);

    // Settings and Configuration
    Task<ClinicMasterSettingsDto> GetMasterSettingsAsync(string? requestingUserRole = null, CancellationToken ct = default);
    Task<ClinicMasterSettingsDto> UpdateMasterSettingsAsync(UpdateClinicSettingsRequest req, string operatorName, string requestingUserRole, CancellationToken ct = default);
    Task<TriggerBackupResultDto> TriggerSystemBackupAsync(string operatorName, string requestingUserRole, CancellationToken ct = default);

    // Core Schema Audit & Normalized Entities
    Task<SchemaAuditReportDto> GetSchemaAuditReportAsync(CancellationToken ct = default);
    Task<List<RoleDto>> GetCoreRolesAsync(CancellationToken ct = default);
    Task<List<PermissionDto>> GetCorePermissionsAsync(CancellationToken ct = default);
    Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken ct = default);
    Task<TenantDto?> GetTenantInfoAsync(CancellationToken ct = default);
    Task<ClinicDto?> GetClinicInfoAsync(CancellationToken ct = default);

    // Enterprise Audit Trail & Record Integrity
    Task<AuditPagedResultDto<AuditLogEntryDto>> GetAuditTrailLogsAsync(AuditFilterDto filter, CancellationToken ct = default);
    Task<AuditLogEntryDto> RecordAuditLogAsync(CreateAuditLogRequest req, string userId, string userName, string userRole, string? ipAddress = null, string? userAgent = null, CancellationToken ct = default);
    Task<AuditLogEntryDto> TrackSensitiveAccessAsync(TrackSensitiveAccessRequest req, string userId, string userName, string userRole, string? ipAddress = null, string? userAgent = null, CancellationToken ct = default);
    Task<ClinicalNoteAmendmentDto> AmendClinicalNoteAsync(AmendClinicalNoteRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<List<ClinicalNoteAmendmentDto>> GetClinicalNoteAmendmentsAsync(string noteOrEncounterId, CancellationToken ct = default);
    Task<PaymentReversalDto> ReversePaymentAsync(ReversePaymentRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<List<PaymentReversalDto>> GetPaymentReversalsAsync(string? paymentId = null, string? patientId = null, CancellationToken ct = default);
    Task<InvoiceVoidRecordDto> VoidInvoiceAsync(VoidInvoiceRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<List<InvoiceVoidRecordDto>> GetInvoiceVoidRecordsAsync(string? invoiceId = null, string? patientId = null, CancellationToken ct = default);
    Task<IntegrityCheckResultDto> VerifyRecordIntegrityAsync(CancellationToken ct = default);

    // Optional Controlled AI Integration Layer
    Task<AiProviderConfigDto> GetAiConfigurationAsync(CancellationToken ct = default);
    Task<AiProviderConfigDto> UpdateAiConfigurationAsync(UpdateAiConfigPayload req, string operatorName, CancellationToken ct = default);
    Task<AiDraftResultDto> SummarizeVisitsAsync(SummarizeVisitsRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiDraftResultDto> DraftClinicalNoteAsync(DraftClinicalNoteRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiDraftResultDto> SummarizeDentalReportAsync(SummarizeDentalReportRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiDraftResultDto> GeneratePatientFriendlyExplanationAsync(GeneratePatientFriendlyExplanationRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiDraftResultDto> DetectMissingClinicalInfoAsync(DetectMissingClinicalInfoRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiDraftResultDto> GenerateAdminReportInsightAsync(GenerateAdminReportInsightRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiDraftResultDto> DraftRecallMessageAsync(DraftRecallMessageRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiDraftResultDto> SearchApprovedDocumentationAsync(SearchApprovedDocumentationRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<AiAuditRecordDto> ApplyAiDraftToRecordAsync(ApplyAiDraftToRecordRequest req, string userId, string userName, string userRole, CancellationToken ct = default);
    Task<List<AiAuditRecordDto>> GetAiAuditRecordsAsync(string? patientId = null, string? featureKey = null, CancellationToken ct = default);
    Task<List<ClinicDocumentationArticleDto>> GetApprovedDocumentationArticlesAsync(string? category = null, CancellationToken ct = default);

    // Performance & Reliability: Server-Side Paged Queries for High-Volume Entities
    Task<PagedResult<PatientDto>> GetPagedPatientsAsync(string? search, string? branchId, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<AppointmentDto>> GetPagedAppointmentsAsync(string? date, string? branchId, string? dentistId, string? status, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<ClinicalEncounterDto>> GetPagedEncountersAsync(string? patientId, string? branchId, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<InvoiceDto>> GetPagedInvoicesAsync(string? patientId, string? branchId, string? status, int page, int pageSize, CancellationToken ct = default);

    // Backup Verification & Testing
    Task<BackupRestorationTestResultDto> TestBackupRestorationAsync(string backupId, string operatorName, string requestingUserRole, CancellationToken ct = default);
}

