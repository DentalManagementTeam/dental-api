using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DMS.Tests;

public class TreatmentPlanLifecycleTests
{
    [Fact]
    public async Task CreateTreatmentPlanAsync_ShouldCalculateFinancialsCorrectly()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var planDto = new TreatmentPlanDto
        {
            PatientId = "p-101",
            PatientName = "Priyanthi Gunasekara",
            DentistId = "d-1",
            DentistName = "Dr. Rohan Wickramasinghe",
            Title = "Full Restorative Treatment Plan",
            Status = "Proposed",
            Items = new List<TreatmentPlanItemDto>
            {
                new TreatmentPlanItemDto
                {
                    ToothNumber = 16,
                    ProcedureCode = "D2391",
                    ProcedureName = "Resin-based composite - one surface, posterior",
                    UnitPrice = 6500,
                    Quantity = 1,
                    Discount = 500,
                    Tax = 0,
                    InsuranceEstimate = 4000
                },
                new TreatmentPlanItemDto
                {
                    ToothNumber = 46,
                    ProcedureCode = "D3330",
                    ProcedureName = "Endodontic therapy, molar tooth",
                    UnitPrice = 25000,
                    Quantity = 1,
                    Discount = 1000,
                    Tax = 0,
                    InsuranceEstimate = 18000
                }
            }
        };

        // Act
        var created = await service.CreateTreatmentPlanAsync(planDto, "Dr. Rohan");

        // Assert
        Assert.NotNull(created);
        Assert.StartsWith("TX-2026-", created.PlanNumber);
        Assert.Equal(31500, created.Subtotal); // 6500 + 25000
        Assert.Equal(1500, created.TotalDiscount); // 500 + 1000
        Assert.Equal(30000, created.TotalCost); // 31500 - 1500
        Assert.Equal(22000, created.TotalInsurance); // 4000 + 18000
        Assert.Equal(8000, created.TotalPatientDue); // 30000 - 22000

        var dbPlan = await db.TreatmentPlans.FirstOrDefaultAsync(t => t.Key == created.Id);
        Assert.NotNull(dbPlan);
        Assert.Equal("Proposed", dbPlan.Status);
    }

    [Fact]
    public async Task ApproveTreatmentPlanAsync_ShouldTransitionStatusToApproved()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var plan = new TreatmentPlan
        {
            Key = "tx-approve-test",
            PlanNumber = "TX-2026-0012",
            PatientId = "p-101",
            DentistId = "d-1",
            Title = "Periodontal Maintenance",
            Status = "Proposed",
            ItemsJson = "[]"
        };
        db.TreatmentPlans.Add(plan);
        await db.SaveChangesAsync();

        var approveReq = new ApproveTreatmentPlanRequestDto
        {
            Signature = "Priyanthi Gunasekara",
            ConsentNotes = "Patient agreed to 4-stage scaling and root planing regimen"
        };

        // Act
        var approved = await service.ApproveTreatmentPlanAsync(plan.Key, approveReq, "Dr. Rohan");

        // Assert
        Assert.NotNull(approved);
        Assert.Equal("Approved", approved.Status);

        var dbPlan = await db.TreatmentPlans.FirstOrDefaultAsync(t => t.Key == plan.Key);
        Assert.NotNull(dbPlan);
        Assert.Equal("Approved", dbPlan.Status);
    }
}
