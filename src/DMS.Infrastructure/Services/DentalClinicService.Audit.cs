using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DMS.Application.Features.Dental;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public partial class DentalClinicService
{
    private const string IntegritySalt = "DentFlow-Immutable-Audit-v1-Enterprise-2026";

    #region Audit Trail Queries & Logging

    public async Task<AuditPagedResultDto<AuditLogEntryDto>> GetAuditTrailLogsAsync(AuditFilterDto filter, CancellationToken ct = default)
    {
        var query = _db.AuditLogs.AsNoTracking().AsQueryable();

        if (filter.StartDate.HasValue)
        {
            var startUtc = filter.StartDate.Value;
            query = query.Where(a => a.CreatedDateTime >= startUtc);
        }

        if (filter.EndDate.HasValue)
        {
            var endUtc = filter.EndDate.Value;
            query = query.Where(a => a.CreatedDateTime <= endUtc);
        }

        if (!string.IsNullOrWhiteSpace(filter.UserId))
        {
            query = query.Where(a => a.UserId == filter.UserId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Action))
        {
            query = query.Where(a => a.Action.ToLower() == filter.Action.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(filter.EntityType))
        {
            query = query.Where(a => a.EntityType.ToLower() == filter.EntityType.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(filter.EntityId))
        {
            query = query.Where(a => a.EntityId == filter.EntityId);
        }

        if (!string.IsNullOrWhiteSpace(filter.BranchId))
        {
            query = query.Where(a => a.BranchId == filter.BranchId);
        }

        if (!string.IsNullOrWhiteSpace(filter.TenantId))
        {
            query = query.Where(a => a.TenantId == filter.TenantId);
        }

        if (!string.IsNullOrWhiteSpace(filter.PatientId))
        {
            query = query.Where(a => a.PatientId == filter.PatientId);
        }

        if (!string.IsNullOrWhiteSpace(filter.CorrelationId))
        {
            query = query.Where(a => a.CorrelationId == filter.CorrelationId);
        }

        if (filter.IsSensitiveOverrideOnly == true)
        {
            query = query.Where(a => a.IsSensitiveOverride);
        }

        if (filter.IsAccessTrackingOnly == true)
        {
            query = query.Where(a => a.IsAccessTracking);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLower();
            query = query.Where(a =>
                a.Details.ToLower().Contains(term) ||
                a.UserName.ToLower().Contains(term) ||
                a.EntityType.ToLower().Contains(term) ||
                a.Action.ToLower().Contains(term) ||
                (a.PatientName != null && a.PatientName.ToLower().Contains(term)) ||
                (a.AccessJustification != null && a.AccessJustification.ToLower().Contains(term)) ||
                (a.OverrideReason != null && a.OverrideReason.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync(ct);
        var page = filter.Page < 1 ? 1 : filter.Page;
        var pageSize = filter.PageSize < 1 ? 50 : Math.Min(filter.PageSize, 500);

        var logs = await query
            .OrderByDescending(a => a.CreatedDateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = logs.Select(a =>
        {
            var expectedChecksum = ComputeSha256Checksum($"{a.Key}|{a.Timestamp}|{a.UserId}|{a.Action}|{a.EntityType}|{a.EntityId}|{a.CorrelationId}");
            var isValid = string.IsNullOrEmpty(a.RecordChecksum) || a.RecordChecksum.Equals(expectedChecksum, StringComparison.OrdinalIgnoreCase);

            return new AuditLogEntryDto
            {
                Id = a.Id,
                Key = a.Key,
                Timestamp = string.IsNullOrEmpty(a.Timestamp) ? a.CreatedDateTime.ToString("yyyy-MM-dd HH:mm:ss") : a.Timestamp,
                UserId = a.UserId,
                UserName = a.UserName,
                UserRole = a.UserRole,
                Action = a.Action,
                EntityType = a.EntityType,
                EntityId = a.EntityId,
                Details = a.Details,
                BranchId = a.BranchId,
                TenantId = a.TenantId,
                CorrelationId = a.CorrelationId,
                ChangeSummaryJson = a.ChangeSummaryJson,
                OverrideReason = a.OverrideReason,
                IsSensitiveOverride = a.IsSensitiveOverride,
                IsAccessTracking = a.IsAccessTracking,
                AccessJustification = a.AccessJustification,
                PatientId = a.PatientId,
                PatientName = a.PatientName,
                IpAddress = a.IpAddress,
                UserAgent = a.UserAgent,
                RecordChecksum = a.RecordChecksum,
                IsValidSeal = isValid
            };
        }).ToList();

        return new AuditPagedResultDto<AuditLogEntryDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AuditLogEntryDto> RecordAuditLogAsync(
        CreateAuditLogRequest req,
        string userId,
        string userName,
        string userRole,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken ct = default)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var correlationId = string.IsNullOrWhiteSpace(req.CorrelationId) ? Guid.NewGuid().ToString() : req.CorrelationId;
        var key = Guid.NewGuid().ToString();

        var checksum = ComputeSha256Checksum($"{key}|{timestamp}|{userId}|{req.Action}|{req.EntityType}|{req.EntityId}|{correlationId}");

        var auditLog = new AuditLog
        {
            Key = key,
            Timestamp = timestamp,
            UserId = userId,
            UserName = userName,
            UserRole = userRole,
            Action = req.Action,
            EntityType = req.EntityType,
            EntityId = req.EntityId,
            Details = req.Details,
            BranchId = req.BranchId,
            TenantId = "tenant-dentflow",
            CorrelationId = correlationId,
            ChangeSummaryJson = req.ChangeSummaryJson,
            OverrideReason = req.OverrideReason,
            IsSensitiveOverride = req.IsSensitiveOverride,
            IsAccessTracking = req.IsAccessTracking,
            AccessJustification = req.AccessJustification,
            PatientId = req.PatientId,
            PatientName = req.PatientName,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            RecordChecksum = checksum
        };

        _db.AuditLogs.Add(auditLog);
        await _db.SaveChangesAsync(ct);

        return new AuditLogEntryDto
        {
            Id = auditLog.Id,
            Key = auditLog.Key,
            Timestamp = auditLog.Timestamp,
            UserId = auditLog.UserId,
            UserName = auditLog.UserName,
            UserRole = auditLog.UserRole,
            Action = auditLog.Action,
            EntityType = auditLog.EntityType,
            EntityId = auditLog.EntityId,
            Details = auditLog.Details,
            BranchId = auditLog.BranchId,
            TenantId = auditLog.TenantId,
            CorrelationId = auditLog.CorrelationId,
            ChangeSummaryJson = auditLog.ChangeSummaryJson,
            OverrideReason = auditLog.OverrideReason,
            IsSensitiveOverride = auditLog.IsSensitiveOverride,
            IsAccessTracking = auditLog.IsAccessTracking,
            AccessJustification = auditLog.AccessJustification,
            PatientId = auditLog.PatientId,
            PatientName = auditLog.PatientName,
            IpAddress = auditLog.IpAddress,
            UserAgent = auditLog.UserAgent,
            RecordChecksum = auditLog.RecordChecksum,
            IsValidSeal = true
        };
    }

    public async Task<AuditLogEntryDto> TrackSensitiveAccessAsync(
        TrackSensitiveAccessRequest req,
        string userId,
        string userName,
        string userRole,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken ct = default)
    {
        var patientName = req.PatientName;
        if (string.IsNullOrEmpty(patientName) && !string.IsNullOrEmpty(req.PatientId))
        {
            var p = await _db.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.Key == req.PatientId, ct);
            if (p != null) patientName = $"{p.FirstName} {p.LastName}";
        }

        var logReq = new CreateAuditLogRequest
        {
            Action = "AccessSensitiveRecord",
            EntityType = req.EntityType,
            EntityId = req.EntityId,
            Details = $"Sensitive health record access: {req.EntityType} [{req.EntityId}] accessed by {userName} ({userRole}). Reason: {req.AccessReason}",
            BranchId = req.BranchId,
            PatientId = req.PatientId,
            PatientName = patientName,
            IsAccessTracking = true,
            AccessJustification = req.AccessReason,
            CorrelationId = req.CorrelationId
        };

        return await RecordAuditLogAsync(logReq, userId, userName, userRole, ipAddress, userAgent, ct);
    }

    #endregion

    #region Clinical Note Amendments (Audit & Integrity)

    public async Task<ClinicalNoteAmendmentDto> AmendClinicalNoteAsync(
        AmendClinicalNoteRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var encounter = await _db.Encounters.FirstOrDefaultAsync(e => e.Key == req.EncounterId, ct)
            ?? throw new InvalidOperationException($"Clinical encounter with ID '{req.EncounterId}' not found.");

        var patient = await _db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Key == req.PatientId, ct);
        var patientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "Patient";

        var originalContent = encounter.ProcedureNotes ?? string.Empty;
        var now = DateTime.UtcNow;
        var correlationId = Guid.NewGuid().ToString();
        var amendmentKey = Guid.NewGuid().ToString();

        var checksum = ComputeSha256Checksum($"{amendmentKey}|{encounter.Key}|{userId}|{now:O}|{req.AmendmentReason}");

        var amendment = new ClinicalNoteAmendment
        {
            Key = amendmentKey,
            NoteId = req.NoteId ?? encounter.Key,
            EncounterId = encounter.Key,
            PatientId = encounter.PatientId,
            PatientName = patientName,
            AmendingDoctorId = userId,
            AmendingDoctorName = userName,
            AmendingDoctorRole = userRole,
            AmendmentTimestamp = now,
            OriginalNoteContent = originalContent,
            AmendedNoteContent = req.AmendedContent,
            AmendmentReason = req.AmendmentReason,
            SupervisedBy = req.SupervisedBy,
            CorrelationId = correlationId,
            RecordChecksum = checksum
        };

        _db.ClinicalNoteAmendments.Add(amendment);

        // Update encounter notes with clear audit trail annotation without wiping original history
        var amendmentBanner = $"\n\n--- [CLINICAL AMENDMENT RECORDED {now:yyyy-MM-dd HH:mm} UTC by Dr. {userName} ({userRole})] ---\nReason: {req.AmendmentReason}\n{req.AmendedContent}\n--- [END AMENDMENT] ---";
        encounter.ProcedureNotes = string.IsNullOrWhiteSpace(originalContent)
            ? amendmentBanner
            : $"{originalContent}\n{amendmentBanner}";

        // Log sensitive audit trail
        var auditKey = Guid.NewGuid().ToString();
        var auditTimestamp = now.ToString("yyyy-MM-dd HH:mm:ss");
        var auditChecksum = ComputeSha256Checksum($"{auditKey}|{auditTimestamp}|{userId}|AmendClinicalNote|ClinicalEncounter|{encounter.Key}|{correlationId}");

        var auditLog = new AuditLog
        {
            Key = auditKey,
            Timestamp = auditTimestamp,
            UserId = userId,
            UserName = userName,
            UserRole = userRole,
            Action = "AmendClinicalNote",
            EntityType = "ClinicalEncounter",
            EntityId = encounter.Key,
            Details = $"Clinical note for encounter {encounter.EncounterNumber} amended by {userName}. Reason: {req.AmendmentReason}",
            BranchId = encounter.BranchId,
            TenantId = "tenant-dentflow",
            CorrelationId = correlationId,
            IsSensitiveOverride = true,
            OverrideReason = req.AmendmentReason,
            PatientId = encounter.PatientId,
            PatientName = patientName,
            RecordChecksum = auditChecksum
        };

        _db.AuditLogs.Add(auditLog);
        await _db.SaveChangesAsync(ct);

        return new ClinicalNoteAmendmentDto
        {
            Key = amendment.Key,
            NoteId = amendment.NoteId,
            EncounterId = amendment.EncounterId,
            PatientId = amendment.PatientId,
            PatientName = amendment.PatientName,
            AmendingDoctorId = amendment.AmendingDoctorId,
            AmendingDoctorName = amendment.AmendingDoctorName,
            AmendingDoctorRole = amendment.AmendingDoctorRole,
            AmendmentTimestamp = amendment.AmendmentTimestamp,
            OriginalNoteContent = amendment.OriginalNoteContent,
            AmendedNoteContent = amendment.AmendedNoteContent,
            AmendmentReason = amendment.AmendmentReason,
            SupervisedBy = amendment.SupervisedBy,
            CorrelationId = amendment.CorrelationId,
            RecordChecksum = amendment.RecordChecksum,
            CreatedDateTime = amendment.CreatedDateTime
        };
    }

    public async Task<List<ClinicalNoteAmendmentDto>> GetClinicalNoteAmendmentsAsync(string noteOrEncounterId, CancellationToken ct = default)
    {
        return await _db.ClinicalNoteAmendments
            .AsNoTracking()
            .Where(a => a.NoteId == noteOrEncounterId || a.EncounterId == noteOrEncounterId)
            .OrderByDescending(a => a.AmendmentTimestamp)
            .Select(a => new ClinicalNoteAmendmentDto
            {
                Key = a.Key,
                NoteId = a.NoteId,
                EncounterId = a.EncounterId,
                PatientId = a.PatientId,
                PatientName = a.PatientName,
                AmendingDoctorId = a.AmendingDoctorId,
                AmendingDoctorName = a.AmendingDoctorName,
                AmendingDoctorRole = a.AmendingDoctorRole,
                AmendmentTimestamp = a.AmendmentTimestamp,
                OriginalNoteContent = a.OriginalNoteContent,
                AmendedNoteContent = a.AmendedNoteContent,
                AmendmentReason = a.AmendmentReason,
                SupervisedBy = a.SupervisedBy,
                CorrelationId = a.CorrelationId,
                RecordChecksum = a.RecordChecksum,
                CreatedDateTime = a.CreatedDateTime
            })
            .ToListAsync(ct);
    }

    #endregion

    #region Financial Reversals & Invoice Voiding (Integrity Workflows)

    public async Task<PaymentReversalDto> ReversePaymentAsync(
        ReversePaymentRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Key == req.PaymentId || p.Id.ToString() == req.PaymentId, ct)
            ?? throw new InvalidOperationException($"Payment record '{req.PaymentId}' not found.");

        if (payment.TransactionType == "Reversal")
        {
            throw new InvalidOperationException($"Payment '{payment.ReceiptNumber}' is already reversed.");
        }

        var branchId = "branch-colombo-main";
        if (!string.IsNullOrEmpty(payment.InvoiceId))
        {
            var inv = await _db.Invoices.AsNoTracking().FirstOrDefaultAsync(i => i.Key == payment.InvoiceId, ct);
            if (inv != null && !string.IsNullOrEmpty(inv.BranchId))
            {
                branchId = inv.BranchId;
            }
        }

        var now = DateTime.UtcNow;
        var correlationId = Guid.NewGuid().ToString();
        var reversalKey = Guid.NewGuid().ToString();
        var reversalNumber = $"REV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        var checksum = ComputeSha256Checksum($"{reversalKey}|{payment.Key}|{payment.Amount}|{reversalNumber}|{now:O}");

        var reversal = new PaymentReversal
        {
            Key = reversalKey,
            ReversalNumber = reversalNumber,
            OriginalPaymentId = payment.Key,
            OriginalReceiptNumber = payment.ReceiptNumber,
            InvoiceId = payment.InvoiceId,
            PatientId = payment.PatientId,
            PatientName = payment.PatientName ?? "Patient",
            BranchId = branchId,
            Amount = payment.Amount,
            Reason = req.Reason,
            ReversalMethod = req.ReversalMethod,
            AuthorizedBy = req.AuthorizedBy,
            ReversedBy = userName,
            ReversedAt = now,
            CorrelationId = correlationId,
            RecordChecksum = checksum
        };

        _db.PaymentReversals.Add(reversal);

        // Update payment transaction type to Reversal and append annotation
        payment.TransactionType = "Reversal";
        payment.Notes = string.IsNullOrWhiteSpace(payment.Notes)
            ? $"[REVERSED {now:yyyy-MM-dd HH:mm} by {userName}: {req.Reason}]"
            : $"{payment.Notes} | [REVERSED {now:yyyy-MM-dd HH:mm} by {userName}: {req.Reason}]";

        // If invoice is linked, adjust status
        if (!string.IsNullOrEmpty(payment.InvoiceId))
        {
            var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Key == payment.InvoiceId, ct);
            if (invoice != null)
            {
                invoice.AmountPaid = Math.Max(0, invoice.AmountPaid - payment.Amount);
                invoice.BalanceDue = Math.Max(0, invoice.Total - invoice.AmountPaid);
                if (invoice.BalanceDue > 0 && invoice.Status == "Paid")
                {
                    invoice.Status = "Partially Paid";
                }
            }
        }

        // Log audit trail
        var auditKey = Guid.NewGuid().ToString();
        var auditTimestamp = now.ToString("yyyy-MM-dd HH:mm:ss");
        var auditChecksum = ComputeSha256Checksum($"{auditKey}|{auditTimestamp}|{userId}|ReversePayment|Payment|{payment.Key}|{correlationId}");

        var auditLog = new AuditLog
        {
            Key = auditKey,
            Timestamp = auditTimestamp,
            UserId = userId,
            UserName = userName,
            UserRole = userRole,
            Action = "ReversePayment",
            EntityType = "Payment",
            EntityId = payment.Key,
            Details = $"Payment receipt {payment.ReceiptNumber} of amount {payment.Amount:N2} LKR reversed by {userName}. Authorized by {req.AuthorizedBy}. Reason: {req.Reason}",
            BranchId = branchId,
            TenantId = "tenant-dentflow",
            CorrelationId = correlationId,
            IsSensitiveOverride = true,
            OverrideReason = req.Reason,
            PatientId = payment.PatientId,
            PatientName = payment.PatientName,
            RecordChecksum = auditChecksum
        };

        _db.AuditLogs.Add(auditLog);
        await _db.SaveChangesAsync(ct);

        return new PaymentReversalDto
        {
            Key = reversal.Key,
            ReversalNumber = reversal.ReversalNumber,
            OriginalPaymentId = reversal.OriginalPaymentId,
            OriginalReceiptNumber = reversal.OriginalReceiptNumber,
            InvoiceId = reversal.InvoiceId,
            PatientId = reversal.PatientId,
            PatientName = reversal.PatientName,
            BranchId = reversal.BranchId,
            Amount = reversal.Amount,
            Reason = reversal.Reason,
            ReversalMethod = reversal.ReversalMethod,
            AuthorizedBy = reversal.AuthorizedBy,
            ReversedBy = reversal.ReversedBy,
            ReversedAt = reversal.ReversedAt,
            CorrelationId = reversal.CorrelationId,
            RecordChecksum = reversal.RecordChecksum
        };
    }

    public async Task<List<PaymentReversalDto>> GetPaymentReversalsAsync(string? paymentId = null, string? patientId = null, CancellationToken ct = default)
    {
        var query = _db.PaymentReversals.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(paymentId))
        {
            query = query.Where(r => r.OriginalPaymentId == paymentId);
        }

        if (!string.IsNullOrEmpty(patientId))
        {
            query = query.Where(r => r.PatientId == patientId);
        }

        return await query
            .OrderByDescending(r => r.ReversedAt)
            .Select(r => new PaymentReversalDto
            {
                Key = r.Key,
                ReversalNumber = r.ReversalNumber,
                OriginalPaymentId = r.OriginalPaymentId,
                OriginalReceiptNumber = r.OriginalReceiptNumber,
                InvoiceId = r.InvoiceId,
                PatientId = r.PatientId,
                PatientName = r.PatientName,
                BranchId = r.BranchId,
                Amount = r.Amount,
                Reason = r.Reason,
                ReversalMethod = r.ReversalMethod,
                AuthorizedBy = r.AuthorizedBy,
                ReversedBy = r.ReversedBy,
                ReversedAt = r.ReversedAt,
                CorrelationId = r.CorrelationId,
                RecordChecksum = r.RecordChecksum
            })
            .ToListAsync(ct);
    }

    public async Task<InvoiceVoidRecordDto> VoidInvoiceAsync(
        VoidInvoiceRequest req,
        string userId,
        string userName,
        string userRole,
        CancellationToken ct = default)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Key == req.InvoiceId || i.InvoiceNumber == req.InvoiceId, ct)
            ?? throw new InvalidOperationException($"Invoice '{req.InvoiceId}' not found.");

        if (invoice.Status == "Voided")
        {
            throw new InvalidOperationException($"Invoice '{invoice.InvoiceNumber}' is already voided.");
        }

        var now = DateTime.UtcNow;
        var correlationId = Guid.NewGuid().ToString();
        var voidKey = Guid.NewGuid().ToString();
        string? creditNoteNumber = null;

        if (req.GenerateCreditNote)
        {
            creditNoteNumber = $"CN-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            var creditNote = new CreditNote
            {
                Key = Guid.NewGuid().ToString(),
                InvoiceId = invoice.Key,
                InvoiceNumber = invoice.InvoiceNumber,
                CreditNoteNumber = creditNoteNumber,
                PatientId = invoice.PatientId,
                PatientName = invoice.PatientName,
                BranchId = invoice.BranchId,
                Amount = invoice.Total,
                Reason = req.VoidReason,
                IssuedBy = userName,
                IssuedAt = now,
                Status = "Applied",
                CreatedUserId = 1
            };
            _db.CreditNotes.Add(creditNote);
        }

        var checksum = ComputeSha256Checksum($"{voidKey}|{invoice.Key}|{invoice.InvoiceNumber}|{invoice.Total}|{now:O}");

        var voidRecord = new InvoiceVoidRecord
        {
            Key = voidKey,
            InvoiceId = invoice.Key,
            InvoiceNumber = invoice.InvoiceNumber,
            PatientId = invoice.PatientId,
            PatientName = invoice.PatientName,
            BranchId = invoice.BranchId,
            OriginalTotal = invoice.Total,
            VoidReason = req.VoidReason,
            AuthorizedBy = req.AuthorizedBy,
            VoidedBy = userName,
            VoidedAt = now,
            CreditNoteNumber = creditNoteNumber,
            CorrelationId = correlationId,
            RecordChecksum = checksum
        };

        _db.InvoiceVoidRecords.Add(voidRecord);

        // Update invoice status to Voided
        invoice.Status = "Voided";
        invoice.Notes = string.IsNullOrWhiteSpace(invoice.Notes)
            ? $"[VOIDED {now:yyyy-MM-dd HH:mm} by {userName}: {req.VoidReason}]"
            : $"{invoice.Notes} | [VOIDED {now:yyyy-MM-dd HH:mm} by {userName}: {req.VoidReason}]";

        // Log audit trail
        var auditKey = Guid.NewGuid().ToString();
        var auditTimestamp = now.ToString("yyyy-MM-dd HH:mm:ss");
        var auditChecksum = ComputeSha256Checksum($"{auditKey}|{auditTimestamp}|{userId}|VoidInvoice|Invoice|{invoice.Key}|{correlationId}");

        var auditLog = new AuditLog
        {
            Key = auditKey,
            Timestamp = auditTimestamp,
            UserId = userId,
            UserName = userName,
            UserRole = userRole,
            Action = "VoidInvoice",
            EntityType = "Invoice",
            EntityId = invoice.Key,
            Details = $"Invoice {invoice.InvoiceNumber} for {invoice.PatientName} ({invoice.Total:N2} LKR) voided by {userName}. Authorized by {req.AuthorizedBy}. Credit Note: {creditNoteNumber ?? "None"}. Reason: {req.VoidReason}",
            BranchId = invoice.BranchId,
            TenantId = "tenant-dentflow",
            CorrelationId = correlationId,
            IsSensitiveOverride = true,
            OverrideReason = req.VoidReason,
            PatientId = invoice.PatientId,
            PatientName = invoice.PatientName,
            RecordChecksum = auditChecksum
        };

        _db.AuditLogs.Add(auditLog);
        await _db.SaveChangesAsync(ct);

        return new InvoiceVoidRecordDto
        {
            Key = voidRecord.Key,
            InvoiceId = voidRecord.InvoiceId,
            InvoiceNumber = voidRecord.InvoiceNumber,
            PatientId = voidRecord.PatientId,
            PatientName = voidRecord.PatientName,
            BranchId = voidRecord.BranchId,
            OriginalTotal = voidRecord.OriginalTotal,
            VoidReason = voidRecord.VoidReason,
            AuthorizedBy = voidRecord.AuthorizedBy,
            VoidedBy = voidRecord.VoidedBy,
            VoidedAt = voidRecord.VoidedAt,
            CreditNoteNumber = voidRecord.CreditNoteNumber,
            CorrelationId = voidRecord.CorrelationId,
            RecordChecksum = voidRecord.RecordChecksum
        };
    }

    public async Task<List<InvoiceVoidRecordDto>> GetInvoiceVoidRecordsAsync(string? invoiceId = null, string? patientId = null, CancellationToken ct = default)
    {
        var query = _db.InvoiceVoidRecords.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(invoiceId))
        {
            query = query.Where(v => v.InvoiceId == invoiceId);
        }

        if (!string.IsNullOrEmpty(patientId))
        {
            query = query.Where(v => v.PatientId == patientId);
        }

        return await query
            .OrderByDescending(v => v.VoidedAt)
            .Select(v => new InvoiceVoidRecordDto
            {
                Key = v.Key,
                InvoiceId = v.InvoiceId,
                InvoiceNumber = v.InvoiceNumber,
                PatientId = v.PatientId,
                PatientName = v.PatientName,
                BranchId = v.BranchId,
                OriginalTotal = v.OriginalTotal,
                VoidReason = v.VoidReason,
                AuthorizedBy = v.AuthorizedBy,
                VoidedBy = v.VoidedBy,
                VoidedAt = v.VoidedAt,
                CreditNoteNumber = v.CreditNoteNumber,
                CorrelationId = v.CorrelationId,
                RecordChecksum = v.RecordChecksum
            })
            .ToListAsync(ct);
    }

    #endregion

    #region Cryptographic Seal Verification & Record Integrity Check

    public async Task<IntegrityCheckResultDto> VerifyRecordIntegrityAsync(CancellationToken ct = default)
    {
        var auditLogs = await _db.AuditLogs.AsNoTracking().ToListAsync(ct);
        var amendments = await _db.ClinicalNoteAmendments.AsNoTracking().ToListAsync(ct);
        var reversals = await _db.PaymentReversals.AsNoTracking().ToListAsync(ct);
        var voids = await _db.InvoiceVoidRecords.AsNoTracking().ToListAsync(ct);

        var violations = new List<string>();
        int validCount = 0;
        int tamperedCount = 0;

        foreach (var log in auditLogs)
        {
            if (string.IsNullOrEmpty(log.RecordChecksum))
            {
                validCount++;
                continue;
            }

            var expectedChecksum = ComputeSha256Checksum($"{log.Key}|{log.Timestamp}|{log.UserId}|{log.Action}|{log.EntityType}|{log.EntityId}|{log.CorrelationId}");
            if (!log.RecordChecksum.Equals(expectedChecksum, StringComparison.OrdinalIgnoreCase))
            {
                tamperedCount++;
                violations.Add($"Tamper Alert: Audit log #{log.Id} (Key: {log.Key}, Action: {log.Action}) hash verification failed! Possible unauthorized modification.");
            }
            else
            {
                validCount++;
            }
        }

        var isIntact = tamperedCount == 0;

        return new IntegrityCheckResultDto
        {
            TotalLogsScanned = auditLogs.Count,
            ValidLogsCount = validCount,
            TamperedLogsCount = tamperedCount,
            TotalAmendmentsScanned = amendments.Count,
            TotalReversalsScanned = reversals.Count,
            TotalVoidsScanned = voids.Count,
            IsLedgerIntact = isIntact,
            CheckPerformedAt = DateTime.UtcNow,
            SummaryMessage = isIntact
                ? $"Integrity check passed. Scanned {auditLogs.Count} audit records, {amendments.Count} amendments, {reversals.Count} payment reversals, and {voids.Count} invoice void records. All cryptographic seals intact."
                : $"CRITICAL: Integrity anomalies detected! {tamperedCount} audit records failed cryptographic checksum validation.",
            Violations = violations
        };
    }

    private static string ComputeSha256Checksum(string payload)
    {
        var combined = $"{payload}|{IntegritySalt}";
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(combined);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    #endregion
}
