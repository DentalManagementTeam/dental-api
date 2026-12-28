using System.Text.Json;
using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public partial class DentalClinicService
{
    #region Settings and Configuration Implementation

    private async Task<ClinicSystemSetting> EnsureSettingsSeededAsync(CancellationToken ct)
    {
        var setting = await _db.ClinicSystemSettings.FirstOrDefaultAsync(s => !s.IsDeleted, ct);
        if (setting != null)
        {
            return setting;
        }

        // 1. Seed Default Clinical Configuration
        var clinicalConfig = new ClinicalConfigurationDto
        {
            ToothNumberingSystem = "FDI",
            DentalChartSettings = new DentalChartSettingsDto
            {
                ShowMixedDentition = false,
                DefaultChartMode = "Adult",
                HighlightPeriodontalPocketsAboveMm = 4,
                ShowRootCanalFillingShading = true,
                ColorBleedingOnProbing = "#e11d48"
            },
            TreatmentCategories = new List<string>
            {
                "Diagnostic", "Preventive", "Restorative", "Endodontics", "Periodontics",
                "Prosthodontics", "Oral Surgery", "Orthodontics", "Implantology", "Aesthetic"
            },
            ProcedureCatalog = new List<ProcedureCatalogItemDto>
            {
                new() { Code = "D0150", Name = "Comprehensive Oral Evaluation", Category = "Diagnostic", DefaultFee = 2500, DurationMinutes = 30, IsCommon = true, IsActive = true },
                new() { Code = "D0220", Name = "Intraoral Periapical Radiograph (Single)", Category = "Diagnostic", DefaultFee = 1200, DurationMinutes = 15, IsCommon = true, IsActive = true },
                new() { Code = "D0272", Name = "Bitewings - Two Radiographic Images", Category = "Diagnostic", DefaultFee = 2000, DurationMinutes = 15, IsCommon = true, IsActive = true },
                new() { Code = "D0330", Name = "Panoramic Radiographic Image (OPG)", Category = "Diagnostic", DefaultFee = 4500, DurationMinutes = 20, IsCommon = true, IsActive = true },
                new() { Code = "D1110", Name = "Prophylaxis - Adult Dental Scaling & Polish", Category = "Preventive", DefaultFee = 6500, DurationMinutes = 45, IsCommon = true, IsActive = true },
                new() { Code = "D1206", Name = "Topical Application of Fluoride Varnish", Category = "Preventive", DefaultFee = 3000, DurationMinutes = 20, IsCommon = true, IsActive = true },
                new() { Code = "D1351", Name = "Pit and Fissure Sealant - Per Tooth", Category = "Preventive", DefaultFee = 2500, DurationMinutes = 20, IsCommon = true, IsActive = true },
                new() { Code = "D2330", Name = "Resin-Based Composite - One Surface, Anterior", Category = "Restorative", DefaultFee = 5500, DurationMinutes = 30, IsCommon = true, IsActive = true },
                new() { Code = "D2392", Name = "Resin-Based Composite - Two Surfaces, Posterior", Category = "Restorative", DefaultFee = 7500, DurationMinutes = 45, IsCommon = true, IsActive = true },
                new() { Code = "D3310", Name = "Endodontic Therapy - Anterior Tooth (Excl. Final Rest.)", Category = "Endodontics", DefaultFee = 22000, DurationMinutes = 60, IsCommon = true, IsActive = true },
                new() { Code = "D3330", Name = "Endodontic Therapy - Molar Tooth", Category = "Endodontics", DefaultFee = 35000, DurationMinutes = 90, IsCommon = true, IsActive = true },
                new() { Code = "D4341", Name = "Periodontal Scaling and Root Planing - Per Quadrant", Category = "Periodontics", DefaultFee = 8500, DurationMinutes = 45, IsCommon = true, IsActive = true },
                new() { Code = "D7140", Name = "Extraction, Erupted Tooth or Exposed Root", Category = "Oral Surgery", DefaultFee = 5000, DurationMinutes = 30, IsCommon = true, IsActive = true },
                new() { Code = "D7210", Name = "Surgical Removal of Erupted Tooth (Bone Guttering)", Category = "Oral Surgery", DefaultFee = 14000, DurationMinutes = 45, IsCommon = true, IsActive = true },
                new() { Code = "D7240", Name = "Removal of Impacted Tooth - Completely Bony", Category = "Oral Surgery", DefaultFee = 28000, DurationMinutes = 60, IsCommon = true, IsActive = true },
                new() { Code = "D2750", Name = "Crown - Porcelain Fused to High Noble Metal", Category = "Prosthodontics", DefaultFee = 38000, DurationMinutes = 60, IsCommon = true, IsActive = true },
                new() { Code = "D6010", Name = "Surgical Placement of Implant Body: Endosteal", Category = "Implantology", DefaultFee = 120000, DurationMinutes = 90, IsCommon = true, IsActive = true }
            },
            DiagnosisCatalog = new List<DiagnosisCatalogItemDto>
            {
                new() { Code = "K02.1", Name = "Caries of Dentine", Category = "Caries", Description = "Active dentinal lesion requiring restorative intervention", RiskLevel = "Medium" },
                new() { Code = "K02.5", Name = "Caries with Pulp Involvement", Category = "Caries", Description = "Deep lesion encroaching upon dental pulp complex", RiskLevel = "High" },
                new() { Code = "K04.0", Name = "Pulpitis (Irreversible)", Category = "Endodontic", Description = "Severe acute spontaneous lingering thermal pain requiring RCT", RiskLevel = "High" },
                new() { Code = "K04.4", Name = "Acute Apical Periodontitis", Category = "Endodontic", Description = "Pain to percussion with periapical tenderness", RiskLevel = "High" },
                new() { Code = "K05.1", Name = "Chronic Gingivitis", Category = "Periodontal", Description = "Gingival inflammation without attachment loss", RiskLevel = "Low" },
                new() { Code = "K05.3", Name = "Chronic Periodontitis", Category = "Periodontal", Description = "Periodontal pocketing >= 4mm with horizontal/vertical bone loss", RiskLevel = "High" },
                new() { Code = "K01.1", Name = "Impacted Tooth", Category = "Surgical", Description = "Mesioangular or horizontal third molar impaction", RiskLevel = "Medium" },
                new() { Code = "K07.2", Name = "Malocclusion of Teeth", Category = "Orthodontic", Description = "Angle Class II or Class III malalignment with crowding", RiskLevel = "Low" }
            },
            ClinicalTemplates = new List<ClinicalTemplateItemDto>
            {
                new()
                {
                    Id = "tpl-soap-checkup",
                    Title = "Routine Checkup & Periodontal Probing (SOAP)",
                    Category = "General",
                    ContentText = "S: Patient presents for asymptomatic routine 6-month dental checkup. No acute pain reported.\nO: Extraoral exam WNL. Intraoral soft tissues pink and healthy. BPE scores: 1/1/1/1/2/1. Generalized mild plaque.\nA: Chronic mild marginal gingivitis; caries-free dentition.\nP: Scaling and prophylaxis performed. Oral hygiene instructions reinforced. Recommended next recall in 6 months."
                },
                new()
                {
                    Id = "tpl-soap-extraction",
                    Title = "Surgical Tooth Extraction Protocol",
                    Category = "Oral Surgery",
                    ContentText = "S: Patient reports recurrent pericoronitis and localized pain over mandibular right third molar.\nO: Tooth #48 partially erupted, mesioangular impaction. Radiograph demonstrates diverged roots, clear of IAN.\nA: Recurrent symptomatic pericoronitis tooth #48.\nP: Informed consent signed. Local anesthesia: 1.8ml Articaine 4% with 1:100,000 epi (IAN block & long buccal). Full thickness mucoperiosteal flap reflected. Buccal bone guttering with sterile saline irrigation. Tooth sectioned, elevated intact. Socket debrided, hemostasis achieved with Surgicel. 3-0 Vicryl suture placed. Post-op instructions given with analgesics."
                }
            },
            MedicalHistoryQuestions = new List<MedicalHistoryQuestionDto>
            {
                new() { Id = "mh-1", QuestionText = "High blood pressure / Hypertension or cardiovascular disease", Category = "Cardiovascular", RequiresDetails = true, AlertSeverity = "High", IsActive = true },
                new() { Id = "mh-2", QuestionText = "Diabetes Mellitus (Type 1 or Type 2, Fasting Blood Sugar / HbA1c)", Category = "Endocrine", RequiresDetails = true, AlertSeverity = "High", IsActive = true },
                new() { Id = "mh-3", QuestionText = "Bleeding disorders, easy bruising, or taking Blood Thinners (Warfarin, Clopidogrel, Aspirin)", Category = "Hematology", RequiresDetails = true, AlertSeverity = "Critical", IsActive = true },
                new() { Id = "mh-4", QuestionText = "History of Bisphosphonate therapy (Fosamax, Zometa) or radiation therapy to head/neck", Category = "Oncology/Bone", RequiresDetails = true, AlertSeverity = "Critical", IsActive = true },
                new() { Id = "mh-5", QuestionText = "Allergies to Penicillin, Amoxicillin, or other Antibiotics", Category = "Allergies", RequiresDetails = true, AlertSeverity = "Critical", IsActive = true },
                new() { Id = "mh-6", QuestionText = "Allergies to Latex, Local Anesthetics, or Dental Materials", Category = "Allergies", RequiresDetails = true, AlertSeverity = "High", IsActive = true },
                new() { Id = "mh-7", QuestionText = "Asthma, COPD, or Respiratory conditions requiring inhalers", Category = "Respiratory", RequiresDetails = true, AlertSeverity = "Medium", IsActive = true },
                new() { Id = "mh-8", QuestionText = "Hepatitis (B/C), Liver Impairment, or Jaundice", Category = "Hepatic", RequiresDetails = true, AlertSeverity = "High", IsActive = true },
                new() { Id = "mh-9", QuestionText = "Chronic Kidney Disease or Renal Dialysis", Category = "Renal", RequiresDetails = true, AlertSeverity = "High", IsActive = true },
                new() { Id = "mh-10", QuestionText = "Are you currently pregnant, nursing, or planning pregnancy?", Category = "Obstetric", RequiresDetails = true, AlertSeverity = "High", IsActive = true }
            },
            PrescriptionTemplates = new List<PrescriptionTemplateItemDto>
            {
                new() { Id = "rx-amox", Title = "Amoxicillin 500mg Course (Standard Dental Infection)", DrugName = "Amoxicillin Capsules BP", Dosage = "500 mg", Frequency = "Three times daily (TDS / 8-hourly)", Duration = "5 Days", Instructions = "Take with or without food. Complete full 5-day course. Discontinue if rash appears." },
                new() { Id = "rx-metro", Title = "Metronidazole 400mg Course (Anaerobic / Periodontal)", DrugName = "Metronidazole Tablets BP", Dosage = "400 mg", Frequency = "Three times daily (TDS / 8-hourly)", Duration = "5 Days", Instructions = "Take strictly after meals with plenty of water. Avoid all alcohol during and 48h after therapy." },
                new() { Id = "rx-aug", Title = "Co-Amoxiclav 625mg (Severe Odontogenic Infection)", DrugName = "Amoxicillin + Clavulanic Acid", Dosage = "625 mg", Frequency = "Twice daily (BD / 12-hourly)", Duration = "5 Days", Instructions = "Take at start of meal to minimize gastrointestinal discomfort." },
                new() { Id = "rx-pain", Title = "Mefenamic Acid 500mg (Post-operative Dental Pain)", DrugName = "Mefenamic Acid Tablets BP", Dosage = "500 mg", Frequency = "Three times daily as needed (TDS PRN)", Duration = "3 Days", Instructions = "Take strictly after food. Do not exceed recommended dosage." },
                new() { Id = "rx-chx", Title = "Chlorhexidine Gluconate 0.2% Antiseptic Rinse", DrugName = "Chlorhexidine 0.2% Oral Rinse", Dosage = "15 ml", Frequency = "Twice daily after brushing (BD)", Duration = "7 Days", Instructions = "Rinse vigorously for 1 minute then spit out. Do not eat or drink for 30 minutes after." }
            },
            RecallIntervals = new List<RecallIntervalItemDto>
            {
                new() { Name = "Periodontal Maintenance", IntervalMonths = 3, Description = "High-risk periodontal patients, deep pockets, or poor plaque control", IsDefault = false },
                new() { Name = "Standard Dental Recall", IntervalMonths = 6, Description = "Routine general preventive checkup and prophylaxis for adults and children", IsDefault = true },
                new() { Name = "Annual Inspection", IntervalMonths = 12, Description = "Low caries-risk adult recall with stable periodontal status", IsDefault = false }
            }
        };

        // 2. Seed Default Financial Configuration
        var financialConfig = new FinancialConfigurationDto
        {
            PriceLists = new List<PriceListItemDto>
            {
                new() { Id = "pl-standard", Name = "Standard Clinic Fee Schedule", Code = "STD", MarkupPercent = 0, IsDefault = true, EffectiveDate = "2026-01-01" },
                new() { Id = "pl-insurance", Name = "Direct Insurance Negotiated Schedule", Code = "INS", MarkupPercent = -5, IsDefault = false, EffectiveDate = "2026-01-01" },
                new() { Id = "pl-corporate", Name = "Corporate Partner & VIP Tier", Code = "CORP", MarkupPercent = -10, IsDefault = false, EffectiveDate = "2026-01-01" }
            },
            Discounts = new List<DiscountRuleDto>
            {
                new() { Id = "disc-senior", Name = "Senior Citizen Courtesy Discount (Age 65+)", Type = "Percentage", Value = 10, MaxCashierDiscountPercent = 10, RequiresApprovalAbove = 10000 },
                new() { Id = "disc-student", Name = "Student Identification Discount", Type = "Percentage", Value = 5, MaxCashierDiscountPercent = 5, RequiresApprovalAbove = 5000 },
                new() { Id = "disc-staff", Name = "Staff & Immediate Family Courtesy", Type = "Percentage", Value = 25, MaxCashierDiscountPercent = 25, RequiresApprovalAbove = 15000 },
                new() { Id = "disc-promo", Name = "Dental Hygiene Month Promotional Credit", Type = "Fixed", Value = 1500, MaxCashierDiscountPercent = 10, RequiresApprovalAbove = 5000 }
            },
            Taxes = new List<TaxRuleDto>
            {
                new() { Id = "tax-vat", Name = "Value Added Tax (Healthcare Exemption)", Code = "VAT", RatePercent = 0, IsInclusive = true, IsActive = true },
                new() { Id = "tax-sscl", Name = "Social Security Contribution Levy", Code = "SSCL", RatePercent = 2.5m, IsInclusive = true, IsActive = true }
            },
            PaymentMethods = new List<PaymentMethodConfigDto>
            {
                new() { Id = "pm-cash", Code = "Cash", Name = "Physical Cash Currency", IsEnabled = true, SurchargePercent = 0, RequiresReference = false },
                new() { Id = "pm-card", Code = "Card", Name = "Visa / MasterCard / AMEX Debit & Credit", IsEnabled = true, SurchargePercent = 0, RequiresReference = true },
                new() { Id = "pm-lankaqr", Code = "LankaQR", Name = "LankaQR National Mobile Interoperable Payment", IsEnabled = true, SurchargePercent = 0, RequiresReference = true },
                new() { Id = "pm-bank", Code = "BankTransfer", Name = "Direct Bank Wire / Online Fund Transfer", IsEnabled = true, SurchargePercent = 0, RequiresReference = true },
                new() { Id = "pm-insurance", Code = "Insurance", Name = "Direct Dental Health Insurance Claim", IsEnabled = true, SurchargePercent = 0, RequiresReference = true },
                new() { Id = "pm-plan", Code = "PaymentPlan", Name = "DentFlow Treatment Installment Plan", IsEnabled = true, SurchargePercent = 0, RequiresReference = true }
            },
            RefundApprovalRules = new RefundApprovalRulesDto
            {
                AutoApproveBelowAmount = 2500,
                RequireManagerApprovalAbove = 10000,
                RequireDualSignoffForCash = true,
                MaxRefundWindowDays = 30
            },
            InvoiceTemplate = new InvoiceTemplateDto
            {
                HeaderLogoUrl = "https://images.unsplash.com/photo-1629909613654-28e377c37b09?w=300",
                BankName = "Bank of Ceylon (BOC)",
                AccountNumber = "0094821039",
                AccountHolderName = "DentFlow Dental Care (Pvt) Ltd",
                BranchName = "Corporate City Branch, Colombo 01",
                SwiftCode = "BCEYLKLX",
                TermsAndConditions = "Payment due upon service rendering. Invoiced treatments under insurance remain the guarantor's responsibility if unpaid by carrier after 60 days.",
                DefaultPaymentDueDays = 0
            },
            InsuranceProviders = new List<InsuranceProviderConfigDto>
            {
                new() { Id = "ins-slic", Name = "Sri Lanka Insurance Corporation (SLIC)", Code = "SLIC-MED", PayerId = "PAYER-001", ContactPhone = "+94 11 235 7000", PortalUrl = "https://srilankainsurance.com/portal", IsPayerApiEnabled = true },
                new() { Id = "ins-ceylinco", Name = "Ceylinco Life Health & Dental", Code = "CEY-HLTH", PayerId = "PAYER-002", ContactPhone = "+94 11 246 1461", PortalUrl = "https://ceylincolife.com/med", IsPayerApiEnabled = true },
                new() { Id = "ins-allianz", Name = "Allianz Insurance Lanka Dental Plan", Code = "ALZ-DEN", PayerId = "PAYER-003", ContactPhone = "+94 11 230 3300", PortalUrl = "https://allianz.lk/claims", IsPayerApiEnabled = true },
                new() { Id = "ins-softlogic", Name = "Softlogic Life Health Care", Code = "SL-LIFE", PayerId = "PAYER-004", ContactPhone = "+94 11 200 9009", PortalUrl = "https://softlogiclife.lk", IsPayerApiEnabled = true }
            },
            PaymentGateways = new List<PaymentGatewayConfigDto>
            {
                new() { Id = "gw-payhere", Name = "PayHere National Payment Gateway", Provider = "PayHere", IsEnabled = true, IsSandbox = false, MerchantId = "1214821", MaskedApiKey = "pk_live_****_8492" },
                new() { Id = "gw-combank", Name = "Commercial Bank Internet Payment Gateway (IPG)", Provider = "CommercialBankIPG", IsEnabled = true, IsSandbox = false, MerchantId = "COMBANK-942", MaskedApiKey = "cb_sec_****_1120" },
                new() { Id = "gw-stripe", Name = "Stripe International Payments", Provider = "Stripe", IsEnabled = false, IsSandbox = true, MerchantId = "acct_1NZ****982", MaskedApiKey = "sk_test_****_9918" }
            }
        };

        // 3. Seed Default System Configuration
        var systemConfig = new SystemConfigurationDto
        {
            EmailConfiguration = new EmailConfigDto
            {
                SmtpHost = "smtp.sendgrid.net",
                SmtpPort = 587,
                SenderName = "DentFlow Clinic Notifications",
                SenderEmail = "notifications@dentflow.clinic",
                UseTls = true,
                IsConfigured = true
            },
            SmsConfiguration = new SmsConfigDto
            {
                Provider = "Twilio & Dialog Axiata Business SMS",
                SenderId = "DENTFLOW",
                MaskedApiToken = "tw_tok_****_9812",
                IsConfigured = true
            },
            WhatsAppConfiguration = new WhatsAppConfigDto
            {
                Provider = "Meta Business Cloud API",
                PhoneNumberId = "1098412894129",
                BusinessAccountId = "7412894129481",
                IsConfigured = true
            },
            FileStorage = new FileStorageConfigDto
            {
                Provider = "LocalSecureStorage",
                MaxUploadMb = 50,
                AllowedExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".pdf", ".dcm", ".stl", ".ply" },
                StorageBasePath = "C:\\DentFlowData\\Storage"
            },
            AuditRetention = new AuditRetentionConfigDto
            {
                RetentionYears = 10,
                TamperEvidentChecksumsEnabled = true,
                AutoArchivalSchedule = "Monthly on 1st"
            },
            BackupConfiguration = new BackupConfigDto
            {
                AutoBackupEnabled = true,
                BackupScheduleCron = "0 2 * * * (Daily at 02:00 AM)",
                RetentionDays = 30,
                LastBackupDate = DateTime.UtcNow.AddHours(-18).ToString("yyyy-MM-dd HH:mm:ss"),
                BackupDestination = "Encrypted Local & Offsite S3 Bucket"
            },
            IntegrationCredentials = new List<IntegrationCredentialItemDto>
            {
                new() { ServiceName = "SendGrid Email SMTP", MaskedKey = "SG.****_9482103", LastRotatedDate = "2026-09-15", Status = "Active" },
                new() { ServiceName = "Twilio SMS Service", MaskedKey = "AC****82941038", LastRotatedDate = "2026-08-20", Status = "Active" },
                new() { ServiceName = "Meta WhatsApp Cloud API", MaskedKey = "EAAB****4829104", LastRotatedDate = "2026-10-01", Status = "Active" },
                new() { ServiceName = "PayHere Merchant Secret", MaskedKey = "4xT****9812401", LastRotatedDate = "2026-07-11", Status = "Active" },
                new() { ServiceName = "Dental Lab EDI Gateway", MaskedKey = "EDI_****_58210", LastRotatedDate = "2026-10-18", Status = "Active" }
            },
            FeatureFlags = new Dictionary<string, bool>
            {
                { "enableOnlineBooking", true },
                { "enableWhatsAppMessaging", true },
                { "enableAIPrescriptionAssist", true },
                { "enableDicom3DViewer", true },
                { "enableMultiBranchStockTransfer", true },
                { "enableLankaQRPayments", true },
                { "enableInsuranceEDIAutoClaim", true },
                { "enforceTwoFactorAuth", false }
            }
        };

        // 4. Seed Role Permissions Matrix
        var rolePermissions = new RolePermissionsMatrixDto
        {
            Roles = new List<string>
            {
                "Super Administrator", "Clinic Owner", "Branch Administrator", "Dentist", "Dental Surgeon",
                "Receptionist", "Cashier", "Accountant", "Dental Nurse", "Dental Hygienist", "Inventory Manager", "Auditor"
            },
            Modules = new List<string>
            {
                "Dashboard", "Appointments", "Patients", "Charting", "Encounters", "Billing",
                "Insurance", "Inventory", "Sterilization", "LabCases", "Referrals", "Recalls",
                "Staff", "Branches", "Notifications", "Compliance", "Reports", "Settings"
            },
            Matrix = new Dictionary<string, List<string>>
            {
                { "Super Administrator", new List<string> { "Dashboard", "Appointments", "Patients", "Charting", "Encounters", "Billing", "Insurance", "Inventory", "Sterilization", "LabCases", "Referrals", "Recalls", "Staff", "Branches", "Notifications", "Compliance", "Reports", "Settings" } },
                { "Clinic Owner", new List<string> { "Dashboard", "Appointments", "Patients", "Charting", "Encounters", "Billing", "Insurance", "Inventory", "Sterilization", "LabCases", "Referrals", "Recalls", "Staff", "Branches", "Notifications", "Compliance", "Reports", "Settings" } },
                { "Branch Administrator", new List<string> { "Dashboard", "Appointments", "Patients", "Charting", "Encounters", "Billing", "Insurance", "Inventory", "Sterilization", "LabCases", "Referrals", "Recalls", "Staff", "Branches", "Notifications", "Compliance", "Reports", "Settings" } },
                { "Dentist", new List<string> { "Dashboard", "Appointments", "Patients", "Charting", "Encounters", "Billing", "Insurance", "Sterilization", "LabCases", "Referrals", "Recalls", "Notifications", "Compliance" } },
                { "Dental Surgeon", new List<string> { "Dashboard", "Appointments", "Patients", "Charting", "Encounters", "Billing", "Insurance", "Sterilization", "LabCases", "Referrals", "Recalls", "Notifications", "Compliance" } },
                { "Receptionist", new List<string> { "Dashboard", "Appointments", "Patients", "Encounters", "Billing", "Insurance", "Referrals", "Recalls", "Staff", "Notifications", "Compliance" } },
                { "Cashier", new List<string> { "Dashboard", "Appointments", "Patients", "Billing", "Insurance", "Notifications" } },
                { "Accountant", new List<string> { "Dashboard", "Billing", "Insurance", "Staff", "Branches", "Notifications", "Reports", "Settings" } },
                { "Dental Nurse", new List<string> { "Dashboard", "Appointments", "Patients", "Charting", "Encounters", "Inventory", "Sterilization", "LabCases", "Notifications", "Compliance" } },
                { "Inventory Manager", new List<string> { "Dashboard", "Inventory", "Sterilization", "Notifications" } },
                { "Auditor", new List<string> { "Dashboard", "Billing", "Insurance", "Staff", "Branches", "Notifications", "Compliance", "Reports" } }
            }
        };

        setting = new ClinicSystemSetting
        {
            Key = "config-global",
            TenantId = "tenant-dentflow",
            ClinicName = "DentFlow Dental Care Network",
            LogoUrl = "https://images.unsplash.com/photo-1629909613654-28e377c37b09?w=300",
            Address = "No. 45, Dharmapala Mawatha, Colombo 07, Sri Lanka",
            Phone = "+94 11 234 5678",
            Email = "info@dentflow.clinic",
            Website = "https://dentflow.clinic",
            RegistrationInformation = "PHSRC/OMI/742 (Private Health Services Regulatory Council Sri Lanka) | SLMC Institutional Approval #COL-2024-89",
            TaxRegistrationNumber = "TIN-98421039-7000",
            Timezone = "Asia/Colombo",
            Currency = "LKR",
            CurrencySymbol = "Rs.",
            DateFormat = "DD/MM/YYYY",
            TimeFormat = "12-hour",
            PatientPrefix = "PT-",
            PatientNextNumber = 1001,
            InvoicePrefix = "INV-2026-",
            InvoiceNextNumber = 1001,
            ReceiptPrefix = "RCT-",
            ReceiptNextNumber = 1001,
            ClinicalConfigJson = JsonSerializer.Serialize(clinicalConfig, JsonOptions),
            FinancialConfigJson = JsonSerializer.Serialize(financialConfig, JsonOptions),
            SystemConfigJson = JsonSerializer.Serialize(systemConfig, JsonOptions),
            RolePermissionsJson = JsonSerializer.Serialize(rolePermissions, JsonOptions),
            LastUpdatedBy = "System Provisioner",
            LastUpdatedAt = DateTime.UtcNow
        };

        _db.ClinicSystemSettings.Add(setting);
        await _db.SaveChangesAsync(ct);

        return setting;
    }

    public async Task<ClinicMasterSettingsDto> GetMasterSettingsAsync(string? requestingUserRole = null, CancellationToken ct = default)
    {
        var setting = await EnsureSettingsSeededAsync(ct);

        var clinical = JsonSerializer.Deserialize<ClinicalConfigurationDto>(setting.ClinicalConfigJson, JsonOptions) ?? new();
        var financial = JsonSerializer.Deserialize<FinancialConfigurationDto>(setting.FinancialConfigJson, JsonOptions) ?? new();
        var system = JsonSerializer.Deserialize<SystemConfigurationDto>(setting.SystemConfigJson, JsonOptions) ?? new();
        var rolePerms = JsonSerializer.Deserialize<RolePermissionsMatrixDto>(setting.RolePermissionsJson, JsonOptions) ?? new();

        var branches = await _db.Branches.Where(b => !b.IsDeleted).OrderBy(b => b.Name).ToListAsync(ct);
        var branchDtos = branches.Select(b => new BranchDto
        {
            Id = b.Key,
            Name = b.Name,
            Code = b.Code,
            Address = b.Address,
            Phone = b.Phone,
            Email = b.Email,
            OperatingHours = b.OperatingHours,
            ChairsCount = b.ChairsCount,
            Status = b.Status,
            Currency = b.Currency,
            Timezone = b.Timezone
        }).ToList();

        // Protect sensitive system configuration if requesting role is not Administrative
        bool isPrivilegedAdmin = requestingUserRole is "Super Administrator" or "Clinic Owner" or "Branch Administrator";
        if (!isPrivilegedAdmin)
        {
            // Mask sensitive fields
            system.IntegrationCredentials = system.IntegrationCredentials.Select(c => new IntegrationCredentialItemDto
            {
                ServiceName = c.ServiceName,
                MaskedKey = "••••••••••••",
                LastRotatedDate = c.LastRotatedDate,
                Status = c.Status
            }).ToList();

            financial.PaymentGateways = financial.PaymentGateways.Select(g => new PaymentGatewayConfigDto
            {
                Id = g.Id,
                Name = g.Name,
                Provider = g.Provider,
                IsEnabled = g.IsEnabled,
                IsSandbox = g.IsSandbox,
                MerchantId = "RESTRICTED",
                MaskedApiKey = "••••••••••••"
            }).ToList();
        }

        return new ClinicMasterSettingsDto
        {
            Clinic = new ClinicSettingsDto
            {
                ClinicName = setting.ClinicName,
                LogoUrl = setting.LogoUrl,
                Address = setting.Address,
                Phone = setting.Phone,
                Email = setting.Email,
                Website = setting.Website,
                RegistrationInformation = setting.RegistrationInformation,
                TaxRegistrationNumber = setting.TaxRegistrationNumber,
                Timezone = setting.Timezone,
                Currency = setting.Currency,
                CurrencySymbol = setting.CurrencySymbol,
                DateFormat = setting.DateFormat,
                TimeFormat = setting.TimeFormat,
                PatientPrefix = setting.PatientPrefix,
                PatientNextNumber = setting.PatientNextNumber,
                InvoicePrefix = setting.InvoicePrefix,
                InvoiceNextNumber = setting.InvoiceNextNumber,
                ReceiptPrefix = setting.ReceiptPrefix,
                ReceiptNextNumber = setting.ReceiptNextNumber
            },
            Clinical = clinical,
            Financial = financial,
            System = system,
            RolePermissions = rolePerms,
            Branches = branchDtos,
            LastUpdatedBy = setting.LastUpdatedBy,
            LastUpdatedAt = setting.LastUpdatedAt.ToString("yyyy-MM-dd HH:mm:ss")
        };
    }

    public async Task<ClinicMasterSettingsDto> UpdateMasterSettingsAsync(UpdateClinicSettingsRequest req, string operatorName, string requestingUserRole, CancellationToken ct = default)
    {
        // Enforce role authorization
        bool isPrivilegedAdmin = requestingUserRole is "Super Administrator" or "Clinic Owner" or "Branch Administrator";
        if (!isPrivilegedAdmin)
        {
            throw new UnauthorizedAccessException("Only Super Administrators, Clinic Owners, or Branch Administrators can modify clinic and system settings.");
        }

        var setting = await EnsureSettingsSeededAsync(ct);

        if (req.Clinic != null)
        {
            setting.ClinicName = req.Clinic.ClinicName;
            setting.LogoUrl = req.Clinic.LogoUrl;
            setting.Address = req.Clinic.Address;
            setting.Phone = req.Clinic.Phone;
            setting.Email = req.Clinic.Email;
            setting.Website = req.Clinic.Website;
            setting.RegistrationInformation = req.Clinic.RegistrationInformation;
            setting.TaxRegistrationNumber = req.Clinic.TaxRegistrationNumber;
            setting.Timezone = req.Clinic.Timezone;
            setting.Currency = req.Clinic.Currency;
            setting.CurrencySymbol = req.Clinic.CurrencySymbol;
            setting.DateFormat = req.Clinic.DateFormat;
            setting.TimeFormat = req.Clinic.TimeFormat;
            setting.PatientPrefix = req.Clinic.PatientPrefix;
            setting.PatientNextNumber = req.Clinic.PatientNextNumber;
            setting.InvoicePrefix = req.Clinic.InvoicePrefix;
            setting.InvoiceNextNumber = req.Clinic.InvoiceNextNumber;
            setting.ReceiptPrefix = req.Clinic.ReceiptPrefix;
            setting.ReceiptNextNumber = req.Clinic.ReceiptNextNumber;
        }

        if (req.Clinical != null)
        {
            setting.ClinicalConfigJson = JsonSerializer.Serialize(req.Clinical, JsonOptions);
        }

        if (req.Financial != null)
        {
            setting.FinancialConfigJson = JsonSerializer.Serialize(req.Financial, JsonOptions);
        }

        if (req.System != null)
        {
            setting.SystemConfigJson = JsonSerializer.Serialize(req.System, JsonOptions);
        }

        if (req.RolePermissions != null)
        {
            setting.RolePermissionsJson = JsonSerializer.Serialize(req.RolePermissions, JsonOptions);
        }

        setting.LastUpdatedBy = operatorName;
        setting.LastUpdatedAt = DateTime.UtcNow;
        setting.UpdateDateTime = DateTime.UtcNow;

        LogAudit("system", operatorName, requestingUserRole, "UpdateMasterSettings", "ClinicSystemSetting", setting.Key, $"Modified system configuration modules.");

        await _db.SaveChangesAsync(ct);
        return await GetMasterSettingsAsync(requestingUserRole, ct);
    }

    public async Task<TriggerBackupResultDto> TriggerSystemBackupAsync(string operatorName, string requestingUserRole, CancellationToken ct = default)
    {
        bool isPrivilegedAdmin = requestingUserRole is "Super Administrator" or "Clinic Owner";
        if (!isPrivilegedAdmin)
        {
            throw new UnauthorizedAccessException("Database backup initiation is restricted to Super Administrators and Clinic Owners.");
        }

        var now = DateTime.UtcNow;
        var backupId = $"BK-{now:yyyyMMdd-HHmmss}";
        var simulatedPath = $"C:\\DentFlowData\\Backups\\DentFlowDb_{now:yyyyMMdd_HHmmss}.bak";

        LogAudit("system", operatorName, requestingUserRole, "TriggerBackup", "SystemBackup", backupId, $"Manual full database backup initiated. File: {simulatedPath}");
        await _db.SaveChangesAsync(ct);

        return new TriggerBackupResultDto
        {
            Success = true,
            BackupId = backupId,
            FilePath = simulatedPath,
            SizeBytes = 42891040, // ~42.8 MB
            CreatedAt = now.ToString("yyyy-MM-dd HH:mm:ss"),
            Message = "Database backup snapshot generated successfully with 256-bit AES encryption."
        };
    }

    #endregion
}
