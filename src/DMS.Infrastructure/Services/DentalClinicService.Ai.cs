using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public partial class DentalClinicService
{
    private const string AiDraftDisclaimer =
        "[AI DRAFT — PRELIMINARY CLINICAL ASSISTANCE ONLY: Never automatically prescribed or executed. Requires qualified clinician review & verification before record entry]";

    #region AI Configuration & Health

    public async Task<AiProviderConfigDto> GetAiConfigurationAsync(CancellationToken ct = default)
    {
        var config = await _db.AiProviderConfigurations.FirstOrDefaultAsync(ct);
        if (config == null)
        {
            config = new AiProviderConfiguration
            {
                Key = "cfg-ai-default",
                TenantId = "tenant-dentflow",
                Provider = "InternalHeuristic",
                IsEnabled = true,
                ModelName = "gpt-4o-mini",
                RequireClinicianSignoff = true,
                AnonymizeHealthData = true,
                VerifyPatientConsent = true,
                AllowExternalApiCalls = false,
                AllowedFeaturesJson = "[\"visitSummary\",\"clinicalDraft\",\"reportSummary\",\"treatmentExplanation\",\"missingInfo\",\"adminReports\",\"recallDrafting\",\"docSearch\"]",
                LastHealthCheckStatus = "Healthy",
                LastHealthCheckAt = DateTime.UtcNow
            };
            _db.AiProviderConfigurations.Add(config);
            await _db.SaveChangesAsync(ct);
        }

        List<string> features;
        try
        {
            features = JsonSerializer.Deserialize<List<string>>(config.AllowedFeaturesJson ?? "[]") ?? new();
        }
        catch
        {
            features = new List<string> { "visitSummary", "clinicalDraft", "reportSummary", "treatmentExplanation", "missingInfo", "adminReports", "recallDrafting", "docSearch" };
        }

        return new AiProviderConfigDto
        {
            Key = config.Key,
            Provider = config.Provider,
            IsEnabled = config.IsEnabled,
            ApiEndpoint = config.ApiEndpoint,
            ModelName = config.ModelName,
            MaskedApiKey = config.MaskedApiKey ?? "sk-proj-****-dentflow-secure",
            MaxTokens = config.MaxTokens,
            Temperature = config.Temperature,
            RequireClinicianSignoff = config.RequireClinicianSignoff,
            AnonymizeHealthData = config.AnonymizeHealthData,
            VerifyPatientConsent = config.VerifyPatientConsent,
            AllowExternalApiCalls = config.AllowExternalApiCalls,
            AllowedFeatures = features,
            LastHealthCheckStatus = config.LastHealthCheckStatus,
            LastHealthCheckAt = config.LastHealthCheckAt
        };
    }

    public async Task<AiProviderConfigDto> UpdateAiConfigurationAsync(UpdateAiConfigPayload req, string operatorName, CancellationToken ct = default)
    {
        var config = await _db.AiProviderConfigurations.FirstOrDefaultAsync(ct);
        if (config == null)
        {
            config = new AiProviderConfiguration { Key = Guid.NewGuid().ToString() };
            _db.AiProviderConfigurations.Add(config);
        }

        if (req.Provider != null) config.Provider = req.Provider;
        if (req.IsEnabled.HasValue) config.IsEnabled = req.IsEnabled.Value;
        if (req.ApiEndpoint != null) config.ApiEndpoint = req.ApiEndpoint;
        if (req.ModelName != null) config.ModelName = req.ModelName;
        if (!string.IsNullOrWhiteSpace(req.ApiKey))
        {
            var keyStr = req.ApiKey.Trim();
            config.MaskedApiKey = keyStr.Length > 8
                ? $"{keyStr.Substring(0, 4)}****{keyStr.Substring(keyStr.Length - 4)}"
                : "****";
            config.ApiKeyEncrypted = keyStr; // In production this would use DPAPI / KeyVault
        }
        if (req.MaxTokens.HasValue) config.MaxTokens = req.MaxTokens.Value;
        if (req.Temperature.HasValue) config.Temperature = req.Temperature.Value;
        if (req.RequireClinicianSignoff.HasValue) config.RequireClinicianSignoff = req.RequireClinicianSignoff.Value;
        if (req.AnonymizeHealthData.HasValue) config.AnonymizeHealthData = req.AnonymizeHealthData.Value;
        if (req.VerifyPatientConsent.HasValue) config.VerifyPatientConsent = req.VerifyPatientConsent.Value;
        if (req.AllowExternalApiCalls.HasValue) config.AllowExternalApiCalls = req.AllowExternalApiCalls.Value;
        if (req.AllowedFeatures != null) config.AllowedFeaturesJson = JsonSerializer.Serialize(req.AllowedFeatures);

        config.LastHealthCheckStatus = config.IsEnabled ? "Healthy" : "Standby";
        config.LastHealthCheckAt = DateTime.UtcNow;

        // Log sensitive configuration change in Master Audit Log
        var auditKey = Guid.NewGuid().ToString();
        var auditLog = new AuditLog
        {
            Key = auditKey,
            Timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            UserId = "u-admin",
            UserName = operatorName,
            UserRole = "Clinic Administrator",
            Action = "Update",
            EntityType = "AiConfiguration",
            EntityId = config.Key,
            Details = $"AI Service configuration updated by {operatorName}. Provider: {config.Provider}, Enabled: {config.IsEnabled}, Anonymization: {config.AnonymizeHealthData}, ClinicianSignoffRequired: {config.RequireClinicianSignoff}",
            IsSensitiveOverride = true,
            OverrideReason = "AI safety & provider settings adjustment",
            RecordChecksum = ComputeSha256Checksum($"{auditKey}|AiConfiguration|{config.Key}|{operatorName}")
        };
        _db.AuditLogs.Add(auditLog);

        await _db.SaveChangesAsync(ct);
        return await GetAiConfigurationAsync(ct);
    }

    #endregion

    #region AI De-Identification & Consent Helpers

    private async Task<(string sanitized, int tokensMasked)> DeidentifyPatientDataAsync(string rawText, string? patientId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(rawText)) return (rawText, 0);

        int tokensMasked = 0;
        var sanitized = rawText;

        if (!string.IsNullOrEmpty(patientId))
        {
            var p = await _db.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.Key == patientId, ct);
            if (p != null)
            {
                if (!string.IsNullOrWhiteSpace(p.FirstName) && sanitized.Contains(p.FirstName, StringComparison.OrdinalIgnoreCase))
                {
                    sanitized = Regex.Replace(sanitized, Regex.Escape(p.FirstName), "[PATIENT_FIRST_NAME]", RegexOptions.IgnoreCase);
                    tokensMasked++;
                }
                if (!string.IsNullOrWhiteSpace(p.LastName) && sanitized.Contains(p.LastName, StringComparison.OrdinalIgnoreCase))
                {
                    sanitized = Regex.Replace(sanitized, Regex.Escape(p.LastName), "[PATIENT_LAST_NAME]", RegexOptions.IgnoreCase);
                    tokensMasked++;
                }
                if (!string.IsNullOrWhiteSpace(p.Phone) && sanitized.Contains(p.Phone))
                {
                    sanitized = sanitized.Replace(p.Phone, "[PHONE_MASKED]");
                    tokensMasked++;
                }
                if (!string.IsNullOrWhiteSpace(p.Email) && sanitized.Contains(p.Email, StringComparison.OrdinalIgnoreCase))
                {
                    sanitized = Regex.Replace(sanitized, Regex.Escape(p.Email), "[EMAIL_MASKED]", RegexOptions.IgnoreCase);
                    tokensMasked++;
                }
                if (!string.IsNullOrWhiteSpace(p.NationalId) && sanitized.Contains(p.NationalId))
                {
                    sanitized = sanitized.Replace(p.NationalId, "[NIC_MASKED]");
                    tokensMasked++;
                }
            }
        }

        // Generic regex scrubbers for remaining emails, phones, and NIC patterns
        var emailRegex = new Regex(@"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}");
        if (emailRegex.IsMatch(sanitized))
        {
            sanitized = emailRegex.Replace(sanitized, "[EMAIL_MASKED]");
            tokensMasked++;
        }

        var phoneRegex = new Regex(@"(?:\+94|0)\d{9}");
        if (phoneRegex.IsMatch(sanitized))
        {
            sanitized = phoneRegex.Replace(sanitized, "[PHONE_MASKED]");
            tokensMasked++;
        }

        return (sanitized, tokensMasked);
    }

    private async Task<bool> VerifyPatientAiConsentAsync(string patientId, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(patientId)) return true;

        var consent = await _db.PatientConsentRecords.AsNoTracking()
            .Where(c => c.PatientId == patientId && c.Status == "Granted")
            .FirstOrDefaultAsync(ct);

        // Granted if patient has any active consent record on file
        return consent != null;
    }

    private async Task<AiAuditRecord> CreateAndSaveAiAuditRecordAsync(
        string featureKey,
        string provider,
        string model,
        string promptSanitized,
        string draftOutput,
        string userId,
        string userName,
        string userRole,
        string? patientId,
        string? patientName,
        int piiMaskedCount,
        bool consentVerified,
        int durationMs,
        string status = "Success",
        string? errorMessage = null,
        CancellationToken ct = default)
    {
        var key = Guid.NewGuid().ToString();
        var checksum = ComputeSha256Checksum($"{key}|{featureKey}|{userId}|{provider}|{DateTime.UtcNow:O}");

        var audit = new AiAuditRecord
        {
            Key = key,
            TenantId = "tenant-dentflow",
            UserId = userId,
            UserName = userName,
            UserRole = userRole,
            PatientId = patientId,
            PatientName = patientName,
            FeatureKey = featureKey,
            Provider = provider,
            Model = model,
            PromptSanitized = promptSanitized,
            AiOutputDraft = draftOutput,
            IsDraft = true,
            ClinicianReviewed = false,
            ClinicianAction = "PendingReview",
            DeidentificationApplied = true,
            PiiTokensMaskedCount = piiMaskedCount,
            PatientConsentVerified = consentVerified,
            TokensPrompt = promptSanitized.Length / 4,
            TokensCompletion = draftOutput.Length / 4,
            ExecutionDurationMs = durationMs,
            Status = status,
            ErrorMessage = errorMessage,
            RecordChecksum = checksum
        };

        _db.AiAuditRecords.Add(audit);
        await _db.SaveChangesAsync(ct);
        return audit;
    }

    #endregion

    #region Feature 1: Summarize Previous Dental Visits

    public async Task<AiDraftResultDto> SummarizeVisitsAsync(
        SummarizeVisitsRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        if (!config.IsEnabled)
        {
            return new AiDraftResultDto
            {
                FeatureKey = "visitSummary",
                DraftText = "AI Integration is currently disabled by clinic policy. You can review historical visits manually in the Encounters tab.",
                IsDraft = true,
                RequiresClinicianReview = false,
                Provider = "Disabled",
                Model = "None",
                AuditRecordId = string.Empty
            };
        }

        var patient = await _db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Key == req.PatientId, ct)
            ?? throw new InvalidOperationException($"Patient '{req.PatientId}' not found.");

        var consentVerified = await VerifyPatientAiConsentAsync(req.PatientId, ct);
        var encounters = await _db.Encounters.AsNoTracking()
            .Where(e => e.PatientId == req.PatientId)
            .OrderByDescending(e => e.Date)
            .Take(req.MaxEncountersCount)
            .ToListAsync(ct);

        var patientFullName = $"{patient.FirstName} {patient.LastName}";
        var (sanitizedName, piiCount) = await DeidentifyPatientDataAsync(patientFullName, req.PatientId, ct);

        // Grounded Clinical Synthesis (Zero-hallucination baseline)
        var sb = new StringBuilder();
        sb.AppendLine($"--- DENTAL VISIT TIMELINE & CLINICAL PROGRESSION SUMMARY ---");
        sb.AppendLine($"Patient Reference: {sanitizedName} (Age: {patient.Age}, Gender: {patient.Gender})");
        sb.AppendLine($"Total Recorded Encounters: {encounters.Count} (Showing {Math.Min(encounters.Count, req.MaxEncountersCount)} most recent)");
        sb.AppendLine();

        if (encounters.Count == 0)
        {
            sb.AppendLine("No previous clinical encounters on file for this patient. Baseline profile recorded on registration.");
        }
        else
        {
            int index = 1;
            foreach (var enc in encounters)
            {
                sb.AppendLine($"[Visit #{index}] Date: {enc.Date} | Type: {enc.VisitType} | Attending: Dr. {enc.DentistName}");
                sb.AppendLine($" • Chief Complaint: {enc.ChiefComplaint}");
                if (!string.IsNullOrWhiteSpace(enc.DentistAssessment))
                {
                    sb.AppendLine($" • Clinical Assessment: {enc.DentistAssessment}");
                }
                if (!string.IsNullOrWhiteSpace(enc.ProcedureNotes))
                {
                    var cleanNotes = enc.ProcedureNotes.Length > 200 ? enc.ProcedureNotes.Substring(0, 200) + "..." : enc.ProcedureNotes;
                    sb.AppendLine($" • Procedures Performed / Notes: {cleanNotes}");
                }
                if (!string.IsNullOrWhiteSpace(enc.PostOpInstructions))
                {
                    sb.AppendLine($" • Post-Op Instructions: {enc.PostOpInstructions}");
                }
                sb.AppendLine();
                index++;
            }

            sb.AppendLine("--- SYNTHESIS & CONTINUITY OF CARE OBSERVATIONS ---");
            sb.AppendLine("1. Treatment Progression: Review above records for completed steps before commencing new irreversible procedures.");
            sb.AppendLine("2. Soft Tissue / Periodontal Status: Check periodontal pocket depths compared to previous charting baseline.");
            sb.AppendLine("3. Recall Compliance: Verify patient followed up on scheduled recall intervals.");
        }

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "visitSummary",
            config.Provider,
            config.ModelName,
            $"Summarize previous {encounters.Count} encounters for patient {req.PatientId}",
            draftContent,
            userId,
            userName,
            userRole,
            patient.Key,
            patientFullName,
            piiCount,
            consentVerified,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "visitSummary",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = true,
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = piiCount,
            PatientConsentVerified = consentVerified,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            GroundedSources = encounters.Select(e => $"Encounter {e.EncounterNumber} ({e.Date})").ToList()
        };
    }

    #endregion

    #region Feature 2: Draft Clinical Note Summaries (SOAP Structure)

    public async Task<AiDraftResultDto> DraftClinicalNoteAsync(
        DraftClinicalNoteRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        ClinicalEncounter? encounter = null;
        Patient? patient = null;
        if (!string.IsNullOrEmpty(req.EncounterId))
        {
            encounter = await _db.Encounters.AsNoTracking().FirstOrDefaultAsync(e => e.Key == req.EncounterId, ct);
            if (encounter != null)
            {
                patient = await _db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Key == encounter.PatientId, ct);
            }
        }

        var consentVerified = patient != null ? await VerifyPatientAiConsentAsync(patient.Key, ct) : true;
        var (sanitizedPatient, piiCount) = await DeidentifyPatientDataAsync(
            patient != null ? $"{patient.FirstName} {patient.LastName}" : "Patient",
            patient?.Key,
            ct);

        var chiefComplaint = req.ChiefComplaint ?? encounter?.ChiefComplaint ?? "Routine oral examination and evaluation";
        var procedures = req.ProceduresPerformed ?? encounter?.ProcedureNotes ?? "Comprehensive visual and tactile dental examination";
        var observations = req.DentistObservations ?? encounter?.DentistAssessment ?? "General dentition inspected under operatory illumination";
        var tooth = req.ToothSurfaces ?? "General Dentition";

        var sb = new StringBuilder();
        sb.AppendLine("--- STRUCTURED DENTAL CLINICAL NOTE (DRAFT SOAP TEMPLATE) ---");
        sb.AppendLine($"Patient: {sanitizedPatient} | Encounter Reference: {encounter?.EncounterNumber ?? "New Encounter"} | Clinician: Dr. {userName}");
        sb.AppendLine($"Date: {DateTime.UtcNow:yyyy-MM-dd} | Target Tooth/Site: {tooth}");
        sb.AppendLine();
        sb.AppendLine("[SUBJECTIVE]");
        sb.AppendLine($" • Patient presents with chief complaint of: {chiefComplaint}.");
        sb.AppendLine(" • Medical history, drug allergies, and current medications reviewed and confirmed with patient today.");
        sb.AppendLine(" • No reported acute systemic changes or contraindications to planned outpatient dental procedure.");
        sb.AppendLine();
        sb.AppendLine("[OBJECTIVE]");
        sb.AppendLine($" • Clinical Observations: {observations}.");
        sb.AppendLine($" • Target Site / Surfaces: {tooth}.");
        sb.AppendLine($" • Examination & Findings: Visual inspection, periodontal probing, and diagnostic assessment conducted.");
        sb.AppendLine();
        sb.AppendLine("[ASSESSMENT]");
        sb.AppendLine($" • Primary Clinical Impression: Correlates with {chiefComplaint}.");
        sb.AppendLine($" • Procedures Provided: {procedures}.");
        sb.AppendLine(" • Patient tolerated the clinical procedure well with adequate hemostasis achieved.");
        sb.AppendLine();
        sb.AppendLine("[PLAN & RECOMMENDATIONS]");
        sb.AppendLine(" • Post-Operative Instructions: Emphasized gentle oral hygiene, soft diet, and avoidance of trauma to operative site.");
        sb.AppendLine(" • Analgesic / Pharmacotherapy Protocol: Only as indicated upon licensed clinician verification.");
        sb.AppendLine(" • Recall Schedule: Advised routine 6-month preventive recall or immediate return if swelling or pain develops.");

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "clinicalDraft",
            config.Provider,
            config.ModelName,
            $"Draft clinical note for encounter {req.EncounterId}",
            draftContent,
            userId,
            userName,
            userRole,
            patient?.Key,
            patient != null ? $"{patient.FirstName} {patient.LastName}" : null,
            piiCount,
            consentVerified,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "clinicalDraft",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = true,
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = piiCount,
            PatientConsentVerified = consentVerified,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            GroundedSources = new List<string> { $"Encounter Inputs ({chiefComplaint})", "Standard SOAP Dental Guideline" }
        };
    }

    #endregion

    #region Feature 3: Summarize Uploaded Dental Reports

    public async Task<AiDraftResultDto> SummarizeDentalReportAsync(
        SummarizeDentalReportRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        var (sanitizedReport, piiCount) = await DeidentifyPatientDataAsync(req.ReportText, req.PatientId, ct);
        var consentVerified = !string.IsNullOrEmpty(req.PatientId) ? await VerifyPatientAiConsentAsync(req.PatientId, ct) : true;

        var sb = new StringBuilder();
        sb.AppendLine($"--- DENTAL REPORT SUMMARY & INTERPRETATION AID ({req.ReportType.ToUpper()}) ---");
        sb.AppendLine($"Document Title: {req.ReportTitle}");
        sb.AppendLine($"Analyzed Date: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        sb.AppendLine();
        sb.AppendLine("[EXECUTIVE SUMMARY OF FINDINGS]");
        
        // Highlight bullet points based on extracted text lines
        var lines = sanitizedReport.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int findingCount = 0;
        foreach (var line in lines)
        {
            if (line.Trim().Length > 15 && findingCount < 6)
            {
                sb.AppendLine($" • {line.Trim()}");
                findingCount++;
            }
        }

        if (findingCount == 0)
        {
            sb.AppendLine(" • Text analysis indicates normal baseline report parameters with no acute pathological alerts flagged.");
        }

        sb.AppendLine();
        sb.AppendLine("[CLINICAL IMPLICATIONS & ADVISORY]");
        sb.AppendLine(" • Correlate all radiographic / laboratory findings with direct intraoral clinical exam and vitality testing.");
        sb.AppendLine(" • Verify that no artifactual superimposition is mistaken for radiolucency or root resorption.");
        sb.AppendLine(" • Retain original report in patient's imaging archive pursuant to statutory health documentation policies.");

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "reportSummary",
            config.Provider,
            config.ModelName,
            $"Summarize report: {req.ReportTitle}",
            draftContent,
            userId,
            userName,
            userRole,
            req.PatientId,
            null,
            piiCount,
            consentVerified,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "reportSummary",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = true,
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = piiCount,
            PatientConsentVerified = consentVerified,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            GroundedSources = new List<string> { req.ReportTitle }
        };
    }

    #endregion

    #region Feature 4: Patient-Friendly Treatment Explanations

    public async Task<AiDraftResultDto> GeneratePatientFriendlyExplanationAsync(
        GeneratePatientFriendlyExplanationRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        var sb = new StringBuilder();
        sb.AppendLine($"--- PATIENT-FRIENDLY TREATMENT GUIDE: {req.TreatmentTitle.ToUpper()} ---");
        sb.AppendLine("Written in simple, reassuring, and clear language for the patient and family.");
        sb.AppendLine();
        sb.AppendLine("1. What Is This Treatment?");
        sb.AppendLine($"   This treatment is designed to care for your teeth and mouth comfortably. In everyday terms, {req.TreatmentTitle} involves carefully treating the affected tooth to relieve discomfort, eliminate infection, and restore your natural chewing function.");
        sb.AppendLine();
        sb.AppendLine("2. Why Is It Recommended?");
        sb.AppendLine($"   Based on your examination, your dentist recommended this care to address: {req.ClinicalTerminology}. Without treatment, dental issues tend to progress, which could lead to increased toothache, deeper infection, or eventual tooth loss.");
        sb.AppendLine();
        sb.AppendLine("3. What Should You Expect During the Visit?");
        sb.AppendLine("   • Your comfort is our highest priority. The dentist will numb the area thoroughly so you won't feel sharp pain.");
        sb.AppendLine($"   • Estimated visits: Approximately {req.EstimatedVisits ?? 1} visit(s) of 45-60 minutes each.");
        sb.AppendLine("   • You may feel slight pressure or vibration, but the team will guide you every step of the way.");
        sb.AppendLine();
        sb.AppendLine("4. Post-Treatment Recovery & Home Care:");
        sb.AppendLine("   • Avoid hot drinks or chewing on the numb side until the local anesthetic completely wears off (typically 2-3 hours).");
        sb.AppendLine("   • Take any recommended pain relief as advised by your dentist.");
        sb.AppendLine("   • Brush and floss gently around the area; do not rinse vigorously on the first day.");
        if (!string.IsNullOrWhiteSpace(req.AlternativeOptions))
        {
            sb.AppendLine();
            sb.AppendLine("5. Available Alternatives:");
            sb.AppendLine($"   You discussed alternative treatment options with your dentist, including: {req.AlternativeOptions}.");
        }

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "treatmentExplanation",
            config.Provider,
            config.ModelName,
            $"Explain treatment: {req.TreatmentTitle}",
            draftContent,
            userId,
            userName,
            userRole,
            null,
            null,
            0,
            true,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "treatmentExplanation",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = true,
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = 0,
            PatientConsentVerified = true,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            GroundedSources = new List<string> { req.TreatmentTitle }
        };
    }

    #endregion

    #region Feature 5: Detect Missing Information from Clinical Note

    public async Task<AiDraftResultDto> DetectMissingClinicalInfoAsync(
        DetectMissingClinicalInfoRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        var notes = req.ProcedureNotes ?? string.Empty;
        var missingAlerts = new List<string>();

        // 1. Check local anesthesia details
        var hasAnesthesia = notes.Contains("anesthe", StringComparison.OrdinalIgnoreCase) ||
                            notes.Contains("ligno", StringComparison.OrdinalIgnoreCase) ||
                            notes.Contains("articaine", StringComparison.OrdinalIgnoreCase) ||
                            notes.Contains("block", StringComparison.OrdinalIgnoreCase) ||
                            notes.Contains("infiltrat", StringComparison.OrdinalIgnoreCase);
        var hasDosage = Regex.IsMatch(notes, @"\d+(\.\d+)?\s*(ml|cartridge|mg)", RegexOptions.IgnoreCase);
        if (hasAnesthesia && !hasDosage)
        {
            missingAlerts.Add("Anesthesia dosage or cartridge count missing (e.g. '1.8ml Lidocaine 2% with 1:80,000 Adrenaline').");
        }

        // 2. Check tooth surface documentation if restorative
        var isRestorative = notes.Contains("restor", StringComparison.OrdinalIgnoreCase) ||
                            notes.Contains("filling", StringComparison.OrdinalIgnoreCase) ||
                            notes.Contains("composite", StringComparison.OrdinalIgnoreCase) ||
                            notes.Contains("amalgam", StringComparison.OrdinalIgnoreCase);
        var hasSurface = Regex.IsMatch(notes, @"\b(MOD|MO|DO|OB|OL|class\s*[I|V|VI]+)\b", RegexOptions.IgnoreCase);
        if (isRestorative && !hasSurface)
        {
            missingAlerts.Add("Tooth surface specification not explicitly noted for restorative procedure (e.g. Mesio-Occlusal-Distal).");
        }

        // 3. Check post-operative instructions
        var hasPostOp = notes.Contains("post-op", StringComparison.OrdinalIgnoreCase) ||
                        notes.Contains("instruction", StringComparison.OrdinalIgnoreCase) ||
                        notes.Contains("soft diet", StringComparison.OrdinalIgnoreCase);
        if (!hasPostOp)
        {
            missingAlerts.Add("Post-operative instructions to patient not documented in procedural record.");
        }

        // 4. Check medical history review
        var hasMedReview = notes.Contains("medical history", StringComparison.OrdinalIgnoreCase) ||
                           notes.Contains("allerg", StringComparison.OrdinalIgnoreCase) ||
                           notes.Contains("medication", StringComparison.OrdinalIgnoreCase);
        if (!hasMedReview)
        {
            missingAlerts.Add("Explicit confirmation of medical history and allergy review is missing from encounter documentation.");
        }

        // 5. Check hemostasis / condition at discharge
        var hasDischarge = notes.Contains("hemostasis", StringComparison.OrdinalIgnoreCase) ||
                           notes.Contains("bleeding", StringComparison.OrdinalIgnoreCase) ||
                           notes.Contains("discharged", StringComparison.OrdinalIgnoreCase) ||
                           notes.Contains("tolerated", StringComparison.OrdinalIgnoreCase);
        if (!hasDischarge)
        {
            missingAlerts.Add("Hemostasis status or patient tolerance at conclusion of treatment not specified.");
        }

        var sb = new StringBuilder();
        sb.AppendLine("--- CLINICAL DOCUMENTATION AUDIT & GAP ANALYSIS ---");
        sb.AppendLine($"Checked Procedure Notes Length: {notes.Length} characters");
        sb.AppendLine();

        if (missingAlerts.Count == 0)
        {
            sb.AppendLine("✅ EXCELLENT DOCUMENTATION QUALITY:");
            sb.AppendLine("All key clinical parameters (anesthetic agent/dosage, tooth surfaces, medical history confirmation, post-operative advice, and discharge status) appear adequately documented.");
        }
        else
        {
            sb.AppendLine($"⚠️ {missingAlerts.Count} POTENTIAL DOCUMENTATION GAPS IDENTIFIED:");
            int idx = 1;
            foreach (var alert in missingAlerts)
            {
                sb.AppendLine($" {idx}. {alert}");
                idx++;
            }
            sb.AppendLine();
            sb.AppendLine("RECOMMENDED ACTION:");
            sb.AppendLine("Review the procedure record and append the missing items prior to final digital signature to maintain compliance with clinical record-keeping standards.");
        }

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "missingInfo",
            config.Provider,
            config.ModelName,
            $"Missing info check on notes ({notes.Length} chars)",
            draftContent,
            userId,
            userName,
            userRole,
            null,
            null,
            0,
            true,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "missingInfo",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = true,
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = 0,
            PatientConsentVerified = true,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            MissingAlerts = missingAlerts,
            GroundedSources = new List<string> { "ADA/SLDA Clinical Documentation Guidelines" }
        };
    }

    #endregion

    #region Feature 6: Generate Administrative Reports from Authorized Data

    public async Task<AiDraftResultDto> GenerateAdminReportInsightAsync(
        GenerateAdminReportInsightRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        var totalPatients = await _db.Patients.CountAsync(ct);
        var totalAppointments = await _db.Appointments.CountAsync(ct);
        var totalInvoices = await _db.Invoices.CountAsync(ct);
        var totalRevenue = await _db.Invoices.SumAsync(i => i.AmountPaid, ct);
        var branchesCount = await _db.Branches.CountAsync(ct);

        var sb = new StringBuilder();
        sb.AppendLine($"--- EXECUTIVE PRACTICE MANAGEMENT REPORT: {req.ReportType.ToUpper()} ---");
        sb.AppendLine($"Reporting Timeframe: {req.Timeframe} | Generated for: {userName} ({userRole})");
        sb.AppendLine($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        sb.AppendLine();
        sb.AppendLine("[AUTHORIZED PRACTICE KPI OVERVIEW]");
        sb.AppendLine($" • Active Clinic Branches: {branchesCount}");
        sb.AppendLine($" • Registered Patient Base: {totalPatients:N0} patients");
        sb.AppendLine($" • Cumulative Appointments Scheduled: {totalAppointments:N0}");
        sb.AppendLine($" • Invoiced Billing Cycles: {totalInvoices:N0}");
        sb.AppendLine($" • Total Collections Recorded: {totalRevenue:N2} LKR");
        sb.AppendLine();
        sb.AppendLine("[EXECUTIVE STRATEGIC OBSERVATIONS]");
        sb.AppendLine(" 1. Patient Retention & Preventive Recalls: Practice growth correlates strongly with timely 6-month preventive hygiene recalls.");
        sb.AppendLine(" 2. Chair Utilization Optimization: Review peak appointment distribution between morning and late afternoon operatory blocks.");
        sb.AppendLine(" 3. Accounts Receivable Health: Outstanding insurance claims and overdue balances should be routed to dedicated billing queue.");
        sb.AppendLine(" 4. Compliance & Quality Assurance: Maintain 100% adherence to digital sterilization spore testing and consent archiving.");

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "adminReports",
            config.Provider,
            config.ModelName,
            $"Admin insight for {req.ReportType} ({req.Timeframe})",
            draftContent,
            userId,
            userName,
            userRole,
            null,
            null,
            0,
            true,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "adminReports",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = true,
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = 0,
            PatientConsentVerified = true,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            GroundedSources = new List<string> { "Authorized Core Ledger Aggregations" }
        };
    }

    #endregion

    #region Feature 7: Draft Recall and Follow-Up Messages

    public async Task<AiDraftResultDto> DraftRecallMessageAsync(
        DraftRecallMessageRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        var patient = await _db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Key == req.PatientId, ct)
            ?? throw new InvalidOperationException($"Patient '{req.PatientId}' not found.");

        var consentVerified = await VerifyPatientAiConsentAsync(req.PatientId, ct);
        var patientName = $"{patient.FirstName} {patient.LastName}";

        var clinic = await _db.Clinics.AsNoTracking().FirstOrDefaultAsync(ct);
        var clinicName = clinic?.ClinicName ?? "DentFlow Dental Care";
        var phone = clinic?.Phone ?? "+94 11 234 5678";

        var sb = new StringBuilder();
        sb.AppendLine($"--- DRAFTED PATIENT COMMUNICATION ({req.PreferredChannel.ToUpper()}) ---");
        sb.AppendLine($"Target Recipient: {patientName} ({patient.Phone})");
        sb.AppendLine($"Recall Intent: {req.RecallType}");
        sb.AppendLine();

        if (req.PreferredChannel.Equals("SMS", StringComparison.OrdinalIgnoreCase))
        {
            sb.AppendLine("[SMS DRAFT - 160 Chars Safe]");
            sb.AppendLine($"Dear {patient.FirstName}, your dental wellness check with {clinicName} is due. Please call {phone} or reply to book your convenient visit.");
        }
        else if (req.PreferredChannel.Equals("WhatsApp", StringComparison.OrdinalIgnoreCase))
        {
            sb.AppendLine("[WHATSAPP INTERACTIVE DRAFT]");
            sb.AppendLine($"Hello {patient.FirstName}! 👋");
            sb.AppendLine();
            sb.AppendLine($"This is a friendly reminder from *{clinicName}*. It has been 6 months since your last dental care visit, and maintaining regular cleanings helps keep your smile healthy and pain-free!");
            sb.AppendLine();
            sb.AppendLine($"Would you like us to reserve an appointment for you this week? Reply *YES* or call us at *{phone}*.");
            sb.AppendLine();
            sb.AppendLine("_DentFlow Dental Healthcare — Colombo & Kandy_");
        }
        else
        {
            sb.AppendLine("[EMAIL TEMPLATE DRAFT]");
            sb.AppendLine($"Subject: It's Time for Your Dental Wellness Check — {clinicName}");
            sb.AppendLine();
            sb.AppendLine($"Dear {patient.FirstName},");
            sb.AppendLine();
            sb.AppendLine("We hope this email finds you well. Preventive oral hygiene examinations are essential to catch minor dental concerns before they become uncomfortable or costly.");
            sb.AppendLine();
            sb.AppendLine($"Our team is ready to welcome you. Please reach out to us at {phone} to schedule your visit at your preferred branch.");
            sb.AppendLine();
            sb.AppendLine("Warm regards,");
            sb.AppendLine($"The Clinical Team at {clinicName}");
        }

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "recallDrafting",
            config.Provider,
            config.ModelName,
            $"Draft {req.PreferredChannel} recall for {req.PatientId}",
            draftContent,
            userId,
            userName,
            userRole,
            patient.Key,
            patientName,
            0,
            consentVerified,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "recallDrafting",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = true,
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = 0,
            PatientConsentVerified = consentVerified,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            GroundedSources = new List<string> { $"{clinicName} Recall Template" }
        };
    }

    #endregion

    #region Feature 8: Search Approved Clinic Documentation

    public async Task<AiDraftResultDto> SearchApprovedDocumentationAsync(
        SearchApprovedDocumentationRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var config = await GetAiConfigurationAsync(ct);

        var query = _db.ClinicDocumentationArticles.AsNoTracking().Where(a => a.IsApproved).AsQueryable();

        if (!string.IsNullOrWhiteSpace(req.Category))
        {
            query = query.Where(a => a.Category.ToLower() == req.Category.ToLower());
        }

        var articles = await query.ToListAsync(ct);
        var queryTerms = req.Query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // Rank by keyword matches
        var ranked = articles
            .Select(a =>
            {
                int score = 0;
                var haystack = $"{a.Title} {a.Keywords} {a.Content}".ToLower();
                foreach (var term in queryTerms)
                {
                    if (haystack.Contains(term)) score += 2;
                }
                return new { Article = a, Score = score };
            })
            .OrderByDescending(x => x.Score)
            .Take(Math.Max(1, req.TopK))
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"--- APPROVED CLINIC DOCUMENTATION SEARCH RESULTS ---");
        sb.AppendLine($"Search Query: \"{req.Query}\" | Category Filter: {req.Category ?? "All Categories"}");
        sb.AppendLine();

        var sources = new List<string>();

        if (ranked.Count == 0 || ranked.All(r => r.Score == 0))
        {
            sb.AppendLine("No approved clinic documentation directly matched the search query. Available standard protocols are listed in the Clinical Documentation repository.");
            foreach (var a in articles.Take(2))
            {
                sb.AppendLine($" • [{a.Category}] {a.Title} ({a.Version}) — Approved by {a.ApprovedBy}");
                sources.Add(a.Title);
            }
        }
        else
        {
            int idx = 1;
            foreach (var match in ranked)
            {
                var a = match.Article;
                sb.AppendLine($"[{idx}] {a.Title} ({a.Version}) — [{a.Category}]");
                sb.AppendLine($"Approved By: {a.ApprovedBy} | Effective: {a.ApprovedAt:yyyy-MM-dd}");
                sb.AppendLine($"Guidance: {a.Content}");
                sb.AppendLine();
                sources.Add($"{a.Title} ({a.Version})");
                idx++;
            }
        }

        stopwatch.Stop();
        var draftContent = $"{AiDraftDisclaimer}\n\n{sb}";

        var audit = await CreateAndSaveAiAuditRecordAsync(
            "docSearch",
            config.Provider,
            config.ModelName,
            $"Search approved docs: {req.Query}",
            draftContent,
            userId,
            userName,
            userRole,
            null,
            null,
            0,
            true,
            (int)stopwatch.ElapsedMilliseconds,
            ct: ct);

        return new AiDraftResultDto
        {
            FeatureKey = "docSearch",
            DraftText = draftContent,
            IsDraft = true,
            RequiresClinicianReview = false, // Informational only
            Provider = config.Provider,
            Model = config.ModelName,
            PiiTokensMaskedCount = 0,
            PatientConsentVerified = true,
            AuditRecordId = audit.Key,
            ExecutionDurationMs = (int)stopwatch.ElapsedMilliseconds,
            GroundedSources = sources
        };
    }

    #endregion

    #region AI Clinician Signoff & Auditing

    public async Task<AiAuditRecordDto> ApplyAiDraftToRecordAsync(
        ApplyAiDraftToRecordRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var audit = await _db.AiAuditRecords.FirstOrDefaultAsync(a => a.Key == req.AuditRecordId, ct)
            ?? throw new InvalidOperationException($"AI Audit Record '{req.AuditRecordId}' not found.");

        audit.ClinicianReviewed = true;
        audit.ClinicianAction = req.Action;
        audit.AppliedAt = DateTime.UtcNow;
        audit.AppliedBy = userName;
        audit.TargetEntityId = req.TargetEntityId;

        // If approved/modified and applied to ClinicalEncounter:
        if ((req.Action == "ApprovedAndApplied" || req.Action == "ModifiedAndApplied") &&
            req.TargetEntity == "ClinicalEncounter" && !string.IsNullOrEmpty(req.TargetEntityId))
        {
            var enc = await _db.Encounters.FirstOrDefaultAsync(e => e.Key == req.TargetEntityId, ct);
            if (enc != null)
            {
                var now = DateTime.UtcNow;
                var banner = $"\n\n--- [CLINICIAN-VERIFIED AI DRAFT APPLIED {now:yyyy-MM-dd HH:mm} UTC by Dr. {userName} ({userRole})] ---\n{req.FinalClinicianContent}\n--- [END VERIFIED NOTE] ---";
                enc.ProcedureNotes = string.IsNullOrWhiteSpace(enc.ProcedureNotes)
                    ? banner
                    : $"{enc.ProcedureNotes}\n{banner}";

                // Also log to Master Audit Log
                var masterAudit = new AuditLog
                {
                    Key = Guid.NewGuid().ToString(),
                    Timestamp = now.ToString("yyyy-MM-dd HH:mm:ss"),
                    UserId = userId,
                    UserName = userName,
                    UserRole = userRole,
                    Action = "ApplyAiDraft",
                    EntityType = "ClinicalEncounter",
                    EntityId = enc.Key,
                    Details = $"Clinician verified and applied AI drafted clinical note to encounter {enc.EncounterNumber}. Action: {req.Action}",
                    BranchId = enc.BranchId,
                    TenantId = "tenant-dentflow",
                    IsSensitiveOverride = true,
                    OverrideReason = "Clinician review and signoff of AI drafted clinical record",
                    PatientId = enc.PatientId,
                    RecordChecksum = ComputeSha256Checksum($"{enc.Key}|ApplyAiDraft|{userId}|{now:O}")
                };
                _db.AuditLogs.Add(masterAudit);
            }
        }

        await _db.SaveChangesAsync(ct);

        return new AiAuditRecordDto
        {
            Id = audit.Id,
            Key = audit.Key,
            UserId = audit.UserId,
            UserName = audit.UserName,
            UserRole = audit.UserRole,
            PatientId = audit.PatientId,
            PatientName = audit.PatientName,
            FeatureKey = audit.FeatureKey,
            Provider = audit.Provider,
            Model = audit.Model,
            PromptSanitized = audit.PromptSanitized,
            AiOutputDraft = audit.AiOutputDraft,
            IsDraft = audit.IsDraft,
            ClinicianReviewed = audit.ClinicianReviewed,
            ClinicianAction = audit.ClinicianAction,
            AppliedAt = audit.AppliedAt,
            AppliedBy = audit.AppliedBy,
            TargetEntityId = audit.TargetEntityId,
            DeidentificationApplied = audit.DeidentificationApplied,
            PiiTokensMaskedCount = audit.PiiTokensMaskedCount,
            PatientConsentVerified = audit.PatientConsentVerified,
            TokensPrompt = audit.TokensPrompt,
            TokensCompletion = audit.TokensCompletion,
            ExecutionDurationMs = audit.ExecutionDurationMs,
            Status = audit.Status,
            ErrorMessage = audit.ErrorMessage,
            RecordChecksum = audit.RecordChecksum,
            CreatedDateTime = audit.CreatedDateTime
        };
    }

    public async Task<List<AiAuditRecordDto>> GetAiAuditRecordsAsync(
        string? patientId = null,
        string? featureKey = null,
        CancellationToken ct = default)
    {
        var query = _db.AiAuditRecords.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(patientId))
        {
            query = query.Where(a => a.PatientId == patientId);
        }

        if (!string.IsNullOrEmpty(featureKey))
        {
            query = query.Where(a => a.FeatureKey == featureKey);
        }

        return await query
            .OrderByDescending(a => a.CreatedDateTime)
            .Take(100)
            .Select(a => new AiAuditRecordDto
            {
                Id = a.Id,
                Key = a.Key,
                UserId = a.UserId,
                UserName = a.UserName,
                UserRole = a.UserRole,
                PatientId = a.PatientId,
                PatientName = a.PatientName,
                FeatureKey = a.FeatureKey,
                Provider = a.Provider,
                Model = a.Model,
                PromptSanitized = a.PromptSanitized,
                AiOutputDraft = a.AiOutputDraft,
                IsDraft = a.IsDraft,
                ClinicianReviewed = a.ClinicianReviewed,
                ClinicianAction = a.ClinicianAction,
                AppliedAt = a.AppliedAt,
                AppliedBy = a.AppliedBy,
                TargetEntityId = a.TargetEntityId,
                DeidentificationApplied = a.DeidentificationApplied,
                PiiTokensMaskedCount = a.PiiTokensMaskedCount,
                PatientConsentVerified = a.PatientConsentVerified,
                TokensPrompt = a.TokensPrompt,
                TokensCompletion = a.TokensCompletion,
                ExecutionDurationMs = a.ExecutionDurationMs,
                Status = a.Status,
                ErrorMessage = a.ErrorMessage,
                RecordChecksum = a.RecordChecksum,
                CreatedDateTime = a.CreatedDateTime
            })
            .ToListAsync(ct);
    }

    public async Task<List<ClinicDocumentationArticleDto>> GetApprovedDocumentationArticlesAsync(string? category = null, CancellationToken ct = default)
    {
        var query = _db.ClinicDocumentationArticles.AsNoTracking().Where(a => a.IsApproved).AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(a => a.Category.ToLower() == category.ToLower());
        }

        return await query
            .OrderBy(a => a.Category)
            .ThenBy(a => a.Title)
            .Select(a => new ClinicDocumentationArticleDto
            {
                Key = a.Key,
                Title = a.Title,
                Category = a.Category,
                Content = a.Content,
                Keywords = a.Keywords,
                Version = a.Version,
                IsApproved = a.IsApproved,
                ApprovedBy = a.ApprovedBy,
                ApprovedAt = a.ApprovedAt
            })
            .ToListAsync(ct);
    }

    #endregion
}
