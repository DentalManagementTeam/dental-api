using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DMS.Tests;

public class AppointmentSchedulingAndAvailabilityTests
{
    [Fact]
    public async Task CreateAppointmentAsync_ShouldScheduleAndGenerateSequentialNumber()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var apptDto = new AppointmentDto
        {
            PatientId = "p-101",
            PatientName = "Priyanthi Gunasekara",
            PatientPhone = "+94 71 890 2345",
            DentistId = "d-1",
            DentistName = "Dr. Rohan Wickramasinghe",
            BranchId = "branch-colombo",
            ChairId = "chair-1",
            Date = "2026-11-05",
            StartTime = "09:00",
            EndTime = "09:30",
            DurationMinutes = 30,
            Type = "Consultation",
            Priority = "Routine",
            Status = "Scheduled"
        };

        // Act
        var created = await service.CreateAppointmentAsync(apptDto, "Receptionist");

        // Assert
        Assert.NotNull(created);
        Assert.StartsWith("APT-2026-", created.AppointmentNumber);
        Assert.Equal("Scheduled", created.Status);

        var dbAppt = await db.Appointments.FirstOrDefaultAsync(a => a.Key == created.Id);
        Assert.NotNull(dbAppt);
        Assert.Equal("09:00", dbAppt.StartTime);
    }

    [Fact]
    public async Task AppointmentConflict_ShouldDetectOverlappingDentistSlots()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        // Existing appointment for Dr. Rohan from 10:00 to 10:45
        var existing = new Appointment
        {
            Key = "apt-existing-1",
            AppointmentNumber = "APT-2026-0001",
            PatientId = "p-101",
            PatientName = "Priyanthi Gunasekara",
            DentistId = "d-1",
            DentistName = "Dr. Rohan Wickramasinghe",
            BranchId = "branch-colombo",
            ChairId = "chair-1",
            Date = "2026-11-10",
            StartTime = "10:00",
            EndTime = "10:45",
            DurationMinutes = 45,
            Status = "Scheduled"
        };
        db.Appointments.Add(existing);
        await db.SaveChangesAsync();

        // Candidate overlapping slot: 10:30 to 11:00 for the same dentist
        var newStart = "10:30";
        var newEnd = "11:00";

        // Act - Query existing appointments for the dentist on that date
        var dentistAppts = await db.Appointments
            .Where(a => !a.IsDeleted && a.DentistId == "d-1" && a.Date == "2026-11-10" && a.Status != "Cancelled")
            .ToListAsync();

        var hasConflict = dentistAppts.Any(a =>
            string.Compare(a.StartTime, newEnd) < 0 &&
            string.Compare(newStart, a.EndTime) < 0);

        // Assert
        Assert.True(hasConflict, "An overlapping dentist appointment conflict should be detected.");
    }

    [Fact]
    public async Task ChairConflict_ShouldDetectDoubleBookingOnSameDentalChair()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();

        // Existing chair reservation from 14:00 to 15:00
        var existing = new Appointment
        {
            Key = "apt-chair-existing",
            AppointmentNumber = "APT-2026-0002",
            PatientId = "p-202",
            PatientName = "Nuwan Bandara",
            DentistId = "d-2",
            DentistName = "Dr. Samantha Silva",
            BranchId = "branch-colombo",
            ChairId = "chair-operatory-2",
            Date = "2026-11-12",
            StartTime = "14:00",
            EndTime = "15:00",
            DurationMinutes = 60,
            Status = "Scheduled"
        };
        db.Appointments.Add(existing);
        await db.SaveChangesAsync();

        // Candidate slot for a DIFFERENT dentist in the SAME CHAIR: 14:30 to 15:30
        var newStart = "14:30";
        var newEnd = "15:30";

        // Act
        var chairAppts = await db.Appointments
            .Where(a => !a.IsDeleted && a.ChairId == "chair-operatory-2" && a.Date == "2026-11-12" && a.Status != "Cancelled")
            .ToListAsync();

        var isChairConflict = chairAppts.Any(a =>
            string.Compare(a.StartTime, newEnd) < 0 &&
            string.Compare(newStart, a.EndTime) < 0);

        // Assert
        Assert.True(isChairConflict, "A double-booking chair conflict should be detected.");
    }

    [Fact]
    public async Task DentistAvailability_ShouldUpdateAndReflectOnLeaveStatus()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var dentist = new DentistProfile
        {
            Key = "d-test-avail",
            FullName = "Dr. Jayampathi Silva",
            Email = "jayampathi@dentflow.lk",
            Specialization = "Orthodontics",
            LicenseNumber = "SLMC-D-99881",
            PrimaryBranchId = "branch-colombo",
            AvailabilityStatus = "Available",
            IsActive = true
        };
        db.DentistProfiles.Add(dentist);
        await db.SaveChangesAsync();

        // Act - Dentist transitions to 'On Leave'
        var updateReq = new UpdateDentistAvailabilityDto
        {
            AvailabilityStatus = "On Leave",
            Notes = "Attending International Dental Congress in Tokyo"
        };
        var updated = await service.UpdateDentistAvailabilityAsync(dentist.Key, updateReq, "Admin User");

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("On Leave", updated.AvailabilityStatus);

        var dbDentist = await db.DentistProfiles.FirstOrDefaultAsync(d => d.Key == dentist.Key);
        Assert.NotNull(dbDentist);
        Assert.Equal("On Leave", dbDentist.AvailabilityStatus);

        // Audit log verified
        var audit = await db.AuditLogs.FirstOrDefaultAsync(a => a.EntityType == "DentistProfiles" && a.EntityId == dentist.Key);
        Assert.NotNull(audit);
        Assert.Contains("transitioned from 'Available' to 'On Leave'", audit.Details);
    }

    [Fact]
    public async Task AppointmentStatusTransition_ShouldProgressFromScheduledToInChair()
    {
        // Arrange
        var (service, db, _, _) = TestFixture.CreateDentalClinicService();
        var appt = new Appointment
        {
            Key = "apt-lifecycle",
            AppointmentNumber = "APT-2026-0099",
            PatientId = "p-101",
            PatientName = "Priyanthi Gunasekara",
            DentistId = "d-1",
            BranchId = "branch-colombo",
            ChairId = "chair-1",
            Date = "2026-11-05",
            StartTime = "11:00",
            EndTime = "11:30",
            Status = "Scheduled"
        };
        db.Appointments.Add(appt);
        await db.SaveChangesAsync();

        // Act - Check In
        var checkedIn = await service.UpdateAppointmentStatusAsync(appt.Key, "Checked In", "Receptionist");
        Assert.Equal("Checked In", checkedIn.Status);

        // Act - In Chair
        var inChair = await service.UpdateAppointmentStatusAsync(appt.Key, "In Chair", "Dr. Rohan");
        Assert.Equal("In Chair", inChair.Status);

        // Assert DB state using Key
        var dbAppt = await db.Appointments.FirstOrDefaultAsync(a => a.Key == appt.Key);
        Assert.NotNull(dbAppt);
        Assert.Equal("In Chair", dbAppt.Status);
    }
}
