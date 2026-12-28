using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DMS.Tests;

public class ClinicalEncounterAndChartingTests
{
    [Fact]
    public async Task CreateEncounterAsync_ShouldCreateEncounterWithGeneratedEncounterNumber()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var encounterDto = new ClinicalEncounterDto
        {
            PatientId = "p-101",
            PatientName = "Priyanthi Gunasekara",
            DentistId = "d-1",
            DentistName = "Dr. Rohan Wickramasinghe",
            BranchId = "branch-colombo",
            VisitType = "Comprehensive Oral Evaluation",
            ChiefComplaint = "Severe throbbing pain in lower right quadrant for 3 days",
            ExaminationNotes = "Deep occlusal cavitation on tooth #46 with tenderness to percussion",
            DentistAssessment = "Symptomatic Irreversible Pulpitis #46",
            ProcedureNotes = "Root Canal Treatment recommended; emergency pulpectomy performed",
            PostOpInstructions = "Take analgesics as prescribed, avoid chewing on right side until temporary restoration is replaced",
            MedicalHistoryReviewed = true,
            IsDraft = false,
            Status = "Completed"
        };

        // Act
        var created = await service.CreateEncounterAsync(encounterDto, "Dr. Rohan");

        // Assert
        Assert.NotNull(created);
        Assert.StartsWith("ENC-2026-", created.EncounterNumber);
        Assert.Equal("Completed", created.Status);
        Assert.True(created.MedicalHistoryReviewed);

        var dbEnc = await db.Encounters.FirstOrDefaultAsync(e => e.Key == created.Id);
        Assert.NotNull(dbEnc);
        Assert.Equal("Symptomatic Irreversible Pulpitis #46", dbEnc.DentistAssessment);
    }

    [Fact]
    public async Task UpdateToothFindingAsync_ShouldPersistFdiToothSurfaceCondition()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var patientId = "p-chart-test";
        var toothNumber = 16; // FDI: Upper Right First Molar

        var surfaceFinding = new ToothSurfaceFindingDto
        {
            Surface = "occlusal",
            Condition = "Caries",
            Notes = "Moderate lesion"
        };

        // Act
        var result = await service.UpdateToothFindingAsync(
            patientId: patientId,
            toothNumber: toothNumber,
            surfaceFinding: surfaceFinding,
            generalCondition: "Caries",
            notes: "Active dentinal lesion requiring composite resin restoration",
            operatorName: "Dr. Rohan"
        );

        // Assert
        Assert.NotNull(result);
        Assert.Equal(16, result.ToothNumber);

        var chartInDb = await db.ToothCharts.FirstOrDefaultAsync(t => t.PatientId == patientId && t.ToothNumber == 16);
        Assert.NotNull(chartInDb);
        Assert.Contains("occlusal", chartInDb.FindingsJson);
        Assert.Contains("Caries", chartInDb.FindingsJson);
    }

    [Fact]
    public async Task ClinicalEncounter_ShouldPreserveClinicalNotesIntegrityOnUpdate()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var enc = new ClinicalEncounter
        {
            Key = "enc-integrity-test",
            EncounterNumber = "ENC-2026-0088",
            PatientId = "p-101",
            DentistId = "d-1",
            BranchId = "branch-colombo",
            Date = "2026-11-01",
            Status = "Completed",
            ChiefComplaint = "Routine examination",
            ExaminationNotes = "Original clinical note dictated by clinician",
            DentistAssessment = "Chronic apical periodontitis"
        };
        db.Encounters.Add(enc);
        await db.SaveChangesAsync();

        // Act - Amendment with clinical rationale
        var updateDto = new ClinicalEncounterDto
        {
            Id = enc.Key,
            EncounterNumber = enc.EncounterNumber,
            PatientId = enc.PatientId,
            DentistId = enc.DentistId,
            BranchId = enc.BranchId,
            Date = enc.Date,
            Status = "Completed",
            ChiefComplaint = enc.ChiefComplaint,
            ExaminationNotes = "Original clinical note dictated by clinician [AMENDED: Patient also reported penicillin allergy on 2026-11-02]",
            DentistAssessment = enc.DentistAssessment
        };

        var updated = await service.UpdateEncounterAsync(enc.Key, updateDto, "Dr. Rohan");

        // Assert
        Assert.NotNull(updated);
        Assert.Contains("[AMENDED:", updated.ExaminationNotes);

        // Verification that amendment audit was recorded
        var audits = await db.AuditLogs.Where(a => a.EntityId == enc.Key).ToListAsync();
        Assert.NotEmpty(audits);
    }
}
