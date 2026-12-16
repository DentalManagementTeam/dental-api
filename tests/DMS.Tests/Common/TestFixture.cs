using DMS.Application.Common.Interfaces;
using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using DMS.Infrastructure.Insurance;
using DMS.Infrastructure.Persistence;
using DMS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace DMS.Tests.Common;

public class TestDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = new DateTime(2026, 11, 2, 8, 30, 0, DateTimeKind.Utc);
    public DateOnly Today => DateOnly.FromDateTime(UtcNow);
}

public class TestRealtimeNotifier : IRealtimeNotifier
{
    public List<(string EntityName, string Action, int EntityId)> EntityChangedEvents { get; } = new();
    public List<(int UserId, string Method, object Payload)> UserNotifications { get; } = new();
    public List<(string Role, string Method, object Payload)> RoleNotifications { get; } = new();
    public List<(string Method, object Payload)> Broadcasts { get; } = new();

    public Task EntityChangedAsync(string entityName, string action, int entityId, object? payload, CancellationToken cancellationToken = default)
    {
        EntityChangedEvents.Add((entityName, action, entityId));
        return Task.CompletedTask;
    }

    public Task NotifyUserAsync(int userId, string method, object payload, CancellationToken cancellationToken = default)
    {
        UserNotifications.Add((userId, method, payload));
        return Task.CompletedTask;
    }

    public Task NotifyRoleAsync(string role, string method, object payload, CancellationToken cancellationToken = default)
    {
        RoleNotifications.Add((role, method, payload));
        return Task.CompletedTask;
    }

    public Task BroadcastAsync(string method, object payload, CancellationToken cancellationToken = default)
    {
        Broadcasts.Add((method, payload));
        return Task.CompletedTask;
    }
}

public class TestInsurancePayerAdapter : IInsurancePayerAdapter
{
    public string AdapterType => "Test";

    public Task<EligibilityVerificationResult> VerifyEligibilityAsync(PatientInsurancePolicy policy, InsuranceProvider provider, CancellationToken ct = default)
    {
        return Task.FromResult(new EligibilityVerificationResult
        {
            IsEligible = true,
            Status = "Verified",
            Message = "Patient coverage confirmed with 80% primary restorative benefit",
            DeductibleMet = 5000m,
            RemainingAnnualBenefit = 120000m,
            ReferenceNumber = "TEST-ELIG-REF-001",
            VerifiedAt = DateTime.UtcNow
        });
    }

    public Task<ClaimSubmissionResult> SubmitClaimAsync(DentalClaim claim, InsuranceProvider provider, InsurancePlan plan, CancellationToken ct = default)
    {
        return Task.FromResult(new ClaimSubmissionResult
        {
            IsSuccess = true,
            Status = "Submitted",
            TrackingTraceId = "TRACE-TEST-9999",
            PayerClaimControlNumber = "CLM-TEST-9999",
            Message = "Claim accepted for automated adjudication",
            SubmittedAt = DateTime.UtcNow,
            SubmissionMode = "JSON_REST"
        });
    }

    public Task<PreauthSubmissionResult> SubmitPreauthorizationAsync(PreauthorizationRequest preauth, InsuranceProvider provider, InsurancePlan plan, CancellationToken ct = default)
    {
        return Task.FromResult(new PreauthSubmissionResult
        {
            IsSuccess = true,
            Status = "Approved",
            TrackingTraceId = "TRACE-PA-TEST-8888",
            PayerAuthCode = "AUTH-8888",
            Message = "Preauthorization authorized",
            SubmittedAt = DateTime.UtcNow
        });
    }

    public Task<FormattedClaimPayload> GenerateExportPayloadAsync(DentalClaim claim, InsuranceProvider provider, InsurancePlan plan, CancellationToken ct = default)
    {
        return Task.FromResult(new FormattedClaimPayload
        {
            FormatType = "JSON_REST",
            PayloadData = "{\"claim\": true}",
            ContentType = "application/json",
            GeneratedAt = DateTime.UtcNow.ToString("o")
        });
    }
}

public class TestInsurancePayerAdapterFactory : IInsurancePayerAdapterFactory
{
    public IInsurancePayerAdapter GetAdapter(string submissionMode)
    {
        return new TestInsurancePayerAdapter();
    }
}

public static class TestFixture
{
    public static ApplicationDbContext CreateInMemoryDbContext(string? dbName = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName ?? Guid.NewGuid().ToString())
            .Options;

        var db = new ApplicationDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    public static (DentalClinicService Service, ApplicationDbContext Db, TestDateTimeProvider Clock, TestRealtimeNotifier Notifier) CreateDentalClinicService(string? dbName = null)
    {
        var db = CreateInMemoryDbContext(dbName);
        var clock = new TestDateTimeProvider();
        var notifier = new TestRealtimeNotifier();
        var payerFactory = new TestInsurancePayerAdapterFactory();

        var service = new DentalClinicService(db, clock, payerFactory, notifier);
        return (service, db, clock, notifier);
    }
}
