using DMS.Application.Common.Interfaces;
using DMS.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Persistence.Interceptors;

public class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly ILogger<AuditableEntitySaveChangesInterceptor> _logger;

    public AuditableEntitySaveChangesInterceptor(
        ICurrentUserService currentUser,
        IDateTimeProvider clock,
        ILogger<AuditableEntitySaveChangesInterceptor> logger)
    {
        _currentUser = currentUser;
        _clock = clock;
        _logger = logger;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAuditInformation(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAuditInformation(DbContext? context)
    {
        if (context is null) return;

        var now = _clock.UtcNow;
        var userId = _currentUser.UserId;

        ValidateRecordIntegrityAndImmutability(context);
        LogNewAuditRecords(context);

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.EnsureCreateDefaults();
                    entry.Entity.CreatedDateTime = entry.Entity.CreatedDateTime == default ? now : entry.Entity.CreatedDateTime;
                    entry.Entity.CreatedUserId ??= userId;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdateDateTime = now;
                    entry.Entity.UpdateUserId = userId;
                    entry.Property(e => e.CreatedDateTime).IsModified = false;
                    entry.Property(e => e.CreatedUserId).IsModified = false;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.RecordStatusId = (int)RecordStatus.Deleted;
                    entry.Entity.UpdateDateTime = now;
                    entry.Entity.UpdateUserId = userId;
                    break;
            }
        }
    }

    private void LogNewAuditRecords(DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries<DMS.Domain.Entities.AuditLog>())
        {
            if (entry.State != EntityState.Added) continue;
            var audit = entry.Entity;
            _logger.LogInformation(
                "Audit {AuditAction} on {EntityType} {EntityId} by {AuditUser} ({AuditRole}) correlation {AuditCorrelationId}",
                audit.Action,
                audit.EntityType,
                audit.EntityId,
                audit.UserName,
                audit.UserRole,
                audit.CorrelationId);
        }
    }

    private static void ValidateRecordIntegrityAndImmutability(DbContext context)
    {
        foreach (var entry in context.ChangeTracker.Entries())
        {
            // 1. Audit trail immutability: AuditLog records can NEVER be modified or deleted
            if (entry.Entity is DMS.Domain.Entities.AuditLog && entry.State is EntityState.Modified or EntityState.Deleted)
            {
                throw new InvalidOperationException("Audit trail records are strictly immutable and cannot be updated or deleted under regulatory compliance policies.");
            }

            // 2. Reversal and amendment records are strictly append-only
            if (entry.Entity is DMS.Domain.Entities.ClinicalNoteAmendment or DMS.Domain.Entities.PaymentReversal or DMS.Domain.Entities.InvoiceVoidRecord &&
                entry.State is EntityState.Modified or EntityState.Deleted)
            {
                throw new InvalidOperationException("Amendment, reversal, and void records are strictly immutable and cannot be modified or deleted.");
            }

            // AI Audit records cannot be deleted or have their prompt/output altered
            if (entry.Entity is DMS.Domain.Entities.AiAuditRecord)
            {
                if (entry.State == EntityState.Deleted)
                {
                    throw new InvalidOperationException("AI audit records cannot be deleted.");
                }
                if (entry.State == EntityState.Modified)
                {
                    var promptModified = entry.Property(nameof(DMS.Domain.Entities.AiAuditRecord.PromptSanitized)).IsModified;
                    var outputModified = entry.Property(nameof(DMS.Domain.Entities.AiAuditRecord.AiOutputDraft)).IsModified;
                    if (promptModified || outputModified)
                    {
                        throw new InvalidOperationException("AI prompts and generated drafts are strictly immutable and cannot be altered once logged.");
                    }
                }
            }

            // 3. Sensitive clinical, administrative, and financial records cannot be physically deleted
            if (entry.State == EntityState.Deleted)
            {
                if (entry.Entity is DMS.Domain.Entities.ClinicalEncounter or
                    DMS.Domain.Entities.ClinicalNote or
                    DMS.Domain.Entities.PatientConsentRecord or
                    DMS.Domain.Entities.Invoice or
                    DMS.Domain.Entities.Payment or
                    DMS.Domain.Entities.TreatmentPlan)
                {
                    throw new InvalidOperationException($"Direct physical deletion of '{entry.Entity.GetType().Name}' is strictly prohibited. Use authorized amendment, voiding, or reversal workflows.");
                }
            }
        }
    }
}
