using DMS.Application.Features.Dental;
using DMS.Domain.Common;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class QueueService : IQueueService
{
    private static readonly string[] OpenStatuses =
    {
        "Waiting", "Called", "Arrived at Chair", "In Consultation", "Treatment In Progress", "Temporarily On Hold", "Transferred"
    };

    private static readonly string[] ChairHeldStatuses =
    {
        "Arrived at Chair", "In Consultation", "Treatment In Progress", "Temporarily On Hold"
    };

    private static int _indexesReady;

    private readonly ApplicationDbContext _db;

    public QueueService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task SyncFromCheckInAsync(string checkInKey, string arrivalStatus, string actor, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(checkInKey))
        {
            return;
        }

        var header = await _db.Set<CheckInHeader>().FirstOrDefaultAsync(item => item.Key == checkInKey, ct);
        if (header is null)
        {
            return;
        }

        var ticket = await _db.Set<QueueTicket>().FirstOrDefaultAsync(item => item.CheckInKey == header.Key, ct);
        if (ticket is null)
        {
            if (arrivalStatus is "Cancelled" or "No Show")
            {
                return;
            }

            ticket = await CreateTicketAsync(header, actor, ct);
        }

        var target = arrivalStatus switch
        {
            "No Show" => "No Show",
            "Cancelled" => "Cancelled",
            "Completed" => "Completed",
            "In Chair" when ticket.Status is "Waiting" or "Called" or "Transferred" or "Arrived at Chair" => "In Consultation",
            _ => ticket.Status
        };

        if (target != ticket.Status && ticket.Status != "Completed")
        {
            await MoveAsync(ticket, target, "Updated from the check-in", actor, ct);
        }
    }

    public async Task<QueueDashboardDto> GetDashboardAsync(string branchId, string date, string? dentistId, string? status, string? priority, string? visitType, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(branchId))
        {
            throw new InvalidOperationException("Choose a clinic.");
        }

        date = string.IsNullOrWhiteSpace(date) ? DateTime.Now.ToString("yyyy-MM-dd") : date.Trim();
        await BackfillAsync(branchId, date, ct);

        var tickets = await _db.Set<QueueTicket>()
            .Where(item => item.BranchId == branchId && item.QueueDate == date)
            .ToListAsync(ct);
        var view = await ProjectAsync(tickets, ct);
        var now = DateTime.UtcNow;
        var waitingPool = tickets
            .Where(item => item.Status is "Waiting" or "Transferred")
            .OrderBy(item => Rank(item, now))
            .ThenBy(item => item.SkipCount)
            .ThenBy(item => item.AppointmentTime ?? "99:99")
            .ThenBy(item => item.QueueEntryTimeUtc)
            .ToList();
        var next = waitingPool.FirstOrDefault();

        IEnumerable<QueueTicketDto> waiting = view.Where(item => item.Status is "Waiting" or "Called" or "Transferred");
        IEnumerable<QueueTicketDto> active = view.Where(item => ChairHeldStatuses.Contains(item.Status));
        if (!string.IsNullOrWhiteSpace(dentistId))
        {
            waiting = waiting.Where(item => item.DentistId == dentistId);
            active = active.Where(item => item.DentistId == dentistId);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            waiting = waiting.Where(item => item.Status == status);
            active = active.Where(item => item.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(priority))
        {
            waiting = waiting.Where(item => item.Priority == priority);
            active = active.Where(item => item.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(visitType))
        {
            waiting = waiting.Where(item => item.VisitType == visitType);
            active = active.Where(item => item.VisitType == visitType);
        }

        var waitingList = waiting.OrderBy(item => RankDto(item, now)).ThenBy(item => item.AppointmentTime ?? "99:99").ThenBy(item => item.QueueEntryTimeUtc).ToList();
        if (waitingList.Count > 0 && next is not null && waitingList[0].Id == next.Key)
        {
            waitingList[0].Recommendation = Reason(next, now);
        }

        var calledWaits = tickets.Where(item => item.FirstCalledTimeUtc.HasValue).Select(item => (int)(item.FirstCalledTimeUtc!.Value - item.QueueEntryTimeUtc).TotalMinutes).ToList();
        var stillWaiting = tickets.Where(item => item.Status is "Waiting" or "Called" or "Transferred").Select(item => (int)(now - item.QueueEntryTimeUtc).TotalMinutes).ToList();
        var busyDentists = tickets.Where(item => item.Status is "In Consultation" or "Treatment In Progress").Select(item => item.AssignedDentistId).Where(id => !string.IsNullOrWhiteSpace(id)).ToHashSet();
        var busyChairs = tickets.Where(item => ChairHeldStatuses.Contains(item.Status)).Select(item => item.AssignedChairId).Where(id => !string.IsNullOrWhiteSpace(id)).ToHashSet();
        var dentists = await DentistChoicesAsync(branchId, ct);
        var chairs = await _db.Set<DentalChair>().Where(item => item.BranchId == branchId).ToListAsync(ct);

        return new QueueDashboardDto
        {
            BranchId = branchId,
            Date = date,
            NextRecommendation = next is null ? null : Reason(next, now),
            Kpis = new QueueKpiDto
            {
                CheckedIn = tickets.Count(item => item.Status != "Cancelled"),
                Waiting = tickets.Count(item => item.Status is "Waiting" or "Transferred"),
                Called = tickets.Count(item => item.Status == "Called"),
                InConsultation = tickets.Count(item => item.Status is "In Consultation" or "Arrived at Chair"),
                InTreatment = tickets.Count(item => item.Status == "Treatment In Progress"),
                Completed = tickets.Count(item => item.Status == "Completed"),
                AverageWaitMinutes = calledWaits.Count == 0 ? 0 : (int)calledWaits.Average(),
                LongestWaitMinutes = stillWaiting.Count == 0 ? 0 : stillWaiting.Max(),
                AvailableDentists = dentists.Count(item => !busyDentists.Contains(item.Id)),
                AvailableChairs = chairs.Count(item => item.Status == "Available" && !busyChairs.Contains(item.Key)),
                Emergency = tickets.Count(item => item.Priority == "Emergency" && OpenStatuses.Contains(item.Status)),
                NoShow = tickets.Count(item => item.Status == "No Show")
            },
            Waiting = waitingList,
            Active = active.OrderBy(item => item.DentistName).ToList(),
            Chairs = chairs.Select(chair =>
            {
                var holder = view.FirstOrDefault(item => item.ChairId == chair.Key && ChairHeldStatuses.Contains(item.Status));
                return new QueueChairDto
                {
                    Id = chair.Key,
                    Name = chair.Name,
                    Status = holder is null ? chair.Status : "Occupied",
                    OccupantName = holder?.PatientName,
                    QueueNumber = holder?.QueueNumber
                };
            }).ToList(),
            Dentists = dentists,
            VisitTypes = tickets.Select(item => item.VisitType).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct().OrderBy(item => item).ToList()
        };
    }

    public async Task<QueueTicketDto> CallNextAsync(string branchId, string date, string actor, CancellationToken ct = default)
    {
        date = string.IsNullOrWhiteSpace(date) ? DateTime.Now.ToString("yyyy-MM-dd") : date.Trim();
        await BackfillAsync(branchId, date, ct);
        var now = DateTime.UtcNow;
        var next = await _db.Set<QueueTicket>()
            .Where(item => item.BranchId == branchId && item.QueueDate == date && (item.Status == "Waiting" || item.Status == "Transferred"))
            .ToListAsync(ct);
        var ticket = next
            .OrderBy(item => Rank(item, now))
            .ThenBy(item => item.SkipCount)
            .ThenBy(item => item.AppointmentTime ?? "99:99")
            .ThenBy(item => item.QueueEntryTimeUtc)
            .FirstOrDefault() ?? throw new InvalidOperationException("Nobody is waiting.");
        await MoveAsync(ticket, "Called", Reason(ticket, now), actor, ct);
        return (await ProjectAsync(new List<QueueTicket> { ticket }, ct)).Single();
    }

    public async Task<QueueTicketDto> ActAsync(string ticketKey, string action, QueueActionRequest request, string actor, CancellationToken ct = default)
    {
        var ticket = await _db.Set<QueueTicket>().FirstOrDefaultAsync(item => item.Key == ticketKey, ct)
            ?? throw new InvalidOperationException("Queue ticket not found.");
        if (ticket.Status == "Completed")
        {
            throw new InvalidOperationException("A completed ticket cannot be changed. Open a new check-in if the patient returns.");
        }

        request ??= new QueueActionRequest();
        action = (action ?? string.Empty).Trim().ToLowerInvariant();
        switch (action)
        {
            case "call":
                RequireStatus(ticket, "Waiting", "Transferred");
                await MoveAsync(ticket, "Called", request.Reason, actor, ct);
                break;
            case "recall":
                RequireStatus(ticket, "Called");
                ticket.RecallCount += 1;
                await MoveAsync(ticket, "Called", string.IsNullOrWhiteSpace(request.Reason) ? "Recalled" : request.Reason.Trim(), actor, ct);
                break;
            case "skip":
                RequireStatus(ticket, "Called", "Waiting");
                ticket.SkipCount += 1;
                ticket.QueueEntryTimeUtc = DateTime.UtcNow;
                await MoveAsync(ticket, "Waiting", string.IsNullOrWhiteSpace(request.Reason) ? "Skipped" : request.Reason.Trim(), actor, ct);
                break;
            case "arrive":
                RequireStatus(ticket, "Called");
                await MoveAsync(ticket, "Arrived at Chair", request.Reason, actor, ct);
                break;
            case "start":
                RequireStatus(ticket, "Called", "Arrived at Chair");
                if (ticket.ServiceStartTimeUtc is null)
                {
                    ticket.ServiceStartTimeUtc = DateTime.UtcNow;
                }

                await MoveAsync(ticket, "In Consultation", request.Reason, actor, ct);
                break;
            case "treatment":
                RequireStatus(ticket, "In Consultation");
                await MoveAsync(ticket, "Treatment In Progress", request.Reason, actor, ct);
                break;
            case "hold":
                RequireStatus(ticket, "Arrived at Chair", "In Consultation", "Treatment In Progress");
                if (string.IsNullOrWhiteSpace(request.Reason))
                {
                    throw new InvalidOperationException("A hold needs a reason.");
                }

                ticket.HoldReturnStatus = ticket.Status;
                ticket.HoldReason = request.Reason.Trim();
                await MoveAsync(ticket, "Temporarily On Hold", ticket.HoldReason, actor, ct);
                break;
            case "resume":
                RequireStatus(ticket, "Temporarily On Hold");
                await MoveAsync(ticket, string.IsNullOrWhiteSpace(ticket.HoldReturnStatus) ? "In Consultation" : ticket.HoldReturnStatus, request.Reason ?? "Resumed", actor, ct);
                break;
            case "complete":
                RequireStatus(ticket, "Arrived at Chair", "In Consultation", "Treatment In Progress", "Temporarily On Hold");
                ticket.ServiceEndTimeUtc = DateTime.UtcNow;
                await MoveAsync(ticket, "Completed", request.Reason, actor, ct);
                await ReleaseChairAsync(ticket, ct);
                break;
            case "cancel":
                if (string.IsNullOrWhiteSpace(request.Reason))
                {
                    throw new InvalidOperationException("Cancellation needs a reason.");
                }

                ticket.CancelReason = request.Reason.Trim();
                await MoveAsync(ticket, "Cancelled", ticket.CancelReason, actor, ct);
                await ReleaseChairAsync(ticket, ct);
                break;
            case "noshow":
                RequireStatus(ticket, "Called");
                await MoveAsync(ticket, "No Show", string.IsNullOrWhiteSpace(request.Reason) ? "Did not respond" : request.Reason.Trim(), actor, ct);
                break;
            case "assign":
                await AssignAsync(ticket, request, actor, ct);
                break;
            case "priority":
                await ChangePriorityAsync(ticket, request, actor, ct);
                break;
            default:
                throw new InvalidOperationException("That queue action is not supported.");
        }

        return (await ProjectAsync(new List<QueueTicket> { ticket }, ct)).Single();
    }

    private async Task BackfillAsync(string branchId, string date, CancellationToken ct)
    {
        var headers = await _db.Set<CheckInHeader>()
            .Where(item => item.BranchId == branchId && item.CheckInDate == date && item.Status != "Cancelled")
            .ToListAsync(ct);
        var existing = await _db.Set<QueueTicket>()
            .Where(item => item.BranchId == branchId && item.QueueDate == date)
            .Select(item => item.CheckInKey)
            .ToListAsync(ct);
        foreach (var header in headers.Where(item => !existing.Contains(item.Key)))
        {
            await CreateTicketAsync(header, "Queue", ct);
        }
    }

    private async Task<QueueTicket> CreateTicketAsync(CheckInHeader header, string actor, CancellationToken ct)
    {
        var appointment = string.IsNullOrWhiteSpace(header.AppointmentKey)
            ? null
            : await _db.Appointments.FirstOrDefaultAsync(item => item.Key == header.AppointmentKey, ct);
        var emergency = string.Equals(appointment?.Priority, "Emergency", StringComparison.OrdinalIgnoreCase);
        var walkIn = appointment is null;
        var prefix = emergency ? "E" : walkIn ? "W" : "A";
        var priority = emergency
            ? "Emergency"
            : string.Equals(appointment?.Priority, "Urgent", StringComparison.OrdinalIgnoreCase)
                ? "Clinically urgent"
                : walkIn ? "Standard walk-in" : "Scheduled appointment";
        var ticket = new QueueTicket
        {
            BranchId = header.BranchId,
            CheckInKey = header.Key,
            AppointmentKey = header.AppointmentKey,
            PatientId = header.PatientId,
            QueueDate = header.CheckInDate,
            Prefix = prefix,
            Priority = priority,
            Status = "Waiting",
            VisitType = header.VisitType,
            AppointmentTime = appointment?.StartTime,
            ArrivalTimeUtc = ToUtc(header.CheckInDate, header.CheckInTime),
            QueueEntryTimeUtc = ToUtc(header.CheckInDate, header.CheckInTime),
            AssignedDentistId = header.DentistId,
            AssignedChairId = header.ChairId
        };
        ticket.EnsureCreateDefaults();
        ticket.QueueNumber = await NextNumberAsync(header.BranchId, header.CheckInDate, prefix, ct);
        _db.Set<QueueTicket>().Add(ticket);
        _db.Set<QueueTicketStatusHistory>().Add(History(ticket.Key, "", "Waiting", "Checked in", actor));
        await _db.SaveChangesAsync(ct);
        return ticket;
    }

    private async Task<string> NextNumberAsync(string branchId, string date, string prefix, CancellationToken ct)
    {
        await EnsureIndexesAsync(ct);
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var sequence = await _db.Set<QueueNumberSequence>().FirstOrDefaultAsync(
                item => item.BranchId == branchId && item.BusinessDate == date && item.Prefix == prefix, ct);
            if (sequence is null)
            {
                sequence = new QueueNumberSequence
                {
                    BranchId = branchId,
                    BusinessDate = date,
                    Prefix = prefix,
                    NextSequenceValue = 1
                };
                sequence.EnsureCreateDefaults();
                _db.Set<QueueNumberSequence>().Add(sequence);
            }
            else
            {
                sequence.NextSequenceValue += 1;
            }

            var number = $"{prefix}{sequence.NextSequenceValue:D3}";
            try
            {
                await _db.SaveChangesAsync(ct);
                return number;
            }
            catch (DbUpdateException)
            {
                _db.ChangeTracker.Clear();
            }
        }

        throw new InvalidOperationException("A queue number could not be reserved. Try the check-in again.");
    }

    private async Task MoveAsync(QueueTicket ticket, string next, string? reason, string actor, CancellationToken ct)
    {
        var previous = ticket.Status;
        if (previous == next && next != "Called")
        {
            await _db.SaveChangesAsync(ct);
            return;
        }

        ticket.Status = next;
        if (next == "Called" && ticket.FirstCalledTimeUtc is null)
        {
            ticket.FirstCalledTimeUtc = DateTime.UtcNow;
        }

        _db.Set<QueueTicketStatusHistory>().Add(History(ticket.Key, previous, next, reason, actor));
        await _db.SaveChangesAsync(ct);
    }

    private async Task AssignAsync(QueueTicket ticket, QueueActionRequest request, string actor, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.DentistId) && string.IsNullOrWhiteSpace(request.ChairId))
        {
            throw new InvalidOperationException("Choose a dentist or a chair.");
        }

        if (!string.IsNullOrWhiteSpace(request.DentistId))
        {
            var profile = await _db.Set<DentistProfile>().FirstOrDefaultAsync(item => item.Key == request.DentistId || item.UserId == request.DentistId, ct);
            if (profile is not null && profile.AvailabilityStatus is "On Leave" or "Off-Duty" or "Inactive")
            {
                throw new InvalidOperationException("That dentist is not available.");
            }

            var busy = await _db.Set<QueueTicket>().AnyAsync(
                item => item.Key != ticket.Key && item.AssignedDentistId == request.DentistId && item.QueueDate == ticket.QueueDate && (item.Status == "In Consultation" || item.Status == "Treatment In Progress"), ct);
            if (busy)
            {
                throw new InvalidOperationException("That dentist already has an active chairside session.");
            }

            ticket.AssignedDentistId = request.DentistId;
        }

        if (!string.IsNullOrWhiteSpace(request.ChairId))
        {
            var chair = await _db.Set<DentalChair>().FirstOrDefaultAsync(item => item.Key == request.ChairId, ct)
                ?? throw new InvalidOperationException("Chair not found.");
            if (chair.BranchId != ticket.BranchId)
            {
                throw new InvalidOperationException("That chair belongs to another clinic.");
            }

            if (chair.Status is "Maintenance" or "Sanitizing")
            {
                throw new InvalidOperationException("That chair cannot be assigned while it is " + chair.Status.ToLowerInvariant() + ".");
            }

            var taken = await _db.Set<QueueTicket>().AnyAsync(
                item => item.Key != ticket.Key && item.AssignedChairId == chair.Key && ChairHeldStatuses.Contains(item.Status), ct);
            if (taken)
            {
                throw new InvalidOperationException("That chair is already occupied.");
            }

            ticket.AssignedChairId = chair.Key;
            if (ChairHeldStatuses.Contains(ticket.Status) && chair.Status == "Available")
            {
                chair.Status = "In Use";
            }
        }

        _db.Set<QueueTicketStatusHistory>().Add(History(ticket.Key, ticket.Status, ticket.Status, request.Reason ?? "Assignment updated", actor));
        await _db.SaveChangesAsync(ct);
    }

    private async Task ChangePriorityAsync(QueueTicket ticket, QueueActionRequest request, string actor, CancellationToken ct)
    {
        var allowed = new[] { "Emergency", "Clinically urgent", "Priority assistance", "Scheduled appointment", "Standard walk-in" };
        if (string.IsNullOrWhiteSpace(request.Priority) || !allowed.Contains(request.Priority))
        {
            throw new InvalidOperationException("Choose a priority.");
        }

        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new InvalidOperationException("A priority change needs a reason.");
        }

        ticket.Priority = request.Priority;
        if (request.Priority == "Emergency" && ticket.Prefix != "E")
        {
            ticket.Prefix = "E";
        }

        _db.Set<QueueTicketStatusHistory>().Add(History(ticket.Key, ticket.Status, ticket.Status, request.Reason.Trim(), actor));
        await _db.SaveChangesAsync(ct);
    }

    private async Task ReleaseChairAsync(QueueTicket ticket, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(ticket.AssignedChairId))
        {
            return;
        }

        var stillHeld = await _db.Set<QueueTicket>().AnyAsync(
            item => item.Key != ticket.Key && item.AssignedChairId == ticket.AssignedChairId && ChairHeldStatuses.Contains(item.Status), ct);
        if (stillHeld)
        {
            return;
        }

        var chair = await _db.Set<DentalChair>().FirstOrDefaultAsync(item => item.Key == ticket.AssignedChairId, ct);
        if (chair is not null && chair.Status == "In Use")
        {
            chair.Status = "Available";
            await _db.SaveChangesAsync(ct);
        }
    }

    private async Task<List<QueueTicketDto>> ProjectAsync(List<QueueTicket> tickets, CancellationToken ct)
    {
        var patientIds = tickets.Select(item => item.PatientId).Distinct().ToList();
        var dentistIds = tickets.Select(item => item.AssignedDentistId).Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
        var chairIds = tickets.Select(item => item.AssignedChairId).Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
        var appointmentIds = tickets.Select(item => item.AppointmentKey).Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
        var patients = await _db.Patients.Where(item => patientIds.Contains(item.Key)).ToListAsync(ct);
        var profiles = await _db.Set<DentistProfile>().Where(item => dentistIds.Contains(item.Key) || dentistIds.Contains(item.UserId)).ToListAsync(ct);
        var users = await _db.Set<User>().Where(item => dentistIds.Contains(item.Key)).ToListAsync(ct);
        var chairs = await _db.Set<DentalChair>().Where(item => chairIds.Contains(item.Key)).ToListAsync(ct);
        var appointments = await _db.Appointments.Where(item => appointmentIds.Contains(item.Key)).ToListAsync(ct);
        var now = DateTime.UtcNow;
        return tickets.Select(ticket =>
        {
            var patient = patients.FirstOrDefault(item => item.Key == ticket.PatientId);
            var appointment = appointments.FirstOrDefault(item => item.Key == ticket.AppointmentKey);
            var profile = profiles.FirstOrDefault(item => item.Key == ticket.AssignedDentistId || item.UserId == ticket.AssignedDentistId);
            var user = users.FirstOrDefault(item => item.Key == ticket.AssignedDentistId);
            var chair = chairs.FirstOrDefault(item => item.Key == ticket.AssignedChairId);
            var waiting = ticket.FirstCalledTimeUtc.HasValue
                ? (int)(ticket.FirstCalledTimeUtc.Value - ticket.QueueEntryTimeUtc).TotalMinutes
                : (int)(now - ticket.QueueEntryTimeUtc).TotalMinutes;
            return new QueueTicketDto
            {
                Id = ticket.Key,
                QueueNumber = ticket.QueueNumber,
                PatientName = patient is null ? "Patient" : string.Join(" ", new[] { patient.FirstName, patient.LastName }.Where(part => !string.IsNullOrWhiteSpace(part))),
                AppointmentTime = ticket.AppointmentTime ?? appointment?.StartTime,
                ArrivalTimeUtc = ticket.ArrivalTimeUtc,
                QueueEntryTimeUtc = ticket.QueueEntryTimeUtc,
                WaitingMinutes = Math.Max(0, waiting),
                ElapsedServiceMinutes = ticket.ServiceStartTimeUtc.HasValue ? Math.Max(0, (int)(now - ticket.ServiceStartTimeUtc.Value).TotalMinutes) : null,
                VisitType = ticket.VisitType,
                Priority = ticket.Priority,
                Status = ticket.Status,
                DentistId = ticket.AssignedDentistId,
                DentistName = profile?.FullName ?? user?.Name ?? appointment?.DentistName,
                ChairId = ticket.AssignedChairId,
                ChairName = chair?.Name,
                RecallCount = ticket.RecallCount
            };
        }).ToList();
    }

    private async Task<List<QueueDentistDto>> DentistChoicesAsync(string branchId, CancellationToken ct)
    {
        var users = await _db.Set<User>()
            .Where(item => item.IsActive && item.BranchId == branchId && (item.Role == "Dentist" || item.Role == "Dental Surgeon"))
            .OrderBy(item => item.Name)
            .Select(item => new QueueDentistDto { Id = item.Key, Name = item.Name })
            .ToListAsync(ct);
        return users;
    }

    private async Task EnsureIndexesAsync(CancellationToken ct)
    {
        if (Interlocked.Exchange(ref _indexesReady, 1) == 1)
        {
            return;
        }

        const string sql = """
            IF OBJECT_ID(N'dbo.QueueTickets', N'U') IS NOT NULL
               AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_QueueTickets_Branch_Date_Number' AND object_id = OBJECT_ID(N'dbo.QueueTickets'))
                CREATE UNIQUE INDEX UX_QueueTickets_Branch_Date_Number ON dbo.QueueTickets (BranchId, QueueDate, QueueNumber);
            IF OBJECT_ID(N'dbo.QueueNumberSequences', N'U') IS NOT NULL
               AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_QueueNumberSequences_Scope' AND object_id = OBJECT_ID(N'dbo.QueueNumberSequences'))
                CREATE UNIQUE INDEX UX_QueueNumberSequences_Scope ON dbo.QueueNumberSequences (BranchId, BusinessDate, Prefix);
            """;
        try
        {
            await _db.Database.ExecuteSqlRawAsync(sql, ct);
        }
        catch (Exception)
        {
            Interlocked.Exchange(ref _indexesReady, 0);
        }
    }

    private static void RequireStatus(QueueTicket ticket, params string[] allowed)
    {
        if (!allowed.Contains(ticket.Status))
        {
            throw new InvalidOperationException($"A ticket that is {ticket.Status} cannot take that step.");
        }
    }

    private static int Rank(QueueTicket ticket, DateTime now)
    {
        var rank = ticket.Priority switch
        {
            "Emergency" => 1,
            "Clinically urgent" => 2,
            "Priority assistance" => 3,
            "Scheduled appointment" => 4,
            _ => 5
        };
        if (rank > 1 && now - ticket.QueueEntryTimeUtc >= TimeSpan.FromMinutes(90))
        {
            rank -= 1;
        }

        return rank + ticket.SkipCount;
    }

    private static int RankDto(QueueTicketDto ticket, DateTime now)
    {
        var rank = ticket.Priority switch
        {
            "Emergency" => 1,
            "Clinically urgent" => 2,
            "Priority assistance" => 3,
            "Scheduled appointment" => 4,
            _ => 5
        };
        if (rank > 1 && now - ticket.QueueEntryTimeUtc >= TimeSpan.FromMinutes(90))
        {
            rank -= 1;
        }

        return rank;
    }

    private static string Reason(QueueTicket ticket, DateTime now)
    {
        if (ticket.Priority == "Emergency")
        {
            return "Next because the priority is emergency.";
        }

        if (now - ticket.QueueEntryTimeUtc >= TimeSpan.FromMinutes(90))
        {
            return "Next because this patient has waited more than 90 minutes.";
        }

        if (!string.IsNullOrWhiteSpace(ticket.AppointmentTime))
        {
            return $"Next because the appointment is at {ticket.AppointmentTime}.";
        }

        return "Next because this patient has waited the longest in this priority.";
    }

    private static QueueTicketStatusHistory History(string ticketKey, string previous, string next, string? reason, string actor)
    {
        var row = new QueueTicketStatusHistory
        {
            TicketKey = ticketKey,
            PreviousStatus = previous,
            NewStatus = next,
            Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
            ActorName = string.IsNullOrWhiteSpace(actor) ? "Staff" : actor.Trim(),
            ChangedAtUtc = DateTime.UtcNow
        };
        row.EnsureCreateDefaults();
        return row;
    }

    private static DateTime ToUtc(string date, string? time)
    {
        if (DateTime.TryParse($"{date} {time}", out var local))
        {
            return DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
        }

        return DateTime.UtcNow;
    }
}
