namespace DMS.Application.Features.Dental;

public class QueueDashboardDto
{
    public string BranchId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string? NextRecommendation { get; set; }
    public QueueKpiDto Kpis { get; set; } = new();
    public List<QueueTicketDto> Waiting { get; set; } = new();
    public List<QueueTicketDto> Active { get; set; } = new();
    public List<QueueChairDto> Chairs { get; set; } = new();
    public List<QueueDentistDto> Dentists { get; set; } = new();
    public List<string> VisitTypes { get; set; } = new();
}

public class QueueKpiDto
{
    public int CheckedIn { get; set; }
    public int Waiting { get; set; }
    public int Called { get; set; }
    public int InConsultation { get; set; }
    public int InTreatment { get; set; }
    public int Completed { get; set; }
    public int AverageWaitMinutes { get; set; }
    public int LongestWaitMinutes { get; set; }
    public int AvailableDentists { get; set; }
    public int AvailableChairs { get; set; }
    public int Emergency { get; set; }
    public int NoShow { get; set; }
}

public class QueueTicketDto
{
    public string Id { get; set; } = string.Empty;
    public string QueueNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? AppointmentTime { get; set; }
    public DateTime ArrivalTimeUtc { get; set; }
    public DateTime QueueEntryTimeUtc { get; set; }
    public int WaitingMinutes { get; set; }
    public int? ElapsedServiceMinutes { get; set; }
    public string VisitType { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? DentistId { get; set; }
    public string? DentistName { get; set; }
    public string? ChairId { get; set; }
    public string? ChairName { get; set; }
    public int RecallCount { get; set; }
    public string? Recommendation { get; set; }
}

public class QueueChairDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? OccupantName { get; set; }
    public string? QueueNumber { get; set; }
}

public class QueueDentistDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class QueueActionRequest
{
    public string? Reason { get; set; }
    public string? DentistId { get; set; }
    public string? ChairId { get; set; }
    public string? Priority { get; set; }
}

public interface IQueueService
{
    Task SyncFromCheckInAsync(string checkInKey, string arrivalStatus, string actor, CancellationToken ct = default);
    Task<QueueDashboardDto> GetDashboardAsync(string branchId, string date, string? dentistId, string? status, string? priority, string? visitType, CancellationToken ct = default);
    Task<QueueTicketDto> CallNextAsync(string branchId, string date, string actor, CancellationToken ct = default);
    Task<QueueTicketDto> ActAsync(string ticketKey, string action, QueueActionRequest request, string actor, CancellationToken ct = default);
}
