using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DMS.Tests;

public class PatientCrudAndIsolationTests
{
    [Fact]
    public async Task CreatePatientAsync_ShouldPersistNewPatientWithGeneratedNumber()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var patientDto = new PatientDto
        {
            FirstName = "Kavinda",
            LastName = "Jayawardena",
            DateOfBirth = "1992-05-14",
            Gender = "Male",
            Phone = "+94 77 123 4567",
            Email = "kavinda@example.com",
            Address = "No 45, Galle Road, Colombo 03",
            PreferredBranchId = "branch-colombo",
            MedicalAlerts = new List<string> { "Penicillin allergy", "Mild Asthma" }
        };

        // Act
        var created = await service.CreatePatientAsync(patientDto, "Dr. Rohan");

        // Assert
        Assert.NotNull(created);
        Assert.False(string.IsNullOrWhiteSpace(created.Id));
        Assert.Equal("Kavinda", created.FirstName);
        Assert.Equal("Jayawardena", created.LastName);
        Assert.Equal("branch-colombo", created.PreferredBranchId);

        // Verify direct DB persistence using Key
        var dbPatient = await db.Patients.FirstOrDefaultAsync(p => p.Key == created.Id);
        Assert.NotNull(dbPatient);
        Assert.Equal("kavinda@example.com", dbPatient.Email);
        Assert.False(dbPatient.IsDeleted);
    }

    [Fact]
    public async Task UpdatePatientAsync_ShouldModifyDetailsAndRecordAudit()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var patient = new Patient
        {
            Key = "p-update-test",
            FirstName = "Priyanthi",
            LastName = "Gunasekara",
            DateOfBirth = "1988-11-20",
            Gender = "Female",
            Phone = "+94 71 890 2345",
            Email = "priyanthi@example.com",
            Address = "Kandy Road, Kiribathgoda",
            PreferredBranchId = "branch-colombo",
            Status = "Active"
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();

        var updateDto = new PatientDto
        {
            Id = patient.Key,
            FirstName = "Priyanthi",
            LastName = "Gunasekara",
            DateOfBirth = "1988-11-20",
            Gender = "Female",
            Phone = "+94 71 999 8888", // Updated phone
            Email = "priyanthi.g@newdomain.lk",
            Address = "New Address, Colombo 07",
            PreferredBranchId = "branch-colombo",
            Status = "Active"
        };

        // Act
        var updated = await service.UpdatePatientAsync(patient.Key, updateDto, "Admin User");

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("+94 71 999 8888", updated.Phone);
        Assert.Equal("priyanthi.g@newdomain.lk", updated.Email);

        // Verify audit log created with PATIENT_UPDATED
        var audit = await db.AuditLogs.FirstOrDefaultAsync(a => a.EntityType == "Patient" && a.EntityId == patient.Key);
        Assert.NotNull(audit);
        Assert.Equal("PATIENT_UPDATED", audit.Action);
    }

    [Fact]
    public async Task DeletePatientAsync_ShouldSoftDeletePatient()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var patient = new Patient
        {
            Key = "p-delete-test",
            FirstName = "Nuwan",
            LastName = "Bandara",
            Phone = "+94 77 412 8901",
            Email = "nuwan@example.com",
            PreferredBranchId = "branch-kandy",
            Status = "Active"
        };
        db.Patients.Add(patient);
        await db.SaveChangesAsync();

        // Act
        var result = await service.DeletePatientAsync(patient.Key, "Admin User");

        // Assert
        Assert.True(result);
        var dbPatient = await db.Patients.FirstOrDefaultAsync(p => p.Key == patient.Key);
        Assert.Null(dbPatient); // Patient removed from active set

        // Verify audit log recorded deletion
        var audit = await db.AuditLogs.FirstOrDefaultAsync(a => a.EntityType == "Patient" && a.EntityId == patient.Key && a.Action == "PATIENT_DELETED");
        Assert.NotNull(audit);

        // Should not appear in standard list query
        var list = await service.GetPatientsAsync(null, null);
        Assert.DoesNotContain(list, p => p.Id == patient.Key);
    }

    [Fact]
    public async Task MultiBranch_ShouldIsolatePatientsByBranchId()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        db.Patients.AddRange(
            new Patient { Key = "p-col-1", FirstName = "Colombo Patient 1", PreferredBranchId = "branch-colombo", Status = "Active" },
            new Patient { Key = "p-col-2", FirstName = "Colombo Patient 2", PreferredBranchId = "branch-colombo", Status = "Active" },
            new Patient { Key = "p-kdy-1", FirstName = "Kandy Patient 1", PreferredBranchId = "branch-kandy", Status = "Active" }
        );
        await db.SaveChangesAsync();

        // Act
        var colomboList = await service.GetPatientsAsync(null, "branch-colombo");
        var kandyList = await service.GetPatientsAsync(null, "branch-kandy");

        // Assert
        Assert.Equal(2, colomboList.Count);
        Assert.All(colomboList, p => Assert.Equal("branch-colombo", p.PreferredBranchId));

        Assert.Single(kandyList);
        Assert.Equal("p-kdy-1", kandyList[0].Id);
    }
}
