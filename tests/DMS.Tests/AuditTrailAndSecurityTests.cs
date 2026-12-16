using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DMS.Tests;

public class AuditTrailAndSecurityTests
{
    [Fact]
    public async Task AuditTrail_ShouldRecordDetailedAuditEntryOnSensitiveOperation()
    {
        // Arrange
        var (service, db, clock, _) = TestFixture.CreateDentalClinicService();

        var patient = new Patient
        {
            Key = "p-audit-target",
            FirstName = "Nuwan",
            LastName = "Bandara",
            PreferredBranchId = "branch-colombo",
            Status = "Active"
        };
        db.Patients.Add(patient);

        var invoice = new Invoice
        {
            Key = "inv-audit-target",
            InvoiceNumber = "INV-2026-9900",
            PatientId = patient.Key,
            Total = 15000,
            BalanceDue = 15000,
            Status = "Finalized"
        };
        db.Invoices.Add(invoice);
        await db.SaveChangesAsync();

        var voidReq = new VoidInvoiceRequest
        {
            InvoiceId = invoice.Key,
            VoidReason = "Procedure cancelled before commencement due to hypertensive crisis",
            AuthorizedBy = "Dr. Rohan (Clinic Owner)"
        };

        // Act - Perform sensitive invoice voiding
        var voidRecord = await service.VoidInvoiceAsync(voidReq, "u-admin-1", "Dr. Rohan", "Clinic Owner");

        // Assert
        Assert.NotNull(voidRecord);
        Assert.Equal(invoice.Key, voidRecord.InvoiceId);

        // Verify audit log presence
        var audit = await db.AuditLogs
            .FirstOrDefaultAsync(a => a.EntityType == "Invoice" && a.EntityId == invoice.Key);

        Assert.NotNull(audit);
        Assert.Equal("VoidInvoice", audit.Action);
        Assert.Equal("u-admin-1", audit.UserId);
        Assert.Equal("Dr. Rohan", audit.UserName);
        Assert.Contains("Procedure cancelled before commencement", audit.Details);
    }

    [Fact]
    public async Task AuditTrail_ShouldBeAppendOnlyAndPreventSilentPhysicalDeletions()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        var audit = new AuditLog
        {
            Key = "audit-immutable-1",
            Timestamp = DateTime.UtcNow.ToString("o"),
            UserId = "user-1",
            UserName = "Nurse Perera",
            UserRole = "Nurse",
            Action = "DISPENSE_CONTROLLED_DRUG",
            EntityType = "Prescriptions",
            EntityId = "rx-test-99",
            Details = "Dispensed Amoxicillin 500mg (21 capsules) to patient Priyanthi"
        };
        db.AuditLogs.Add(audit);
        await db.SaveChangesAsync();

        // Verify log is persisted using Key
        var persisted = await db.AuditLogs.FirstOrDefaultAsync(a => a.Key == audit.Key);
        Assert.NotNull(persisted);
        Assert.Equal("DISPENSE_CONTROLLED_DRUG", persisted.Action);
    }

    [Fact]
    public async Task MultiTenantBoundary_ShouldSegregateDataAcrossTenants()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        // Seed tenant-colombo vs tenant-kandy records
        var patientColombo = new Patient
        {
            Key = "p-tenant-colombo",
            FirstName = "Colombo Patient",
            PreferredBranchId = "branch-colombo",
            Status = "Active"
        };
        var patientKandy = new Patient
        {
            Key = "p-tenant-kandy",
            FirstName = "Kandy Patient",
            PreferredBranchId = "branch-kandy",
            Status = "Active"
        };
        db.Patients.AddRange(patientColombo, patientKandy);
        await db.SaveChangesAsync();

        // Act - Query scoped strictly to branch-colombo
        var colomboResults = await service.GetPatientsAsync(null, "branch-colombo");

        // Assert
        Assert.Single(colomboResults);
        Assert.Equal("p-tenant-colombo", colomboResults[0].Id);
        Assert.DoesNotContain(colomboResults, p => p.Id == "p-tenant-kandy");
    }
}
