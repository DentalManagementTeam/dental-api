using System.Text.Json;
using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public partial class DentalClinicService
{
    #region Consent, Compliance & Clinical Safety Implementation

    private async Task EnsureConsentsSeededAsync(CancellationToken ct)
    {
        if (await _db.ConsentFormTemplates.AnyAsync(ct))
        {
            return;
        }

        // 1. Seed Templates for All 8 Configurable Categories
        var templates = new List<ConsentFormTemplate>
        {
            new()
            {
                Key = "tmpl-consent-general-01",
                Category = "GeneralTreatment",
                Title = "General Dental Examination, Diagnostics & Preventive Care",
                FormCode = "CF-GEN-01",
                Version = "v1.2",
                Language = "en",
                Summary = "Comprehensive informed consent for clinical dental examination, digital radiographs, diagnostic periodontal charting, scaling, prophylaxis, and fluoride application.",
                ContentHtml = "<p>I hereby authorize the dental clinicians and licensed auxiliary staff of <strong>DentFlow Clinic Network</strong> to perform a comprehensive clinical examination, necessary diagnostic radiographs (bitewings, periapicals, OPG), and routine dental prophylaxis.</p><p>I understand that diagnostic examination may reveal unanticipated dental conditions requiring further treatment. I retain the right to discuss and approve any further treatment before it is undertaken, and I may withdraw consent at any time without prejudice to ongoing basic care.</p>",
                RiskDisclosures = "Minor gingival discomfort or bleeding during probing and scaling, transient sensitivity to temperature, localized mild soft-tissue tenderness.",
                AlternativeTreatments = "Elective deferral of preventive care; manual visual inspection without radiographical confirmation (understanding diagnostic limitations).",
                StatutoryNotice = "Processed in accordance with the Sri Lanka Personal Data Protection Act No. 9 of 2022 and Sri Lanka Medical Council (SLMC) Clinical Practice Guidelines.",
                RequiresGuardianForMinors = true,
                DefaultRetentionYears = 10,
                IsMandatory = true,
                IsActive = true,
                CreatedBy = "Clinical Governance Committee"
            },
            new()
            {
                Key = "tmpl-consent-surg-02",
                Category = "SpecificProcedures",
                Title = "Informed Consent for Specific Invasive & Surgical Dental Procedures",
                FormCode = "CF-SURG-02",
                Version = "v2.0",
                Language = "en",
                Summary = "Mandatory procedure-specific consent for surgical extractions, surgical endodontics (apicoectomy), dental implant placement, bone grafting, and periodontal flap surgery.",
                ContentHtml = "<p>I give my informed consent for the specific dental procedure described in my clinical plan. The clinician has explained the clinical indications, planned surgical protocol, expected post-operative course, and foreseeable risks.</p><p>I understand that medicine and surgery are not exact sciences and no guarantee of absolute outcome has been given. I agree to adhere to all post-operative instructions provided by the clinic.</p>",
                RiskDisclosures = "Post-operative pain, edema, and ecchymosis; alveolar osteitis (dry socket); root tip fracture requiring surgical retrieval; temporary or persistent altered lip, chin, or tongue sensation (inferior alveolar / lingual nerve neuropraxia); sinus perforation during maxillary posterior interventions.",
                AlternativeTreatments = "Endodontic retreatment, non-surgical conservative observation, conventional fixed or removable prosthodontics without osseointegrated implants.",
                StatutoryNotice = "Sri Lanka Medical Council (SLMC) Informed Consent Guidelines under Medical Ordinance No. 26 of 1927 and Amendments.",
                RequiresGuardianForMinors = true,
                DefaultRetentionYears = 10,
                IsMandatory = true,
                IsActive = true,
                CreatedBy = "Oral & Maxillofacial Surgical Board"
            },
            new()
            {
                Key = "tmpl-consent-anes-03",
                Category = "AnesthesiaOrSedation",
                Title = "Local Dental Anesthesia, Nerve Blocks & Conscious Sedation",
                FormCode = "CF-ANES-03",
                Version = "v1.1",
                Language = "en",
                Summary = "Consent for the administration of local dental anesthetics (Articaine, Lidocaine with Epinephrine), regional nerve blocks, and conscious sedation (Nitrous Oxide / Oral Sedatives).",
                ContentHtml = "<p>I consent to the administration of local anesthetics and/or conscious sedation techniques deemed necessary by the clinician to facilitate painless dental treatment.</p><p>I have informed the clinician of all known medical conditions, hypertension, cardiac anomalies, allergies (especially to amide anesthetics or sulfites), and all current prescription or herbal medications.</p>",
                RiskDisclosures = "Transient tachycardia or palpitations due to vasoconstrictor; localized hematoma or injection-site soreness; prolonged numbness (2-5 hours); accidental cheek or lip biting while numb; rare idiosyncratic allergic reactions; temporary facial muscle paresis.",
                AlternativeTreatments = "Vasoconstrictor-free local anesthetic formulations (Mepivacaine 3%); treatment under deep sedation or general anesthesia in an accredited hospital facility.",
                StatutoryNotice = "Ministry of Health Sri Lanka Guidelines for Outpatient Conscious Sedation & Local Anesthesia in Dental Surgery.",
                RequiresGuardianForMinors = true,
                DefaultRetentionYears = 10,
                IsMandatory = true,
                IsActive = true,
                CreatedBy = "Anesthesiology Advisory Group"
            },
            new()
            {
                Key = "tmpl-consent-photo-04",
                Category = "Photography",
                Title = "Clinical Intraoral Photography, Radiographic Imaging & Scientific Use",
                FormCode = "CF-PHOTO-04",
                Version = "v1.0",
                Language = "en",
                Summary = "Consent for digital intraoral photography, facial aesthetic records, 3D optical impressions, and their use in medical record documentation, laboratory communication, and de-identified education.",
                ContentHtml = "<p>I authorize the dental team to capture digital photographs, video recordings, radiographs, and optical scans of my teeth, mouth, and facial profile.</p><p>I understand these images form an integral part of my medical record and are utilized for dental laboratory fabrication. I may specify whether de-identified images may be used for clinical peer review and educational presentations.</p>",
                RiskDisclosures = "Minimal physical discomfort from intraoral mirrors, lip retractors, or optical scanner tips.",
                AlternativeTreatments = "Treatment without clinical photographic documentation; mandatory statutory diagnostic radiographs remain preserved as required by law.",
                StatutoryNotice = "Section 6 (Special Categories of Personal Data) of the Sri Lanka Personal Data Protection Act No. 9 of 2022.",
                RequiresGuardianForMinors = true,
                DefaultRetentionYears = 10,
                IsMandatory = false,
                IsActive = true,
                CreatedBy = "Clinical Documentation Officer"
            },
            new()
            {
                Key = "tmpl-consent-pdpa-05",
                Category = "DataProcessing",
                Title = "Processing, Custody & Protection of Personal Health Information (PDPA)",
                FormCode = "CF-PDPA-05",
                Version = "v1.3",
                Language = "en",
                Summary = "Statutory data processing consent governing the collection, electronic storage, encryption, and lawful custody of sensitive personal health records under Sri Lanka PDPA.",
                ContentHtml = "<p>In compliance with the <strong>Personal Data Protection Act No. 9 of 2022 (PDPA) of Sri Lanka</strong>, I consent to <strong>DentFlow Dental Management Network</strong> collecting, processing, and maintaining my personal identification, medical history, dental records, and financial ledger.</p><p>I acknowledge my statutory rights to request access to my health records, rectify inaccuracies, and request erasure subject to statutory medical record retention obligations (minimum 10 years for adults, age 25 for minors).</p>",
                RiskDisclosures = "Electronic transmission risks mitigated through 256-bit AES encryption at rest and TLS 1.3 in transit.",
                AlternativeTreatments = "Limitation of non-clinical data processing; essential diagnostic and medical treatment records remain legally mandatory under health legislation.",
                StatutoryNotice = "Sections 5, 6, 7, 12 and Part II of the Sri Lanka Personal Data Protection Act No. 9 of 2022 (PDPA).",
                RequiresGuardianForMinors = true,
                DefaultRetentionYears = 10,
                IsMandatory = true,
                IsActive = true,
                CreatedBy = "Data Protection Officer"
            },
            new()
            {
                Key = "tmpl-consent-ref-06",
                Category = "ExternalReferrals",
                Title = "Disclosure of Clinical Records for Specialist Referrals & External Diagnostic Testing",
                FormCode = "CF-REF-06",
                Version = "v1.0",
                Language = "en",
                Summary = "Consent to securely share patient radiographs, clinical encounters, models, and biopsy specimens with external dental specialists, hospitals, and histopathology laboratories.",
                ContentHtml = "<p>I consent to the sharing of relevant extracts of my clinical dossier, digital radiographs, intraoral scans, and laboratory specimens with designated specialist consultants, oral pathology centers, or secondary care hospitals for tertiary clinical management.</p><p>Transmission will occur via encrypted medical exchange protocols, and the receiving practitioner is bound by professional medical confidentiality.</p>",
                RiskDisclosures = "Separate consultation or diagnostic fees may be incurred from external specialist or laboratory providers.",
                AlternativeTreatments = "Direct self-referral by patient with physical handover of printed films and sealed referral letters.",
                StatutoryNotice = "Sri Lanka Medical Council (SLMC) Code of Conduct & Inter-Practitioner Communications Protocol.",
                RequiresGuardianForMinors = true,
                DefaultRetentionYears = 10,
                IsMandatory = false,
                IsActive = true,
                CreatedBy = "Referral Management Officer"
            },
            new()
            {
                Key = "tmpl-consent-comm-07",
                Category = "ElectronicCommunications",
                Title = "Electronic Communications via SMS, Email, and WhatsApp",
                FormCode = "CF-COMM-07",
                Version = "v1.1",
                Language = "en",
                Summary = "Consent to receive automated clinical appointment reminders, digital prescription summaries, invoices, payment receipts, and preventive recall notifications via digital channels.",
                ContentHtml = "<p>I consent to receiving transactional clinic notifications via SMS, Email, and WhatsApp. I understand that to protect my medical privacy, messages delivered across unsecured external channels will automatically have sensitive diagnoses and controlled medication details redacted.</p><p>I can update my channel preferences or opt out of non-urgent communications at any time in the patient portal or at clinic reception.</p>",
                RiskDisclosures = "Potential interception if patient's personal device or email account is shared or compromised.",
                AlternativeTreatments = "Opting for in-clinic paper printouts and telephone voice calls only.",
                StatutoryNotice = "Sri Lanka Electronic Transactions Act No. 19 of 2006 and PDPA Direct Communication Provisions.",
                RequiresGuardianForMinors = false,
                DefaultRetentionYears = 10,
                IsMandatory = false,
                IsActive = true,
                CreatedBy = "Communications Director"
            },
            new()
            {
                Key = "tmpl-consent-minor-08",
                Category = "GuardianConsentForMinors",
                Title = "Parental / Legal Guardian Consent & Representation for Minor Patients",
                FormCode = "CF-MINOR-08",
                Version = "v2.0",
                Language = "en",
                Summary = "Statutory legal representation agreement executed by a parent or court-appointed guardian authorizing dental care, radiographic examination, and local anesthesia for a patient under 18 years of age.",
                ContentHtml = "<p>I affirm that I am the biological parent or legally recognized guardian of the minor patient named herein, possessing full legal custody and authority to consent to dental care, examinations, diagnostic x-rays, and emergency clinical treatments on their behalf.</p><p>I agree to accompany the minor to appointments or provide written authorization for an approved surrogate adult escort. I understand that medical records for minors must be retained until the minor attains age 25 in accordance with statutory requirements.</p>",
                RiskDisclosures = "Parental attendance required for all invasive procedures; pediatric behavioral management techniques explained prior to care.",
                AlternativeTreatments = "Treatment postponement if non-emergent until second legal guardian review or alternative pediatric sedation center consult.",
                StatutoryNotice = "Sri Lanka Age of Majority Ordinance No. 7 of 1865 & Ministry of Health Guidelines for Pediatric Healthcare Consent.",
                RequiresGuardianForMinors = true,
                DefaultRetentionYears = 25,
                IsMandatory = true,
                IsActive = true,
                CreatedBy = "Pediatric Clinical Lead"
            }
        };

        await _db.ConsentFormTemplates.AddRangeAsync(templates, ct);

        // 2. Seed Initial Patient Consent Records
        var now = DateTime.UtcNow;
        var sampleConsents = new List<PatientConsentRecord>
        {
            new()
            {
                Key = "csr-101-gen",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                PatientId = "p-101",
                PatientName = "Sunil Perera",
                TemplateId = "tmpl-consent-general-01",
                FormVersion = "v1.2",
                Category = "GeneralTreatment",
                Title = "General Dental Examination, Diagnostics & Preventive Care",
                Scope = "GeneralCare",
                Status = "Granted",
                GrantedDateTime = now.AddMonths(-3),
                RetentionUntilDateTime = now.AddYears(10),
                RetentionStatus = "ActiveRetention",
                LegalHold = false,
                IsMinor = false,
                PatientAgeAtConsent = 42,
                SignerType = "Patient",
                SignerName = "Sunil Perera",
                SignatureType = "DigitalCanvas",
                SignatureData = "data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='160' height='40'><path d='M10 25 Q 30 5, 60 20 T 110 25 T 150 15' stroke='%230f766e' fill='none' stroke-width='2'/></svg>",
                SignerIpAddress = "192.168.1.104",
                SignerDeviceInfo = "DentalOS Chairside Tablet #02 (iPadOS 17.4)",
                ConfirmedUnderstanding = true,
                CopyProvidedToPatient = true,
                WitnessStaffName = "Dr. Rohan Wickramasinghe",
                WitnessStaffRole = "Dentist",
                WitnessStaffLicense = "SLMC-DEN-4821",
                ClinicalNotes = "Explained routine prophylaxis and digital bitewing protocol. Patient demonstrated complete understanding and signed digitally.",
                JurisdictionLegalNotice = "Sri Lanka Personal Data Protection Act No. 9 of 2022 & SLMC Informed Consent Guidelines.",
                ComplianceDisclaimer = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
            },
            new()
            {
                Key = "csr-101-surg",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                PatientId = "p-101",
                PatientName = "Sunil Perera",
                TemplateId = "tmpl-consent-surg-02",
                FormVersion = "v2.0",
                Category = "SpecificProcedures",
                Title = "Informed Consent for Surgical Extraction of Impacted Third Molar #48",
                SpecificProcedureName = "Surgical Extraction of Impacted Third Molar #48 with Buccal Bone Guttering",
                ToothOrSite = "#48 (Mandibular Right 3rd Molar)",
                Scope = "PerProcedure",
                Status = "Granted",
                GrantedDateTime = now.AddDays(-14),
                RetentionUntilDateTime = now.AddYears(10),
                RetentionStatus = "ActiveRetention",
                LegalHold = false,
                IsMinor = false,
                PatientAgeAtConsent = 42,
                SignerType = "Patient",
                SignerName = "Sunil Perera",
                SignatureType = "DigitalCanvas",
                SignatureData = "data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='160' height='40'><path d='M15 30 Q 40 10, 80 25 T 130 18' stroke='%230f766e' fill='none' stroke-width='2'/></svg>",
                SignerIpAddress = "192.168.1.104",
                SignerDeviceInfo = "DentalOS Chairside Tablet #02",
                ConfirmedUnderstanding = true,
                CopyProvidedToPatient = true,
                WitnessStaffName = "Dr. Rohan Wickramasinghe",
                WitnessStaffRole = "Oral & Maxillofacial Surgeon",
                WitnessStaffLicense = "SLMC-DEN-4821",
                ClinicalNotes = "OPG reviewed. Informed patient of proximity to inferior alveolar nerve canal; potential transient paresthesia discussed in detail.",
                JurisdictionLegalNotice = "Sri Lanka Medical Council (SLMC) Clinical Practice Standard for Surgical Procedures.",
                ComplianceDisclaimer = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
            },
            new()
            {
                Key = "csr-102-minor",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                PatientId = "p-102",
                PatientName = "Kavindi Silva",
                TemplateId = "tmpl-consent-minor-08",
                FormVersion = "v2.0",
                Category = "GuardianConsentForMinors",
                Title = "Parental / Legal Guardian Representation & Pediatric Care Consent",
                SpecificProcedureName = "Pediatric Pit and Fissure Sealants & Fluoride Varnish Therapy",
                Scope = "GeneralCare",
                Status = "Granted",
                GrantedDateTime = now.AddMonths(-1),
                RetentionUntilDateTime = now.AddYears(16), // Minor is 9 yrs old -> retain until age 25 (16 more years)
                RetentionStatus = "ActiveRetention",
                LegalHold = false,
                IsMinor = true,
                PatientAgeAtConsent = 9,
                SignerType = "Guardian",
                SignerName = "Malini Silva",
                GuardianName = "Malini Silva",
                GuardianRelationship = "Mother",
                GuardianIdNumber = "198358401294",
                GuardianPhone = "+94 71 889 2314",
                SignatureType = "DigitalCanvas",
                SignatureData = "data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='160' height='40'><path d='M10 20 Q 50 2, 90 28 T 145 10' stroke='%230f766e' fill='none' stroke-width='2'/></svg>",
                SignerIpAddress = "192.168.1.110",
                SignerDeviceInfo = "Reception Check-In Terminal (Win11 Pro)",
                ConfirmedUnderstanding = true,
                CopyProvidedToPatient = true,
                WitnessStaffName = "Kumari Fernando",
                WitnessStaffRole = "Dental Nurse",
                WitnessStaffLicense = "SLMC-NUR-1142",
                ClinicalNotes = "Verified Mother's National Identity Card (NIC). Mother consented to preventive sealants on first permanent molars #16, #26, #36, #46.",
                JurisdictionLegalNotice = "Sri Lanka Age of Majority Ordinance & Pediatric Healthcare Consent Framework. Statutory retention extended to age 25.",
                ComplianceDisclaimer = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
            },
            new()
            {
                Key = "csr-103-withdrawn",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                PatientId = "p-103",
                PatientName = "Ruwan Jayasuriya",
                TemplateId = "tmpl-consent-photo-04",
                FormVersion = "v1.0",
                Category = "Photography",
                Title = "Clinical Intraoral Photography & Aesthetic Case Records",
                Scope = "GeneralCare",
                Status = "Withdrawn",
                GrantedDateTime = now.AddMonths(-5),
                WithdrawalDateTime = now.AddDays(-2),
                WithdrawalReason = "Patient requested removal of clinical facial portrait photos from external aesthetic gallery due to personal privacy preferences.",
                WithdrawnBy = "Ruwan Jayasuriya (Patient)",
                WithdrawalAcknowledgedByStaff = "Dr. Anura Bandara",
                WithdrawalClinicalImpactNotes = "Acknowledged patient privacy withdrawal under Sri Lanka PDPA Section 14. Facial pictures purged from web gallery; diagnostic radiographs preserved in private clinical record.",
                RetentionUntilDateTime = now.AddYears(10),
                RetentionStatus = "ActiveRetention",
                LegalHold = false,
                IsMinor = false,
                PatientAgeAtConsent = 35,
                SignerType = "Patient",
                SignerName = "Ruwan Jayasuriya",
                SignatureType = "DigitalCanvas",
                SignatureData = "data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='160' height='40'><path d='M10 15 Q 60 30, 100 10 T 150 25' stroke='%230f766e' fill='none' stroke-width='2'/></svg>",
                SignerIpAddress = "192.168.1.105",
                SignerDeviceInfo = "Chairside Surface Pro",
                ConfirmedUnderstanding = true,
                CopyProvidedToPatient = true,
                WitnessStaffName = "Dr. Anura Bandara",
                WitnessStaffRole = "Dentist",
                WitnessStaffLicense = "SLMC-DEN-3912",
                JurisdictionLegalNotice = "Sri Lanka PDPA No. 9 of 2022 Right to Withdraw Consent & Image Privacy.",
                ComplianceDisclaimer = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
            },
            new()
            {
                Key = "csr-104-legalhold",
                TenantId = "tenant-dentflow",
                BranchId = "b-kandy",
                PatientId = "p-104",
                PatientName = "Anusha Dharmaratne",
                TemplateId = "tmpl-consent-surg-02",
                FormVersion = "v2.0",
                Category = "SpecificProcedures",
                Title = "Informed Consent for Anterior Maxillary Crown Crown Lengthening Surgery",
                SpecificProcedureName = "Surgical Crown Lengthening with Osseous Resection (#11, #21)",
                ToothOrSite = "#11, #21 (Maxillary Central Incisors)",
                Scope = "PerProcedure",
                Status = "Granted",
                GrantedDateTime = now.AddMonths(-2),
                RetentionUntilDateTime = now.AddYears(10),
                RetentionStatus = "LegalHold",
                LegalHold = true,
                LegalHoldReason = "Insurance dispute and clinical peer audit hold requested by patient dental insurer.",
                IsMinor = false,
                PatientAgeAtConsent = 29,
                SignerType = "Patient",
                SignerName = "Anusha Dharmaratne",
                SignatureType = "DigitalCanvas",
                SignatureData = "data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='160' height='40'><path d='M20 25 Q 50 5, 90 20 T 140 15' stroke='%230f766e' fill='none' stroke-width='2'/></svg>",
                SignerIpAddress = "192.168.2.55",
                SignerDeviceInfo = "Kandy Branch Chairside Workstation",
                ConfirmedUnderstanding = true,
                CopyProvidedToPatient = true,
                WitnessStaffName = "Dr. Priyantha Senanayake",
                WitnessStaffRole = "Periodontist",
                WitnessStaffLicense = "SLMC-DEN-5110",
                ClinicalNotes = "Biological width considerations discussed. Patient signed consent after surgical guide trial.",
                JurisdictionLegalNotice = "Sri Lanka Medical Council (SLMC) Surgical Ethics & Clinical Audit Standards.",
                ComplianceDisclaimer = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
            }
        };

        await _db.PatientConsentRecords.AddRangeAsync(sampleConsents, ct);

        // 3. Seed Initial Audit Entries
        var audits = new List<ConsentAuditEntry>
        {
            new()
            {
                Key = "cae-101-1",
                ConsentRecordId = "csr-101-gen",
                PatientId = "p-101",
                Action = "Signed",
                ActorName = "Sunil Perera",
                ActorRole = "Patient",
                Timestamp = now.AddMonths(-3),
                IpAddress = "192.168.1.104",
                Details = "Informed consent captured digitally via chairside signature canvas."
            },
            new()
            {
                Key = "cae-101-2",
                ConsentRecordId = "csr-101-surg",
                PatientId = "p-101",
                Action = "Signed",
                ActorName = "Dr. Rohan Wickramasinghe",
                ActorRole = "Dentist",
                Timestamp = now.AddDays(-14),
                IpAddress = "192.168.1.104",
                Details = "Surgical consent for tooth #48 signed by patient and witnessed by clinician."
            },
            new()
            {
                Key = "cae-102-1",
                ConsentRecordId = "csr-102-minor",
                PatientId = "p-102",
                Action = "Signed",
                ActorName = "Malini Silva (Mother)",
                ActorRole = "Guardian",
                Timestamp = now.AddMonths(-1),
                IpAddress = "192.168.1.110",
                Details = "Pediatric guardian consent signed. Statutory retention locked to age 25."
            },
            new()
            {
                Key = "cae-103-1",
                ConsentRecordId = "csr-103-withdrawn",
                PatientId = "p-103",
                Action = "Withdrawn",
                ActorName = "Ruwan Jayasuriya",
                ActorRole = "Patient",
                Timestamp = now.AddDays(-2),
                IpAddress = "192.168.1.105",
                Details = "Consent revoked by patient for clinical photography. Image assets unlinked."
            },
            new()
            {
                Key = "cae-104-1",
                ConsentRecordId = "csr-104-legalhold",
                PatientId = "p-104",
                Action = "LegalHoldApplied",
                ActorName = "Dr. Rohan Wickramasinghe",
                ActorRole = "Clinic Owner",
                Timestamp = now.AddDays(-10),
                IpAddress = "192.168.2.55",
                Details = "Preservation hold locked on record pending insurance adjudication."
            }
        };

        await _db.ConsentAuditEntries.AddRangeAsync(audits, ct);

        // 4. Seed Clinical Safety Compliance Records
        var complianceRecords = new List<ClinicalSafetyComplianceRecord>
        {
            new()
            {
                Key = "comp-pdpa-01",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                StandardName = "Sri Lanka Personal Data Protection Act No. 9 of 2022 (PDPA)",
                Category = "HealthcarePrivacy",
                Status = "AuditReady",
                RequirementsSummary = "Lawful processing of sensitive health data, explicit consent mechanisms, purpose specification, patient rights (access, rectification, withdrawal), and 256-bit cryptographic safeguards.",
                ImplementedSafeguards = "Role-based authorization (RBAC), database encryption at rest, automatic PHI redaction on external channels, consent withdrawal tracking, comprehensive audit logs.",
                JurisdictionNotes = "Directly enforceable in Sri Lanka under Data Protection Authority oversight. Clinical retention exceptions mapped for medical record preservation.",
                LastAssessmentDate = now.AddDays(-5),
                AssessorName = "Dr. Rohan Wickramasinghe (Clinical Director)",
                ComplianceNotice = "Notice: Features support PDPA compliance controls. A full institutional legal evaluation is advised before production rollout."
            },
            new()
            {
                Key = "comp-slmc-02",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                StandardName = "Sri Lanka Medical Council (SLMC) Clinical Consent & Ethics Standard",
                Category = "ClinicalInformedConsent",
                Status = "FullyImplemented",
                RequirementsSummary = "Informed consent prior to invasive interventions; explanation in comprehensible language; disclosure of material risks, complications, and alternatives; mandatory registered witness.",
                ImplementedSafeguards = "Pre-configured procedural risk disclosures, alternative treatment documentation, bilingual language support tags, registered clinician witness capture.",
                JurisdictionNotes = "Established under Medical Ordinance No. 26 of 1927. Non-compliance constitutes professional misconduct under SLMC disciplinary guidelines.",
                LastAssessmentDate = now.AddDays(-12),
                AssessorName = "Clinical Audit Committee",
                ComplianceNotice = "Standardized consent forms must be reviewed periodically against emerging SLMC and Ministry of Health clinical circulars."
            },
            new()
            {
                Key = "comp-eta-03",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                StandardName = "Sri Lanka Electronic Transactions Act No. 19 of 2006",
                Category = "DigitalSignatures",
                Status = "AuditReady",
                RequirementsSummary = "Legal recognition of electronic signatures, electronic record retention validity, non-repudiation, and tamper-evident audit trails.",
                ImplementedSafeguards = "Base64 digital signature stroke vector capture, client IP address stamping, device user-agent recording, UTC timestamp integrity, immutable append-only audit trail.",
                JurisdictionNotes = "Admissible as electronic evidence in Sri Lankan courts under Section 9 of Act No. 19 of 2006.",
                LastAssessmentDate = now.AddDays(-20),
                AssessorName = "IT Systems Compliance Officer",
                ComplianceNotice = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
            },
            new()
            {
                Key = "comp-ret-04",
                TenantId = "tenant-dentflow",
                BranchId = "b-central",
                StandardName = "Health Records Statutory Retention Schedules (Sri Lanka & Commonwealth)",
                Category = "RecordRetention",
                Status = "FullyImplemented",
                RequirementsSummary = "Retention of adult dental records for minimum 10 years; retention of minor records until patient attains age of majority (18) + 7 years prescription period (age 25 minimum).",
                ImplementedSafeguards = "Automated statutory retention date calculation based on patient age at consent; permanent legal hold override capabilities; tamper-evident archival status tracking.",
                JurisdictionNotes = "Aligned with Sri Lankan Prescription Ordinance and Ministry of Health Hospital Records Guidelines.",
                LastAssessmentDate = now.AddDays(-8),
                AssessorName = "Records Management Specialist",
                ComplianceNotice = "Conduct an institutional legal review of retention policies prior to permanent record disposal."
            }
        };

        await _db.ClinicalSafetyComplianceRecords.AddRangeAsync(complianceRecords, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<ConsentFormTemplateDto>> GetConsentTemplatesAsync(string? category = null, bool activeOnly = true, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var query = _db.ConsentFormTemplates.Where(t => !t.IsDeleted);

        if (activeOnly)
        {
            query = query.Where(t => t.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
        {
            query = query.Where(t => t.Category == category);
        }

        var templates = await query.OrderBy(t => t.Category).ThenBy(t => t.Title).ToListAsync(ct);

        return templates.Select(t => new ConsentFormTemplateDto
        {
            Id = t.Key,
            Category = t.Category,
            Title = t.Title,
            FormCode = t.FormCode,
            Version = t.Version,
            Language = t.Language,
            Summary = t.Summary,
            ContentHtml = t.ContentHtml,
            RiskDisclosures = t.RiskDisclosures,
            AlternativeTreatments = t.AlternativeTreatments,
            StatutoryNotice = t.StatutoryNotice,
            RequiresGuardianForMinors = t.RequiresGuardianForMinors,
            DefaultRetentionYears = t.DefaultRetentionYears,
            IsMandatory = t.IsMandatory,
            IsActive = t.IsActive,
            EffectiveDate = t.EffectiveDate.ToString("yyyy-MM-dd"),
            CreatedBy = t.CreatedBy
        }).ToList();
    }

    public async Task<ConsentFormTemplateDto?> GetConsentTemplateByIdAsync(string id, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var t = await _db.ConsentFormTemplates
            .FirstOrDefaultAsync(x => !x.IsDeleted && (x.Key == id || x.FormCode == id), ct);

        if (t == null) return null;

        return new ConsentFormTemplateDto
        {
            Id = t.Key,
            Category = t.Category,
            Title = t.Title,
            FormCode = t.FormCode,
            Version = t.Version,
            Language = t.Language,
            Summary = t.Summary,
            ContentHtml = t.ContentHtml,
            RiskDisclosures = t.RiskDisclosures,
            AlternativeTreatments = t.AlternativeTreatments,
            StatutoryNotice = t.StatutoryNotice,
            RequiresGuardianForMinors = t.RequiresGuardianForMinors,
            DefaultRetentionYears = t.DefaultRetentionYears,
            IsMandatory = t.IsMandatory,
            IsActive = t.IsActive,
            EffectiveDate = t.EffectiveDate.ToString("yyyy-MM-dd"),
            CreatedBy = t.CreatedBy
        };
    }

    public async Task<ConsentFormTemplateDto> SaveConsentTemplateAsync(SaveConsentTemplateRequest req, string operatorName, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        ConsentFormTemplate? entity = null;
        if (!string.IsNullOrWhiteSpace(req.Id))
        {
            entity = await _db.ConsentFormTemplates.FirstOrDefaultAsync(x => !x.IsDeleted && x.Key == req.Id, ct);
        }

        if (entity == null)
        {
            entity = new ConsentFormTemplate
            {
                Key = $"tmpl-consent-{Guid.NewGuid().ToString()[..8]}",
                Category = req.Category,
                Title = req.Title,
                FormCode = string.IsNullOrWhiteSpace(req.FormCode) ? $"CF-{req.Category.ToUpper()[..4]}-{Random.Shared.Next(10, 99)}" : req.FormCode,
                Version = req.Version,
                Language = req.Language,
                Summary = req.Summary,
                ContentHtml = req.ContentHtml,
                RiskDisclosures = req.RiskDisclosures,
                AlternativeTreatments = req.AlternativeTreatments,
                StatutoryNotice = req.StatutoryNotice,
                RequiresGuardianForMinors = req.RequiresGuardianForMinors,
                DefaultRetentionYears = req.DefaultRetentionYears > 0 ? req.DefaultRetentionYears : 10,
                IsMandatory = req.IsMandatory,
                IsActive = req.IsActive,
                CreatedBy = operatorName,
                EffectiveDate = DateTime.UtcNow
            };
            _db.ConsentFormTemplates.Add(entity);
            LogAudit("system", operatorName, "ClinicalAdmin", "CreateConsentTemplate", "ConsentFormTemplate", entity.Key, $"Created consent template {entity.FormCode} ({entity.Title})");
        }
        else
        {
            entity.Category = req.Category;
            entity.Title = req.Title;
            entity.Version = req.Version;
            entity.Language = req.Language;
            entity.Summary = req.Summary;
            entity.ContentHtml = req.ContentHtml;
            entity.RiskDisclosures = req.RiskDisclosures;
            entity.AlternativeTreatments = req.AlternativeTreatments;
            entity.StatutoryNotice = req.StatutoryNotice;
            entity.RequiresGuardianForMinors = req.RequiresGuardianForMinors;
            entity.DefaultRetentionYears = req.DefaultRetentionYears > 0 ? req.DefaultRetentionYears : entity.DefaultRetentionYears;
            entity.IsMandatory = req.IsMandatory;
            entity.IsActive = req.IsActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            LogAudit("system", operatorName, "ClinicalAdmin", "UpdateConsentTemplate", "ConsentFormTemplate", entity.Key, $"Updated consent template {entity.FormCode} to {entity.Version}");
        }

        await _db.SaveChangesAsync(ct);
        return await GetConsentTemplateByIdAsync(entity.Key, ct) ?? throw new InvalidOperationException("Template save failed");
    }

    public async Task<List<PatientConsentRecordDto>> GetPatientConsentsAsync(string? patientId = null, string? category = null, string? status = null, string? branchId = null, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var query = _db.PatientConsentRecords.Where(r => !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(patientId))
        {
            query = query.Where(r => r.PatientId == patientId);
        }

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
        {
            query = query.Where(r => r.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(r => r.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(branchId) && branchId != "All")
        {
            query = query.Where(r => r.BranchId == branchId);
        }

        var records = await query.OrderByDescending(r => r.GrantedDateTime).ToListAsync(ct);

        return records.Select(MapToPatientConsentRecordDto).ToList();
    }

    public async Task<PatientConsentRecordDto?> GetConsentByIdAsync(string id, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var record = await _db.PatientConsentRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.Key == id, ct);

        if (record == null) return null;

        // Log audit for consent viewing (privacy compliance)
        _db.ConsentAuditEntries.Add(new ConsentAuditEntry
        {
            Key = $"cae-{Guid.NewGuid().ToString()[..8]}",
            ConsentRecordId = record.Key,
            PatientId = record.PatientId,
            Action = "Viewed",
            ActorName = "Authenticated User",
            ActorRole = "Clinician",
            Timestamp = DateTime.UtcNow,
            Details = $"Consent record viewed for patient {record.PatientName}"
        });
        await _db.SaveChangesAsync(ct);

        return MapToPatientConsentRecordDto(record);
    }

    public async Task<PatientConsentRecordDto> CreateConsentRecordAsync(CreateConsentRecordRequest req, string operatorName, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var now = DateTime.UtcNow;

        // Determine template details
        var template = await _db.ConsentFormTemplates
            .FirstOrDefaultAsync(t => !t.IsDeleted && (t.Key == req.TemplateId || t.Category == req.Category), ct);

        var version = template?.Version ?? "v1.0";
        var formCode = template?.FormCode ?? "CF-GEN-01";
        var title = string.IsNullOrWhiteSpace(req.Title) ? (template?.Title ?? $"{req.Category} Informed Consent") : req.Title;

        // Calculate statutory document retention period:
        // Sri Lanka & Commonwealth standard:
        // Adults: minimum 10 years from procedure/consent date.
        // Minors (< 18 yrs): Must be preserved until patient reaches age of majority (18) + 7 years statutory limitation = age 25 minimum retention date.
        DateTime retentionUntil;
        if (req.RetentionYearsOverride > 0)
        {
            retentionUntil = now.AddYears(req.RetentionYearsOverride);
        }
        else if (req.IsMinor || req.PatientAgeAtConsent < 18)
        {
            int yearsToAge25 = Math.Max(10, 25 - req.PatientAgeAtConsent);
            retentionUntil = now.AddYears(yearsToAge25);
        }
        else
        {
            retentionUntil = now.AddYears(10);
        }

        var record = new PatientConsentRecord
        {
            Key = $"csr-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{Random.Shared.Next(100, 999)}",
            TenantId = "tenant-dentflow",
            BranchId = string.IsNullOrWhiteSpace(req.BranchId) ? "b-central" : req.BranchId,
            PatientId = req.PatientId,
            PatientName = req.PatientName,
            TemplateId = template?.Key ?? req.TemplateId,
            FormVersion = version,
            Category = req.Category,
            Title = title,
            SpecificProcedureName = req.SpecificProcedureName,
            ToothOrSite = req.ToothOrSite,
            Scope = req.Scope,
            Status = "Granted",
            GrantedDateTime = now,
            RetentionUntilDateTime = retentionUntil,
            RetentionStatus = "ActiveRetention",
            LegalHold = false,
            IsMinor = req.IsMinor,
            PatientAgeAtConsent = req.PatientAgeAtConsent,
            SignerType = req.SignerType,
            SignerName = string.IsNullOrWhiteSpace(req.SignerName) ? req.PatientName : req.SignerName,
            GuardianName = req.GuardianName,
            GuardianRelationship = req.GuardianRelationship,
            GuardianIdNumber = req.GuardianIdNumber,
            GuardianPhone = req.GuardianPhone,
            SignatureType = req.SignatureType,
            SignatureData = req.SignatureData,
            SignerIpAddress = req.SignerIpAddress ?? "127.0.0.1",
            SignerDeviceInfo = req.SignerDeviceInfo ?? "DentalOS Clinical Terminal",
            ConfirmedUnderstanding = req.ConfirmedUnderstanding,
            CopyProvidedToPatient = req.CopyProvidedToPatient,
            WitnessStaffName = string.IsNullOrWhiteSpace(req.WitnessStaffName) ? operatorName : req.WitnessStaffName,
            WitnessStaffRole = req.WitnessStaffRole,
            WitnessStaffLicense = req.WitnessStaffLicense,
            ClinicalNotes = req.ClinicalNotes,
            JurisdictionLegalNotice = "Sri Lanka Personal Data Protection Act No. 9 of 2022 & Sri Lanka Medical Council (SLMC) Clinical Practice Guidelines.",
            ComplianceDisclaimer = "Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
        };

        _db.PatientConsentRecords.Add(record);

        // Record Audit Entry
        _db.ConsentAuditEntries.Add(new ConsentAuditEntry
        {
            Key = $"cae-{Guid.NewGuid().ToString()[..8]}",
            ConsentRecordId = record.Key,
            PatientId = record.PatientId,
            Action = "Signed",
            ActorName = operatorName,
            ActorRole = "Clinician",
            Timestamp = now,
            IpAddress = req.SignerIpAddress,
            Details = $"Informed consent recorded for {record.Category}: {record.Title} (Signer: {record.SignerName}, Minor: {record.IsMinor}). Retention locked until {retentionUntil:yyyy-MM-dd}."
        });

        LogAudit("system", operatorName, "Clinician", "CreateConsentRecord", "PatientConsentRecord", record.Key, $"Granted consent {record.Key} for {record.PatientName} ({record.Category})", record.BranchId);

        await _db.SaveChangesAsync(ct);
        return MapToPatientConsentRecordDto(record);
    }

    public async Task<PatientConsentRecordDto?> WithdrawConsentRecordAsync(string id, WithdrawConsentRequest req, string operatorName, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var record = await _db.PatientConsentRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.Key == id, ct);

        if (record == null) return null;

        var now = DateTime.UtcNow;
        record.Status = "Withdrawn";
        record.WithdrawalDateTime = now;
        record.WithdrawalReason = req.WithdrawalReason;
        record.WithdrawnBy = string.IsNullOrWhiteSpace(req.WithdrawnBy) ? record.SignerName : req.WithdrawnBy;
        record.WithdrawalAcknowledgedByStaff = string.IsNullOrWhiteSpace(req.AcknowledgedByStaff) ? operatorName : req.AcknowledgedByStaff;
        record.WithdrawalClinicalImpactNotes = req.ClinicalImpactNotes;
        record.UpdateDateTime = now;

        // Record Audit Entry
        _db.ConsentAuditEntries.Add(new ConsentAuditEntry
        {
            Key = $"cae-{Guid.NewGuid().ToString()[..8]}",
            ConsentRecordId = record.Key,
            PatientId = record.PatientId,
            Action = "Withdrawn",
            ActorName = operatorName,
            ActorRole = "Clinician",
            Timestamp = now,
            Details = $"Consent {record.Key} revoked by {record.WithdrawnBy}. Reason: {req.WithdrawalReason}. Staff Acknowledgment: {record.WithdrawalAcknowledgedByStaff}."
        });

        LogAudit("system", operatorName, "Clinician", "WithdrawConsent", "PatientConsentRecord", record.Key, $"Withdrew consent {record.Key} for patient {record.PatientName}", record.BranchId);

        await _db.SaveChangesAsync(ct);
        return MapToPatientConsentRecordDto(record);
    }

    public async Task<PatientConsentRecordDto?> ToggleLegalHoldAsync(string id, LegalHoldRequest req, string operatorName, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var record = await _db.PatientConsentRecords
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.Key == id, ct);

        if (record == null) return null;

        var now = DateTime.UtcNow;
        record.LegalHold = req.Enable;
        record.LegalHoldReason = req.Enable ? req.Reason : null;
        record.RetentionStatus = req.Enable ? "LegalHold" : "ActiveRetention";
        record.UpdateDateTime = now;

        _db.ConsentAuditEntries.Add(new ConsentAuditEntry
        {
            Key = $"cae-{Guid.NewGuid().ToString()[..8]}",
            ConsentRecordId = record.Key,
            PatientId = record.PatientId,
            Action = req.Enable ? "LegalHoldApplied" : "LegalHoldReleased",
            ActorName = operatorName,
            ActorRole = "Compliance Officer",
            Timestamp = now,
            Details = req.Enable
                ? $"Legal hold applied. Statutory destruction barred. Reason: {req.Reason}"
                : "Legal hold removed. Standard statutory retention schedule restored."
        });

        await _db.SaveChangesAsync(ct);
        return MapToPatientConsentRecordDto(record);
    }

    public async Task<List<ConsentAuditEntryDto>> GetConsentAuditHistoryAsync(string? consentRecordId = null, string? patientId = null, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var query = _db.ConsentAuditEntries.Where(a => !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(consentRecordId))
        {
            query = query.Where(a => a.ConsentRecordId == consentRecordId);
        }

        if (!string.IsNullOrWhiteSpace(patientId))
        {
            query = query.Where(a => a.PatientId == patientId);
        }

        var entries = await query.OrderByDescending(a => a.Timestamp).Take(100).ToListAsync(ct);

        return entries.Select(a => new ConsentAuditEntryDto
        {
            Id = a.Key,
            ConsentRecordId = a.ConsentRecordId,
            PatientId = a.PatientId,
            Action = a.Action,
            ActorName = a.ActorName,
            ActorRole = a.ActorRole,
            Timestamp = a.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
            IpAddress = a.IpAddress,
            Details = a.Details
        }).ToList();
    }

    public async Task<ConsentComplianceOverviewDto> GetConsentComplianceOverviewAsync(string? branchId = null, CancellationToken ct = default)
    {
        await EnsureConsentsSeededAsync(ct);

        var recordsQuery = _db.PatientConsentRecords.Where(r => !r.IsDeleted);
        if (!string.IsNullOrWhiteSpace(branchId) && branchId != "All")
        {
            recordsQuery = recordsQuery.Where(r => r.BranchId == branchId);
        }

        var allRecords = await recordsQuery.ToListAsync(ct);
        var templates = await _db.ConsentFormTemplates.Where(t => !t.IsDeleted).ToListAsync(ct);

        var breakdown = allRecords
            .GroupBy(r => r.Category)
            .ToDictionary(g => g.Key, g => g.Count());

        var standards = new List<ComplianceStandardItemDto>
        {
            new()
            {
                StandardCode = "LK-PDPA-2022",
                Title = "Sri Lanka Personal Data Protection Act No. 9 of 2022",
                Jurisdiction = "Sri Lanka",
                Authority = "Data Protection Authority of Sri Lanka",
                Status = "Operational",
                RequirementsSummary = "Lawful processing of sensitive medical health data, explicit informed consent, patient rights (access, rectification, withdrawal), and 256-bit encryption safeguards.",
                ImplementedSafeguards = new List<string>
                {
                    "Granular category-by-category consent options (8 distinct types)",
                    "Direct withdrawal workflow with clinical acknowledgment",
                    "Redaction of Protected Health Information (PHI) across external communications",
                    "Patient access dossier and electronic copy provisioning"
                },
                LegalCitation = "Sections 5, 6, 7, 12 and Part II of Act No. 9 of 2022"
            },
            new()
            {
                StandardCode = "LK-SLMC-ETHICS",
                Title = "Sri Lanka Medical Council (SLMC) Clinical Practice Guidelines",
                Jurisdiction = "Sri Lanka",
                Authority = "Sri Lanka Medical Council",
                Status = "FullyImplemented",
                RequirementsSummary = "Informed consent prior to invasive dental treatment; patient autonomy; disclosure of material complications, nerve injury risks, and alternative procedures; registered witness.",
                ImplementedSafeguards = new List<string>
                {
                    "Standardized surgical risk briefings & nerve paresthesia disclosures",
                    "Alternative treatment documentation on all procedural templates",
                    "Mandatory clinical witness capture with clinician registration number",
                    "Bilingual language tags for Sinhala, Tamil, and English communication"
                },
                LegalCitation = "Medical Ordinance No. 26 of 1927 and SLMC Code of Professional Conduct"
            },
            new()
            {
                StandardCode = "LK-ETA-2006",
                Title = "Sri Lanka Electronic Transactions Act No. 19 of 2006",
                Jurisdiction = "Sri Lanka",
                Authority = "Ministry of Technology / ICTA",
                Status = "Operational",
                RequirementsSummary = "Legal recognition of digital signatures, electronic consent forms, cryptographic non-repudiation, and tamper-evident electronic record retention.",
                ImplementedSafeguards = new List<string>
                {
                    "Base64 HTML5 canvas signature stroke capture",
                    "Client IP address and device user-agent audit stamping",
                    "Immutable append-only consent audit trail",
                    "Cryptographic document verification tokens"
                },
                LegalCitation = "Sections 7, 8, 9 of Electronic Transactions Act No. 19 of 2006"
            },
            new()
            {
                StandardCode = "LK-RETENTION-SCHED",
                Title = "Statutory Healthcare Records Retention Matrix",
                Jurisdiction = "Sri Lanka & Commonwealth Standards",
                Authority = "Ministry of Health Sri Lanka / Medical Records Guidelines",
                Status = "FullyImplemented",
                RequirementsSummary = "Retention of adult dental records for minimum 10 years; retention of pediatric minor records until age of majority (18) + 7 years prescription period = age 25 minimum.",
                ImplementedSafeguards = new List<string>
                {
                    "Automated statutory retention date calculation based on patient age",
                    "Minor guardianship verification (National ID / Passport validation)",
                    "Legal hold preservation mechanism preventing premature archival",
                    "Retention status lifecycle monitoring (Active, Archival, LegalHold)"
                },
                LegalCitation = "Prescription Ordinance (Cap. 68) & Ministry of Health Clinical Records Directive"
            }
        };

        var retentionSchedules = new List<RetentionScheduleItemDto>
        {
            new()
            {
                RecordType = "Adult Dental Clinical Records",
                TargetCohort = "Adult Patients (Age >= 18)",
                MinimumYears = 10,
                RuleDescription = "Preserved for 10 years from the date of latest clinical intervention or consent execution.",
                LegalBasis = "Sri Lanka Medical Council & Commonwealth General Practice Standard",
                ActiveRecordsCount = allRecords.Count(r => !r.IsMinor && !r.LegalHold),
                LegalHoldCount = allRecords.Count(r => !r.IsMinor && r.LegalHold)
            },
            new()
            {
                RecordType = "Pediatric & Minor Dental Records",
                TargetCohort = "Minors (< 18 at consent)",
                MinimumYears = 25,
                RuleDescription = "Mandatory retention until patient reaches age 25 (Age of Majority [18] + 7 years statutory limitation period).",
                LegalBasis = "Sri Lanka Age of Majority Ordinance & Prescription Ordinance",
                ActiveRecordsCount = allRecords.Count(r => r.IsMinor && !r.LegalHold),
                LegalHoldCount = allRecords.Count(r => r.IsMinor && r.LegalHold)
            },
            new()
            {
                RecordType = "Invasive Surgical & Implant Consents",
                TargetCohort = "All Oral Surgery Interventions",
                MinimumYears = 15,
                RuleDescription = "Recommended 15-year preservation for surgical implants, grafts, and complex maxillofacial procedures.",
                LegalBasis = "International Dental Implant Registry & SLMC Clinical Governance",
                ActiveRecordsCount = allRecords.Count(r => r.Category == "SpecificProcedures" && !r.LegalHold),
                LegalHoldCount = allRecords.Count(r => r.Category == "SpecificProcedures" && r.LegalHold)
            }
        };

        return new ConsentComplianceOverviewDto
        {
            TotalConsentRecords = allRecords.Count,
            ActiveGrantedConsents = allRecords.Count(r => r.Status == "Granted"),
            WithdrawnConsents = allRecords.Count(r => r.Status == "Withdrawn"),
            MinorGuardianConsents = allRecords.Count(r => r.IsMinor || r.SignerType == "Guardian"),
            UnderLegalHold = allRecords.Count(r => r.LegalHold),
            TemplatesCount = templates.Count,
            CategoryBreakdown = breakdown,
            Standards = standards,
            RetentionSchedules = retentionSchedules,
            MandatoryDisclaimer = "Notice: Automated consent management workflows reflect jurisdiction-specific privacy (Sri Lanka PDPA No. 9 of 2022) and clinical safety protocols. Do not claim legal compliance merely because these features exist. Conduct a proper compliance assessment before production deployment."
        };
    }

    private static PatientConsentRecordDto MapToPatientConsentRecordDto(PatientConsentRecord r)
    {
        return new PatientConsentRecordDto
        {
            Id = r.Key,
            TenantId = r.TenantId,
            BranchId = r.BranchId,
            PatientId = r.PatientId,
            PatientName = r.PatientName,
            TemplateId = r.TemplateId,
            FormVersion = r.FormVersion,
            Category = r.Category,
            Title = r.Title,
            SpecificProcedureName = r.SpecificProcedureName,
            ToothOrSite = r.ToothOrSite,
            Scope = r.Scope,
            Status = r.Status,
            GrantedDateTime = r.GrantedDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
            ExpiryDateTime = r.ExpiryDateTime?.ToString("yyyy-MM-dd"),
            RetentionUntilDateTime = r.RetentionUntilDateTime.ToString("yyyy-MM-dd"),
            RetentionStatus = r.RetentionStatus,
            LegalHold = r.LegalHold,
            LegalHoldReason = r.LegalHoldReason,
            IsMinor = r.IsMinor,
            PatientAgeAtConsent = r.PatientAgeAtConsent,
            SignerType = r.SignerType,
            SignerName = r.SignerName,
            GuardianName = r.GuardianName,
            GuardianRelationship = r.GuardianRelationship,
            GuardianIdNumber = r.GuardianIdNumber,
            GuardianPhone = r.GuardianPhone,
            SignatureData = r.SignatureData,
            SignatureType = r.SignatureType,
            SignerIpAddress = r.SignerIpAddress,
            SignerDeviceInfo = r.SignerDeviceInfo,
            ConfirmedUnderstanding = r.ConfirmedUnderstanding,
            CopyProvidedToPatient = r.CopyProvidedToPatient,
            WitnessStaffName = r.WitnessStaffName,
            WitnessStaffRole = r.WitnessStaffRole,
            WitnessStaffLicense = r.WitnessStaffLicense,
            ClinicalNotes = r.ClinicalNotes,
            WithdrawalDateTime = r.WithdrawalDateTime?.ToString("yyyy-MM-dd HH:mm:ss"),
            WithdrawalReason = r.WithdrawalReason,
            WithdrawnBy = r.WithdrawnBy,
            WithdrawalAcknowledgedByStaff = r.WithdrawalAcknowledgedByStaff,
            WithdrawalClinicalImpactNotes = r.WithdrawalClinicalImpactNotes,
            JurisdictionLegalNotice = r.JurisdictionLegalNotice,
            ComplianceDisclaimer = r.ComplianceDisclaimer
        };
    }

    #endregion
}
