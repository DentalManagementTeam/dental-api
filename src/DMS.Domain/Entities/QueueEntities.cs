using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Waiting-room ticket for one check-in. Appointment status and the clinical note stay separate.
/// </summary>
[Table("QueueTickets")]
public class QueueTicket : BaseEntity
{
    [MaxLength(64)]
    public string Key { get; set; } = Guid.NewGuid().ToString("N");

    [MaxLength(64)]
    public string BranchId { get; set; } = string.Empty;

    [MaxLength(64)]
    public string CheckInKey { get; set; } = string.Empty;

    [MaxLength(64)]
    public string? AppointmentKey { get; set; }

    [MaxLength(64)]
    public string PatientId { get; set; } = string.Empty;

    [MaxLength(16)]
    public string QueueNumber { get; set; } = string.Empty;

    [MaxLength(10)]
    public string QueueDate { get; set; } = string.Empty;

    [MaxLength(8)]
    public string Prefix { get; set; } = "A";

    [MaxLength(32)]
    public string Priority { get; set; } = "Scheduled appointment";

    [MaxLength(32)]
    public string Status { get; set; } = "Waiting";

    [MaxLength(80)]
    public string VisitType { get; set; } = string.Empty;

    [MaxLength(8)]
    public string? AppointmentTime { get; set; }

    public DateTime ArrivalTimeUtc { get; set; }
    public DateTime QueueEntryTimeUtc { get; set; }
    public DateTime? FirstCalledTimeUtc { get; set; }
    public DateTime? ServiceStartTimeUtc { get; set; }
    public DateTime? ServiceEndTimeUtc { get; set; }

    [MaxLength(64)]
    public string? AssignedDentistId { get; set; }

    [MaxLength(64)]
    public string? AssignedChairId { get; set; }

    public int RecallCount { get; set; }
    public int SkipCount { get; set; }

    [MaxLength(32)]
    public string? HoldReturnStatus { get; set; }

    [MaxLength(200)]
    public string? HoldReason { get; set; }

    [MaxLength(200)]
    public string? CancelReason { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
}

[Table("QueueTicketStatusHistory")]
public class QueueTicketStatusHistory : BaseEntity
{
    [MaxLength(64)]
    public string Key { get; set; } = Guid.NewGuid().ToString("N");

    [MaxLength(64)]
    public string TicketKey { get; set; } = string.Empty;

    [MaxLength(32)]
    public string PreviousStatus { get; set; } = string.Empty;

    [MaxLength(32)]
    public string NewStatus { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Reason { get; set; }

    [MaxLength(80)]
    public string ActorName { get; set; } = string.Empty;

    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// One counter per branch, local clinic date, and prefix. Incremented with a row version so two check-ins cannot share a number.
/// </summary>
[Table("QueueNumberSequences")]
public class QueueNumberSequence : BaseEntity
{
    [MaxLength(64)]
    public string Key { get; set; } = Guid.NewGuid().ToString("N");

    [MaxLength(64)]
    public string BranchId { get; set; } = string.Empty;

    [MaxLength(10)]
    public string BusinessDate { get; set; } = string.Empty;

    [MaxLength(8)]
    public string Prefix { get; set; } = "A";

    public int NextSequenceValue { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
}
