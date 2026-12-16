using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// One arrival. ClaudMD stores this as CheckInsHeader. The incident number of a new
/// case is this row's id after it is saved.
/// </summary>
[Table("CheckInsHeader")]
public class CheckInHeader : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string CheckInNumber { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string? AppointmentKey { get; set; }
    public string? IncidentKey { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string? ChairId { get; set; }
    public string CheckInDate { get; set; } = string.Empty;
    public string CheckInTime { get; set; } = string.Empty;
    public string? CheckOutDate { get; set; }
    public string? CheckOutTime { get; set; }
    public string Status { get; set; } = "Checked In";
    public string VisitType { get; set; } = string.Empty;
    public string Classification { get; set; } = "New";
    public string? ChiefComplaint { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// One course of treatment. IncidentNumber is the id of the check-in that opened it.
/// Later visits point at the same row.
/// </summary>
[Table("Incidents")]
public class Incident : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public int IncidentNumber { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Status { get; set; } = "In Treatment";
}

/// <summary>Records that a later incident was folded into an earlier one.</summary>
[Table("IncidentMerges")]
public class IncidentMerge : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string FromIncidentKey { get; set; } = string.Empty;
    public string ToIncidentKey { get; set; } = string.Empty;
}
