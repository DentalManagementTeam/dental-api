using DMS.Application.Features.Dental;
using DMS.Domain.Common;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

/// <summary>
/// ClaudMD writes CheckInsHeader, then an Incident whose number is that check-in id.
/// A follow-up reuses the patient's open case. A no-show creates neither.
/// </summary>
public class CheckInService : ICheckInService
{
    private readonly ApplicationDbContext _db;
    private readonly IQueueService _queue;

    public CheckInService(ApplicationDbContext db, IQueueService queue)
    {
        _db = db;
        _queue = queue;
    }

    public async Task<AppointmentDto> ArriveAsync(string appointmentKey, BoardStatusRequest request, string actor, CancellationToken ct = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(appointmentKey))
        {
            throw new InvalidOperationException("The check-in request was empty.");
        }

        var status = string.IsNullOrWhiteSpace(request.Status) ? "Checked In" : request.Status.Trim();
        if (status is not ("Checked In" or "In Chair" or "Completed"))
        {
            throw new InvalidOperationException("That status is not a check-in step.");
        }

        var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.Key == appointmentKey, ct)
            ?? throw new InvalidOperationException("Appointment not found.");
        if (appointment.Status is "Cancelled" or "No Show")
        {
            throw new InvalidOperationException("A cancelled or no-show visit cannot be checked in.");
        }

        var header = await OpenHeaderAsync(appointment.Key, ct);
        if (header is null)
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            if (string.CompareOrdinal(appointment.Date, today) < 0)
            {
                throw new InvalidOperationException("A past appointment cannot be checked in.");
            }

            header = await CreateHeaderAsync(appointment, request, ct);
        }

        if (request.ChiefComplaint is not null)
        {
            appointment.ChiefComplaint = request.ChiefComplaint.Trim();
            header.ChiefComplaint = appointment.ChiefComplaint;
        }

        if (!string.IsNullOrWhiteSpace(request.Reason))
        {
            header.Notes = request.Reason.Trim();
        }

        var from = appointment.Status;
        header.Status = status;
        if (status == "Completed")
        {
            StampCheckOut(header);
        }

        appointment.Status = status;
        appointment.CheckInKey = header.Key;
        appointment.CheckInNumber = header.CheckInNumber;
        appointment.IncidentKey = header.IncidentKey;
        var incident = await _db.Set<Incident>().FirstOrDefaultAsync(item => item.Key == header.IncidentKey, ct);
        appointment.IncidentNumber = incident?.IncidentNumber;
        var schedule = await _db.Set<AppointmentSchedule>().FirstOrDefaultAsync(s => s.AppointmentKey == appointment.Key, ct);
        if (schedule is not null)
        {
            schedule.Status = status;
        }

        WriteLog(appointment.Key, from, status, request.Reason, actor);
        await _db.SaveChangesAsync(ct);
        await _queue.SyncFromCheckInAsync(header.Key, status, actor, ct);
        return Map(appointment);
    }

    public async Task CloseArrivalAsync(string appointmentKey, string status, CancellationToken ct = default)
    {
        if (status is not ("Cancelled" or "No Show"))
        {
            return;
        }

        var header = await OpenHeaderAsync(appointmentKey, ct);
        if (header is null || header.Status == "Completed")
        {
            return;
        }

        header.Status = "Cancelled";
        await _db.SaveChangesAsync(ct);
        await _queue.SyncFromCheckInAsync(header.Key, status, "Check-in", ct);
    }

    public async Task<CheckInHeaderDto> WalkInAsync(CheckInArrivalRequest request, string actor, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The walk-in request was empty.");
        }

        if (string.IsNullOrWhiteSpace(request.PatientId) || string.IsNullOrWhiteSpace(request.BranchId) || string.IsNullOrWhiteSpace(request.DentistId))
        {
            throw new InvalidOperationException("A walk-in needs a patient, clinic, and dentist.");
        }

        var visit = await FindVisitTypeAsync(request.VisitType, ct);
        var classification = Classify(visit, request.VisitType);
        if (classification == "NoShow")
        {
            throw new InvalidOperationException("A no-show does not open a check-in.");
        }

        var now = DateTime.Now;
        var header = New<CheckInHeader>(row =>
        {
            row.PatientId = request.PatientId;
            row.BranchId = request.BranchId;
            row.DentistId = request.DentistId;
            row.ChairId = request.ChairId;
            row.VisitType = visit?.Name ?? request.VisitType ?? "Consultation";
            row.Classification = classification;
            row.Notes = request.Notes;
            row.Status = "Checked In";
            row.CheckInDate = now.ToString("yyyy-MM-dd");
            row.CheckInTime = now.ToString("HH:mm:ss");
        });
        header.CheckInNumber = await NextCheckInNumberAsync(header.CheckInDate, ct);
        _db.Set<CheckInHeader>().Add(header);
        await _db.SaveChangesAsync(ct);
        await AttachIncidentAsync(header, request.PatientId, request.BranchId, classification, request.IncidentId, request.NewCase, ct);
        await _db.SaveChangesAsync(ct);
        await _queue.SyncFromCheckInAsync(header.Key, "Checked In", actor, ct);
        return await MapHeaderAsync(header, ct);
    }

    public async Task<CheckInHeaderDto> CheckOutAsync(string checkInKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(checkInKey))
        {
            throw new InvalidOperationException("Check-in is required.");
        }

        var header = await _db.Set<CheckInHeader>().FirstOrDefaultAsync(item => item.Key == checkInKey, ct)
            ?? throw new InvalidOperationException("Check-in not found.");
        if (header.Status == "Cancelled")
        {
            throw new InvalidOperationException("A cancelled check-in cannot be checked out.");
        }

        header.Status = "Completed";
        StampCheckOut(header);
        if (!string.IsNullOrWhiteSpace(header.AppointmentKey))
        {
            var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.Key == header.AppointmentKey, ct);
            if (appointment is not null)
            {
                appointment.Status = "Completed";
            }
        }

        await _db.SaveChangesAsync(ct);
        await _queue.SyncFromCheckInAsync(header.Key, "Completed", "Check-out", ct);
        return await MapHeaderAsync(header, ct);
    }

    public async Task<List<IncidentDto>> ListIncidentsAsync(string patientId, CancellationToken ct = default)
    {
        var rows = await _db.Set<Incident>()
            .Where(item => item.PatientId == patientId)
            .OrderByDescending(item => item.Id)
            .ToListAsync(ct);
        return rows.Select(MapIncident).ToList();
    }

    public async Task<IncidentDto> DischargeAsync(string incidentKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(incidentKey))
        {
            throw new InvalidOperationException("Incident is required.");
        }

        var incident = await _db.Set<Incident>().FirstOrDefaultAsync(item => item.Key == incidentKey, ct)
            ?? throw new InvalidOperationException("Incident not found.");
        incident.Status = "Discharged";
        await _db.SaveChangesAsync(ct);
        return MapIncident(incident);
    }

    public async Task<IncidentDto> MergeAsync(IncidentMergeRequest request, CancellationToken ct = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.FromIncidentId) || string.IsNullOrWhiteSpace(request.ToIncidentId))
        {
            throw new InvalidOperationException("Choose the incident to merge and the incident to keep.");
        }

        var from = await _db.Set<Incident>().FirstOrDefaultAsync(item => item.Key == request.FromIncidentId, ct)
            ?? throw new InvalidOperationException("The incident to merge was not found.");
        var to = await _db.Set<Incident>().FirstOrDefaultAsync(item => item.Key == request.ToIncidentId, ct)
            ?? throw new InvalidOperationException("The incident to keep was not found.");
        if (from.Key == to.Key)
        {
            throw new InvalidOperationException("Choose two different incidents.");
        }

        if (from.PatientId != to.PatientId)
        {
            throw new InvalidOperationException("Incidents can only be merged for the same patient.");
        }

        if (from.Id < to.Id)
        {
            throw new InvalidOperationException($"You cannot merge into a later case. Keep incident {to.IncidentNumber} only when it was opened first.");
        }

        var headers = await _db.Set<CheckInHeader>().Where(item => item.IncidentKey == from.Key).ToListAsync(ct);
        var appointments = await _db.Appointments.Where(item => item.IncidentKey == from.Key).ToListAsync(ct);
        if (headers.Count == 0 && appointments.Count == 0)
        {
            throw new InvalidOperationException("There is no merge between these two incidents.");
        }

        foreach (var header in headers)
        {
            header.IncidentKey = to.Key;
        }

        foreach (var appointment in appointments)
        {
            appointment.IncidentKey = to.Key;
            appointment.IncidentNumber = to.IncidentNumber;
        }

        from.Status = "Discharged";
        _db.Set<IncidentMerge>().Add(New<IncidentMerge>(row =>
        {
            row.FromIncidentKey = from.Key;
            row.ToIncidentKey = to.Key;
        }));
        await _db.SaveChangesAsync(ct);
        return MapIncident(to);
    }

    private async Task<CheckInHeader> CreateHeaderAsync(Appointment appointment, BoardStatusRequest request, CancellationToken ct)
    {
        var visit = await FindVisitTypeAsync(appointment.Type, ct);
        var classification = Classify(visit, appointment.Type);
        if (classification == "NoShow")
        {
            throw new InvalidOperationException("A no-show does not open a check-in.");
        }

        var now = DateTime.Now;
        var header = New<CheckInHeader>(row =>
        {
            row.AppointmentKey = appointment.Key;
            row.PatientId = appointment.PatientId;
            row.BranchId = appointment.BranchId;
            row.DentistId = appointment.DentistId;
            row.ChairId = appointment.ChairId;
            row.VisitType = appointment.Type;
            row.Classification = classification;
            row.ChiefComplaint = string.IsNullOrWhiteSpace(request.ChiefComplaint) ? appointment.ChiefComplaint : request.ChiefComplaint.Trim();
            row.Notes = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
            row.Status = "Checked In";
            row.CheckInDate = now.ToString("yyyy-MM-dd");
            row.CheckInTime = now.ToString("HH:mm:ss");
        });
        header.CheckInNumber = await NextCheckInNumberAsync(header.CheckInDate, ct);
        _db.Set<CheckInHeader>().Add(header);
        await _db.SaveChangesAsync(ct);
        await AttachIncidentAsync(header, appointment.PatientId, appointment.BranchId, classification, request.IncidentId, request.NewCase, ct);
        return header;
    }

    private async Task AttachIncidentAsync(CheckInHeader header, string patientId, string branchId, string classification, string? incidentKey, bool newCase, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(incidentKey))
        {
            var chosen = await _db.Set<Incident>().FirstOrDefaultAsync(item => item.Key == incidentKey && item.PatientId == patientId, ct)
                ?? throw new InvalidOperationException("That incident does not belong to this patient.");
            if (chosen.Status == "Discharged")
            {
                chosen.Status = "In Treatment";
            }

            header.IncidentKey = chosen.Key;
            return;
        }

        if (!newCase && classification == "FollowUp")
        {
            var open = await _db.Set<Incident>()
                .Where(item => item.PatientId == patientId && item.BranchId == branchId && item.Status == "In Treatment")
                .OrderByDescending(item => item.Id)
                .FirstOrDefaultAsync(ct);
            if (open is not null)
            {
                header.IncidentKey = open.Key;
                return;
            }
        }

        var incident = New<Incident>(row =>
        {
            row.PatientId = patientId;
            row.BranchId = branchId;
            row.IncidentNumber = header.Id;
            row.Status = "In Treatment";
        });
        _db.Set<Incident>().Add(incident);
        await _db.SaveChangesAsync(ct);
        header.IncidentKey = incident.Key;
    }

    private async Task<CheckInHeader?> OpenHeaderAsync(string appointmentKey, CancellationToken ct) =>
        await _db.Set<CheckInHeader>()
            .Where(item => item.AppointmentKey == appointmentKey && item.Status != "Cancelled")
            .OrderByDescending(item => item.Id)
            .FirstOrDefaultAsync(ct);

    private async Task<string> NextCheckInNumberAsync(string date, CancellationToken ct)
    {
        var prefix = $"CHK-{date.Replace("-", "")}-";
        var last = await _db.Set<CheckInHeader>()
            .IgnoreQueryFilters()
            .Where(item => item.CheckInNumber.StartsWith(prefix))
            .OrderByDescending(item => item.CheckInNumber)
            .Select(item => item.CheckInNumber)
            .FirstOrDefaultAsync(ct);
        var sequence = 1;
        if (last is not null && int.TryParse(last[prefix.Length..], out var previous))
        {
            sequence = previous + 1;
        }

        return $"{prefix}{sequence:D4}";
    }

    private async Task<AppointmentVisitType?> FindVisitTypeAsync(string? name, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        return await _db.Set<AppointmentVisitType>()
            .FirstOrDefaultAsync(item => item.Name == name || item.Key == name || item.Code == name, ct);
    }

    private static string Classify(AppointmentVisitType? visit, string? name)
    {
        var stored = (visit?.Classification ?? string.Empty).Trim();
        if (stored is "New" or "FollowUp" or "NoShow" or "Other")
        {
            return stored;
        }

        var label = $"{visit?.Name} {name}";
        if (label.Contains("follow", StringComparison.OrdinalIgnoreCase) || label.Contains("recheck", StringComparison.OrdinalIgnoreCase))
        {
            return "FollowUp";
        }

        if (label.Contains("no show", StringComparison.OrdinalIgnoreCase) || label.Contains("noshow", StringComparison.OrdinalIgnoreCase))
        {
            return "NoShow";
        }

        return "New";
    }

    private async Task<CheckInHeaderDto> MapHeaderAsync(CheckInHeader header, CancellationToken ct)
    {
        var number = await _db.Set<Incident>()
            .Where(item => item.Key == header.IncidentKey)
            .Select(item => (int?)item.IncidentNumber)
            .FirstOrDefaultAsync(ct);
        return new CheckInHeaderDto
        {
            Id = header.Key,
            CheckInNumber = header.CheckInNumber,
            AppointmentId = header.AppointmentKey,
            PatientId = header.PatientId,
            BranchId = header.BranchId,
            DentistId = header.DentistId,
            ChairId = header.ChairId,
            IncidentId = header.IncidentKey,
            IncidentNumber = number,
            Status = header.Status,
            CheckInDate = header.CheckInDate,
            CheckInTime = header.CheckInTime,
            CheckOutDate = header.CheckOutDate,
            CheckOutTime = header.CheckOutTime,
            VisitType = header.VisitType,
            Classification = header.Classification,
            Notes = header.Notes
        };
    }

    private static IncidentDto MapIncident(Incident incident) => new()
    {
        Id = incident.Key,
        IncidentNumber = incident.IncidentNumber,
        PatientId = incident.PatientId,
        BranchId = incident.BranchId,
        Status = incident.Status
    };

    private static AppointmentDto Map(Appointment appointment) => new()
    {
        Id = appointment.Key,
        AppointmentNumber = appointment.AppointmentNumber,
        PatientId = appointment.PatientId,
        PatientName = appointment.PatientName,
        PatientPhone = appointment.PatientPhone,
        DentistId = appointment.DentistId,
        DentistName = appointment.DentistName,
        BranchId = appointment.BranchId,
        ChairId = appointment.ChairId,
        Date = appointment.Date,
        StartTime = appointment.StartTime,
        EndTime = appointment.EndTime,
        DurationMinutes = appointment.DurationMinutes,
        Type = appointment.Type,
        Status = appointment.Status,
        Notes = appointment.Notes,
        ChiefComplaint = appointment.ChiefComplaint,
        Priority = appointment.Priority,
        CheckInId = appointment.CheckInKey,
        CheckInNumber = appointment.CheckInNumber,
        IncidentId = appointment.IncidentKey,
        IncidentNumber = appointment.IncidentNumber
    };

    private static void StampCheckOut(CheckInHeader header)
    {
        if (!string.IsNullOrWhiteSpace(header.CheckOutDate))
        {
            return;
        }

        var now = DateTime.Now;
        header.CheckOutDate = now.ToString("yyyy-MM-dd");
        header.CheckOutTime = now.ToString("HH:mm:ss");
    }

    private void WriteLog(string appointmentKey, string from, string to, string? reason, string actor)
    {
        _db.Set<AppointmentStatusChangeLog>().Add(New<AppointmentStatusChangeLog>(row =>
        {
            row.AppointmentKey = appointmentKey;
            row.FromStatus = from;
            row.ToStatus = to;
            row.Reason = reason;
            row.ActorName = actor;
        }));
        _db.Set<AppointmentStatusLog>().Add(New<AppointmentStatusLog>(row =>
        {
            row.AppointmentKey = appointmentKey;
            row.Status = to;
            row.ActorName = actor;
            row.Note = reason;
        }));
    }

    private static T New<T>(Action<T> fill) where T : BaseEntity, new()
    {
        var row = new T();
        row.EnsureCreateDefaults();
        fill(row);
        return row;
    }
}
