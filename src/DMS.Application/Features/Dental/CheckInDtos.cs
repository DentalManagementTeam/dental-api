namespace DMS.Application.Features.Dental;

public class CheckInHeaderDto
{
    public string Id { get; set; } = string.Empty;
    public string CheckInNumber { get; set; } = string.Empty;
    public string? AppointmentId { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string? ChairId { get; set; }
    public string? IncidentId { get; set; }
    public int? IncidentNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CheckInDate { get; set; } = string.Empty;
    public string CheckInTime { get; set; } = string.Empty;
    public string? CheckOutDate { get; set; }
    public string? CheckOutTime { get; set; }
    public string VisitType { get; set; } = string.Empty;
    public string Classification { get; set; } = "New";
    public string? Notes { get; set; }
}

public class IncidentDto
{
    public string Id { get; set; } = string.Empty;
    public int IncidentNumber { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string Status { get; set; } = "In Treatment";
}

public class CheckInArrivalRequest
{
    public string? AppointmentId { get; set; }
    public string? IncidentId { get; set; }
    public bool NewCase { get; set; }
    public string? Notes { get; set; }
    public string? BranchId { get; set; }
    public string? PatientId { get; set; }
    public string? DentistId { get; set; }
    public string? ChairId { get; set; }
    public string? VisitType { get; set; }
}

public class IncidentMergeRequest
{
    public string FromIncidentId { get; set; } = string.Empty;
    public string ToIncidentId { get; set; } = string.Empty;
}

public interface ICheckInService
{
    Task<AppointmentDto> ArriveAsync(string appointmentKey, BoardStatusRequest request, string actor, CancellationToken ct = default);
    Task CloseArrivalAsync(string appointmentKey, string status, CancellationToken ct = default);
    Task<CheckInHeaderDto> WalkInAsync(CheckInArrivalRequest request, string actor, CancellationToken ct = default);
    Task<CheckInHeaderDto> CheckOutAsync(string checkInKey, CancellationToken ct = default);
    Task<List<IncidentDto>> ListIncidentsAsync(string patientId, CancellationToken ct = default);
    Task<IncidentDto> DischargeAsync(string incidentKey, CancellationToken ct = default);
    Task<IncidentDto> MergeAsync(IncidentMergeRequest request, CancellationToken ct = default);
}
