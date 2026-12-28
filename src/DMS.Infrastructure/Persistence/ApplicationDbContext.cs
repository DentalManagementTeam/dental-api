using System.Linq.Expressions;
using System.Reflection;
using DMS.Application.Common.Interfaces;
using DMS.Domain.Common;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    private Dictionary<int, string>? _patientKeysById;
    private Dictionary<string, int>? _patientIdsByKey;

    public async Task LoadPatientLinksAsync(CancellationToken ct = default)
    {
        if (_patientKeysById != null)
        {
            return;
        }

        var rows = await Patients.AsNoTracking().Select(p => new { p.Id, p.Key }).ToListAsync(ct);
        _patientKeysById = rows.GroupBy(p => p.Id).ToDictionary(g => g.Key, g => g.First().Key);
        _patientIdsByKey = rows.Where(p => !string.IsNullOrWhiteSpace(p.Key)).GroupBy(p => p.Key).ToDictionary(g => g.Key, g => g.First().Id);
    }

    public async Task<int> PatientRowIdAsync(string? key, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return 0;
        }

        await LoadPatientLinksAsync(ct);
        if (_patientIdsByKey!.TryGetValue(key, out var id))
        {
            return id;
        }

        return int.TryParse(key, out var numeric) && _patientKeysById!.ContainsKey(numeric) ? numeric : 0;
    }

    public string PatientKey(int id)
    {
        if (_patientKeysById != null && _patientKeysById.TryGetValue(id, out var key))
        {
            return key;
        }

        return string.Empty;
    }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<DentalChair> Chairs => Set<DentalChair>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<ToothChartRecord> ToothCharts => Set<ToothChartRecord>();
    public DbSet<ClinicalEncounter> Encounters => Set<ClinicalEncounter>();
    public DbSet<TreatmentPlan> TreatmentPlans => Set<TreatmentPlan>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<ProcedureMaterialConfig> ProcedureMaterialConfigs => Set<ProcedureMaterialConfig>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<SterilizationCycle> SterilizationCycles => Set<SterilizationCycle>();
    public DbSet<SterilizationEquipment> SterilizationEquipment => Set<SterilizationEquipment>();
    public DbSet<EquipmentMaintenanceRecord> EquipmentMaintenanceRecords => Set<EquipmentMaintenanceRecord>();
    public DbSet<InstrumentSet> InstrumentSets => Set<InstrumentSet>();
    public DbSet<InstrumentItem> Instruments => Set<InstrumentItem>();
    public DbSet<InstrumentEncounterUsage> InstrumentEncounterUsages => Set<InstrumentEncounterUsage>();
    public DbSet<DentalLabCase> LabCases => Set<DentalLabCase>();
    public DbSet<LabProvider> LabProviders => Set<LabProvider>();
    public DbSet<LabCaseCommunication> LabCaseCommunications => Set<LabCaseCommunication>();
    public DbSet<LabCaseStatusHistory> LabCaseStatusHistories => Set<LabCaseStatusHistory>();
    public DbSet<ClinicalDocument> Documents => Set<ClinicalDocument>();
    public DbSet<RecallRecord> Recalls => Set<RecallRecord>();
    public DbSet<RecallCommunicationLog> RecallCommunicationLogs => Set<RecallCommunicationLog>();
    public DbSet<RecallTemplate> RecallTemplates => Set<RecallTemplate>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<RecordStatusLookup> RecordStatuses => Set<RecordStatusLookup>();
    public DbSet<InsuranceProvider> InsuranceProviders => Set<InsuranceProvider>();
    public DbSet<InsurancePlan> InsurancePlans => Set<InsurancePlan>();
    public DbSet<PatientInsurancePolicy> PatientInsurancePolicies => Set<PatientInsurancePolicy>();
    public DbSet<PreauthorizationRequest> Preauthorizations => Set<PreauthorizationRequest>();
    public DbSet<DentalClaim> DentalClaims => Set<DentalClaim>();
    public DbSet<DentalReferral> DentalReferrals => Set<DentalReferral>();
    public DbSet<ReferralCommunication> ReferralCommunications => Set<ReferralCommunication>();
    public DbSet<SpecialistDirectoryEntry> SpecialistDirectory => Set<SpecialistDirectoryEntry>();
    public DbSet<DentistProfile> DentistProfiles => Set<DentistProfile>();
    public DbSet<StaffProfile> StaffProfiles => Set<StaffProfile>();
    public DbSet<StaffWorkSchedule> StaffWorkSchedules => Set<StaffWorkSchedule>();
    public DbSet<StaffLeave> StaffLeaves => Set<StaffLeave>();
    public DbSet<StaffAttendance> StaffAttendances => Set<StaffAttendance>();
    public DbSet<StaffPayroll> StaffPayrolls => Set<StaffPayroll>();
    public DbSet<StaffDocument> StaffDocuments => Set<StaffDocument>();
    public DbSet<BranchPricingRule> BranchPricingRules => Set<BranchPricingRule>();
    public DbSet<StockTransfer> StockTransfers => Set<StockTransfer>();
    public DbSet<CrossBranchAccessLog> CrossBranchAccessLogs => Set<CrossBranchAccessLog>();
    public DbSet<NotificationMessage> NotificationMessages => Set<NotificationMessage>();
    public DbSet<NotificationDeliveryLog> NotificationDeliveryLogs => Set<NotificationDeliveryLog>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
    public DbSet<UserNotificationPreference> UserNotificationPreferences => Set<UserNotificationPreference>();
    public DbSet<ConsentFormTemplate> ConsentFormTemplates => Set<ConsentFormTemplate>();
    public DbSet<PatientConsentRecord> PatientConsentRecords => Set<PatientConsentRecord>();
    public DbSet<ConsentAuditEntry> ConsentAuditEntries => Set<ConsentAuditEntry>();
    public DbSet<ClinicalSafetyComplianceRecord> ClinicalSafetyComplianceRecords => Set<ClinicalSafetyComplianceRecord>();
    public DbSet<ClinicSystemSetting> ClinicSystemSettings => Set<ClinicSystemSetting>();

    // Normalized Core Entity DbSets
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<PatientContact> PatientContacts => Set<PatientContact>();
    public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();
    public DbSet<PatientMedicalHistory> PatientMedicalHistories => Set<PatientMedicalHistory>();
    public DbSet<PatientAllergy> PatientAllergies => Set<PatientAllergy>();
    public DbSet<PatientMedication> PatientMedications => Set<PatientMedication>();
    public DbSet<AppointmentStatusHistory> AppointmentStatusHistories => Set<AppointmentStatusHistory>();
    public DbSet<ClinicalNote> ClinicalNotes => Set<ClinicalNote>();
    public DbSet<ClinicalDiagnosis> ClinicalDiagnoses => Set<ClinicalDiagnosis>();
    public DbSet<ToothSurfaceFinding> ToothSurfaceFindings => Set<ToothSurfaceFinding>();
    public DbSet<PeriodontalExamination> PeriodontalExaminations => Set<PeriodontalExamination>();
    public DbSet<TreatmentPlanItem> TreatmentPlanItems => Set<TreatmentPlanItem>();
    public DbSet<ProcedureCatalog> ProcedureCatalogs => Set<ProcedureCatalog>();
    public DbSet<CompletedProcedure> CompletedProcedures => Set<CompletedProcedure>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
    public DbSet<ImagingStudy> ImagingStudies => Set<ImagingStudy>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<PaymentAllocation> PaymentAllocations => Set<PaymentAllocation>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<CreditNote> CreditNotes => Set<CreditNote>();
    public DbSet<InsuranceClaimItem> InsuranceClaimItems => Set<InsuranceClaimItem>();
    public DbSet<InventoryBatch> InventoryBatches => Set<InventoryBatch>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<SterilizationLoad> SterilizationLoads => Set<SterilizationLoad>();
    public DbSet<ClinicalNoteAmendment> ClinicalNoteAmendments => Set<ClinicalNoteAmendment>();
    public DbSet<PaymentReversal> PaymentReversals => Set<PaymentReversal>();
    public DbSet<InvoiceVoidRecord> InvoiceVoidRecords => Set<InvoiceVoidRecord>();
    public DbSet<AiProviderConfiguration> AiProviderConfigurations => Set<AiProviderConfiguration>();
    public DbSet<AiAuditRecord> AiAuditRecords => Set<AiAuditRecord>();
    public DbSet<ClinicDocumentationArticle> ClinicDocumentationArticles => Set<ClinicDocumentationArticle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        RegisterDomainEntities(modelBuilder);
        ApplyBusinessKeyLengths(modelBuilder);
        ConfigureRecordStatusLookup(modelBuilder);
        ApplyDecimalPrecision(modelBuilder);
        ApplySoftDeleteFilters(modelBuilder);
        ApplyPerformanceIndexes(modelBuilder);
    }

    private static void RegisterDomainEntities(ModelBuilder modelBuilder)
    {
        var domainAssembly = typeof(BaseEntity).Assembly;
        var entityTypes = domainAssembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsClass: true, IsGenericType: false })
            .Where(t => typeof(BaseEntity).IsAssignableFrom(t))
            .OrderBy(t => t.Name);

        foreach (var entityType in entityTypes)
        {
            modelBuilder.Entity(entityType);
        }
    }

    private static void ApplyBusinessKeyLengths(ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            var key = entity.FindProperty("Key");
            if (key?.ClrType == typeof(string))
            {
                key.SetMaxLength(64);
            }
        }
    }

    private static void ConfigureRecordStatusLookup(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RecordStatusLookup>(builder =>
        {
            builder.ToTable("RecordStatus");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();
            builder.Property(e => e.Name).HasMaxLength(64).IsRequired();
            builder.Property(e => e.Description).HasMaxLength(256);

            builder.HasData(Enum.GetValues<RecordStatus>()
                .Select(status => new RecordStatusLookup
                {
                    Id = (int)status,
                    Name = status.ToString()
                }));
        });
    }

    private static void ApplyDecimalPrecision(ModelBuilder modelBuilder)
    {
        var decimalProperties = modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

        foreach (var property in decimalProperties)
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }
    }

    private static void ApplySoftDeleteFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(ISoftDeletable).IsAssignableFrom(t.ClrType) && t.BaseType is null))
        {
            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var filter = Expression.Lambda(
                Expression.Equal(
                    Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted)),
                    Expression.Constant(false)),
                parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
        }
    }

    private static void ApplyPerformanceIndexes(ModelBuilder modelBuilder)
    {
        // Patient Indexes for common search and branch filters
        modelBuilder.Entity<Patient>(b =>
        {
            b.HasIndex(e => new { e.PreferredBranchId, e.Status });
            b.HasIndex(e => new { e.LastName, e.FirstName });
            b.HasIndex(e => e.Phone);
            b.HasIndex(e => e.PatientNumber);
            b.HasIndex(e => e.NationalId);
        });

        // Appointment Indexes for calendar queries by date/chair/dentist
        modelBuilder.Entity<Appointment>(b =>
        {
            b.HasIndex(e => new { e.BranchId, e.Date, e.Status });
            b.HasIndex(e => new { e.DentistId, e.Date });
            b.HasIndex(e => new { e.PatientId, e.Date });
            b.HasIndex(e => e.AppointmentNumber);
        });

        // ClinicalEncounter Indexes for patient dossier and chairside lookups
        modelBuilder.Entity<ClinicalEncounter>(b =>
        {
            b.HasIndex(e => new { e.PatientId, e.Date });
            b.HasIndex(e => new { e.BranchId, e.Date });
            b.HasIndex(e => new { e.DentistId, e.Date });
            b.HasIndex(e => e.EncounterNumber);
            b.HasIndex(e => e.Status);
        });

        // Invoice Indexes for ledger and billing queries
        modelBuilder.Entity<Invoice>(b =>
        {
            b.HasIndex(e => new { e.BranchId, e.Status, e.Date });
            b.HasIndex(e => new { e.PatientId, e.Date });
            b.HasIndex(e => e.InvoiceNumber);
        });

        // Payment Indexes for cashier settlement & reconciliation
        modelBuilder.Entity<Payment>(b =>
        {
            b.HasIndex(e => e.InvoiceId);
            b.HasIndex(e => new { e.PatientId, e.Date });
            b.HasIndex(e => e.ReceiptNumber);
            b.HasIndex(e => e.IdempotencyKey);
        });

        // ToothChartRecord Indexes for fast odontogram loading
        modelBuilder.Entity<ToothChartRecord>(b =>
        {
            b.HasIndex(e => new { e.PatientId, e.ToothNumber });
        });

        // TreatmentPlan Indexes
        modelBuilder.Entity<TreatmentPlan>(b =>
        {
            b.HasIndex(e => new { e.PatientId, e.Status });
        });

        // Prescription Indexes
        modelBuilder.Entity<Prescription>(b =>
        {
            b.HasIndex(e => new { e.PatientId, e.Date });
            b.HasIndex(e => e.PrescriptionNumber);
        });

        // NotificationMessage Indexes for user inbox & dispatching
        modelBuilder.Entity<NotificationMessage>(b =>
        {
            b.HasIndex(e => new { e.RecipientUserId, e.IsRead, e.CreatedAtUtc });
            b.HasIndex(e => new { e.BranchId, e.Status });
            b.HasIndex(e => e.Event);
        });

        // NotificationDeliveryLog Indexes for worker retry polling
        modelBuilder.Entity<NotificationDeliveryLog>(b =>
        {
            b.HasIndex(e => new { e.NotificationMessageKey, e.Status });
            b.HasIndex(e => e.SentAtUtc);
        });

        // AuditLog Indexes for compliance & investigation
        modelBuilder.Entity<AuditLog>(b =>
        {
            b.HasIndex(e => new { e.TenantId, e.BranchId, e.Timestamp });
            b.HasIndex(e => new { e.EntityType, e.EntityId });
            b.HasIndex(e => new { e.UserId, e.Timestamp });
        });

        // AiAuditRecord Indexes for draft signoff & safety checks
        modelBuilder.Entity<AiAuditRecord>(b =>
        {
            b.HasIndex(e => new { e.TenantId, e.PatientId, e.CreatedDateTime });
            b.HasIndex(e => new { e.FeatureKey, e.Status });
        });

        // InventoryItem Indexes for low-stock scans
        modelBuilder.Entity<InventoryItem>(b =>
        {
            b.HasIndex(e => new { e.Category, e.CurrentStock });
            b.HasIndex(e => e.Sku);
        });
    }
}
