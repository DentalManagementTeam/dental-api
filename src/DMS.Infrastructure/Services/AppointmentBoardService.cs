using DMS.Application.Features.Dental;
using DMS.Domain.Common;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class AppointmentBoardService : IAppointmentBoardService
{
    private static readonly (string Status, string Color)[] DefaultColors =
    {
        ("Scheduled", "#FF92CC"),
        ("Confirmed", "#D4CDCA"),
        ("Checked In", "#DBC3DF"),
        ("In Chair", "#C9F8EA"),
        ("Completed", "#4BE34B"),
        ("Cancelled", "#E1EEAD"),
        ("No Show", "#EA8AAC"),
        ("Rescheduled", "#C2CD87")
    };

    private static readonly (string Category, string Color)[] VisitCategories =
    {
        ("Diagnostic", "#0F766E"),
        ("Hygiene", "#15803D"),
        ("Restorative", "#B45309"),
        ("Endodontics", "#7C3AED"),
        ("Surgery", "#BE123C"),
        ("Prosthodontics", "#A16207"),
        ("Orthodontics", "#0369A1"),
        ("Pediatric", "#0E7490"),
        ("Emergency", "#DC2626")
    };

    private readonly ApplicationDbContext _db;
    private readonly IDentalClinicService _clinic;
    private readonly ICheckInService _checkIns;

    public AppointmentBoardService(ApplicationDbContext db, IDentalClinicService clinic, ICheckInService checkIns)
    {
        _db = db;
        _clinic = clinic;
        _checkIns = checkIns;
    }

    public async Task<AppointmentBoardDto> GetBoardAsync(string branchId, string date, CancellationToken ct = default)
    {
        await EnsureDefaultsAsync(branchId, ct);
        var setting = await _db.Set<AppointmentSetting>().FirstAsync(s => s.BranchId == branchId, ct);
        var day = DayOfWeekNumber(date);
        var working = await _db.Set<AppointmentSettingWorkingDay>()
            .Where(d => d.BranchId == branchId)
            .OrderBy(d => d.WorkingDay)
            .ToListAsync(ct);
        var today = working.FirstOrDefault(d => d.WorkingDay == day);

        var providers = await _db.Set<AppointmentBoardProvider>()
            .Where(p => p.BranchId == branchId && p.IsVisible)
            .OrderBy(p => p.SortOrder)
            .ToListAsync(ct);
        var blocks = await _db.Set<AppointmentBlock>()
            .Where(b => b.BranchId == branchId && b.Date == date)
            .ToListAsync(ct);
        var visitTypes = await _db.Set<AppointmentVisitType>().Where(v => v.IsActive).OrderBy(v => v.Name).ToListAsync(ct);
        var reasons = await _db.Set<AppointmentReason>().Where(r => r.IsActive).OrderBy(r => r.Category).ThenBy(r => r.Name).ToListAsync(ct);
        var colors = await _db.Set<AppointmentSettingStatusColor>().Where(c => c.BranchId == branchId).ToListAsync(ct);
        var categoryColors = await _db.Set<AppointmentSettingVisitTypeColor>().Where(c => c.BranchId == branchId).ToListAsync(ct);
        var resources = await _db.Set<AppointmentResource>().Where(r => r.BranchId == branchId).OrderBy(r => r.SortOrder).ToListAsync(ct);
        var resourceKeys = resources.Select(r => r.Key).ToList();
        var departments = await _db.Set<AppointmentResourceDepartment>().Where(d => resourceKeys.Contains(d.ResourceKey)).ToListAsync(ct);
        var shifts = await _db.Set<AppointmentResourceShift>().Where(s => resourceKeys.Contains(s.ResourceKey)).ToListAsync(ct);
        var allowedVisits = await _db.Set<AppointmentResourceVisitType>().Where(v => resourceKeys.Contains(v.ResourceKey)).ToListAsync(ct);
        var substitutions = await _db.Set<AppointmentResourceSubstitution>()
            .Where(s => s.BranchId == branchId && s.SubstitutionDate == date && s.Status == "Active")
            .ToListAsync(ct);

        return new AppointmentBoardDto
        {
            BranchId = branchId,
            Date = date,
            OpenTime = setting.OpenTime,
            CloseTime = setting.CloseTime,
            SettingStatus = string.IsNullOrWhiteSpace(setting.Status) ? "Active" : setting.Status,
            SlotMinutes = setting.SlotMinutes is >= 5 and <= 120 ? setting.SlotMinutes : 15,
            PatientsPerSlot = setting.PatientsPerSlot is >= 1 and <= 15 ? setting.PatientsPerSlot : 1,
            CellHeight = setting.CellHeight is >= 24 and <= 120 ? setting.CellHeight : 32,
            CellWidth = setting.CellWidth is >= 80 and <= 280 ? setting.CellWidth : 156,
            CellFont = string.IsNullOrWhiteSpace(setting.CellFont) ? "Segoe UI" : setting.CellFont,
            CellFontSize = setting.CellFontSize is >= 9 and <= 18 ? setting.CellFontSize : 11,
            HeaderFont = string.IsNullOrWhiteSpace(setting.HeaderFont) ? "Segoe UI" : setting.HeaderFont,
            HeaderFontSize = setting.HeaderFontSize is >= 9 and <= 18 ? setting.HeaderFontSize : 14,
            RefreshSeconds = setting.RefreshSeconds is >= 15 and <= 600 ? setting.RefreshSeconds : 60,
            BufferMinutes = setting.BufferMinutes < 0 ? 0 : setting.BufferMinutes,
            CancellationWindowHours = setting.CancellationWindowHours < 0 ? 0 : setting.CancellationWindowHours,
            MaxAdvanceDays = setting.MaxAdvanceDays is >= 1 and <= 730 ? setting.MaxAdvanceDays : 90,
            OnlineBookingEnabled = setting.OnlineBookingEnabled,
            AllowOverbooking = setting.AllowOverbooking,
            IsOpen = today?.IsOpen ?? true,
            Providers = providers
                .Where(p =>
                {
                    var linked = resources.FirstOrDefault(r => r.Key == p.ResourceKey || r.DentistId == p.DentistId);
                    return linked is null || !string.Equals(linked.Status, "Inactive", StringComparison.OrdinalIgnoreCase);
                })
                .Select(p =>
                {
                    var linked = resources.FirstOrDefault(r => r.Key == p.ResourceKey || r.DentistId == p.DentistId);
                    return new BoardProviderDto
                    {
                        Id = p.Key,
                        DentistId = p.DentistId,
                        ResourceKey = string.IsNullOrWhiteSpace(p.ResourceKey) ? linked?.Key ?? string.Empty : p.ResourceKey,
                        DisplayName = p.DisplayName,
                        SortOrder = p.SortOrder,
                        PatientsPerSlot = linked?.PatientsPerSlot is >= 1 and <= 15 ? linked.PatientsPerSlot : (setting.PatientsPerSlot is >= 1 and <= 15 ? setting.PatientsPerSlot : 1),
                        SlotMinutes = linked?.SlotMinutes is >= 5 and <= 120 ? linked.SlotMinutes : (setting.SlotMinutes is >= 5 and <= 120 ? setting.SlotMinutes : 15),
                        Status = string.IsNullOrWhiteSpace(linked?.Status) ? "Active" : linked!.Status,
                        IsOnline = linked?.IsOnline ?? false
                    };
                }).ToList(),
            Blocks = blocks.Select(MapBlock).ToList(),
            VisitTypes = visitTypes.Select(v => new BoardVisitTypeDto
            {
                Id = v.Key,
                Name = v.Name,
                Code = v.Code,
                Category = v.Category,
                Classification = string.IsNullOrWhiteSpace(v.Classification) ? "New" : v.Classification,
                DefaultDurationMinutes = v.DefaultDurationMinutes,
                ColorCode = v.ColorCode
            }).ToList(),
            Reasons = reasons.Select(r => new BoardReasonDto { Id = r.Key, Name = r.Name, Category = r.Category }).ToList(),
            Colors = colors.Select(c => new BoardColorDto { Status = c.Status, ColorCode = c.ColorCode }).ToList(),
            CategoryColors = categoryColors
                .Where(c => VisitCategories.Any(category => category.Category == c.Category))
                .Select(c => new BoardColorDto { Status = c.Category, ColorCode = c.ColorCode })
                .ToList(),
            Resources = resources.Select(r => new BoardResourceDto
            {
                Id = r.Key,
                Name = r.Name,
                DentistId = r.DentistId,
                ChairId = r.ChairId,
                SlotMinutes = r.SlotMinutes,
                PatientsPerSlot = r.PatientsPerSlot < 1 ? 1 : r.PatientsPerSlot,
                Department = departments.FirstOrDefault(d => d.ResourceKey == r.Key)?.DepartmentName ?? "Dental",
                Departments = departments.Where(d => d.ResourceKey == r.Key).Select(d => d.DepartmentName).Where(name => !string.IsNullOrWhiteSpace(name)).Distinct().ToList(),
                Status = string.IsNullOrWhiteSpace(r.Status) ? "Active" : r.Status,
                IsOnline = r.IsOnline,
                VisitTypeIds = allowedVisits.Where(v => v.ResourceKey == r.Key).Select(v => v.VisitTypeKey).ToList()
            }).ToList(),
            Shifts = shifts.Select(s => new BoardShiftDto
            {
                ResourceId = s.ResourceKey,
                WorkDay = s.WorkDay,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Status = string.IsNullOrWhiteSpace(s.Status) ? "Active" : s.Status
            }).ToList(),
            Substitutions = substitutions.Select(s => new BoardSubstitutionDto
            {
                Id = s.Key,
                ResourceId = s.ResourceKey,
                SubstituteResourceId = s.SubstituteResourceKey,
                Date = s.SubstitutionDate,
                Status = s.Status
            }).ToList(),
            WorkingDays = working.Select(d => new BoardWorkingDayDto
            {
                WorkingDay = d.WorkingDay,
                IsOpen = d.IsOpen,
                OpenTime = d.OpenTime,
                CloseTime = d.CloseTime
            }).ToList()
        };
    }

    public async Task<List<BoardBlockDto>> GetBlocksAsync(string branchId, string from, string to, string? dentistId, CancellationToken ct = default)
    {
        var stored = await _db.Set<AppointmentBlock>().Where(block => block.BranchId == branchId).ToListAsync(ct);
        return stored
            .Where(block => (string.IsNullOrWhiteSpace(dentistId) || block.DentistId == dentistId)
                && string.Compare(block.Date, from, StringComparison.Ordinal) >= 0
                && string.Compare(block.Date, to, StringComparison.Ordinal) <= 0)
            .OrderBy(block => block.Date)
            .ThenBy(block => block.StartTime)
            .Select(MapBlock)
            .ToList();
    }

    public async Task<AppointmentDto> BookAsync(BookBoardAppointmentRequest request, string actor, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The appointment request was empty.");
        }

        Required(
            (request.BranchId, "Clinic"),
            (request.PatientId, "Patient"),
            (request.DentistId, "Dentist"),
            (request.ChairId, "Chair"),
            (request.Date, "Date"),
            (request.StartTime, "Time"));
        if (!DateOnly.TryParse(request.Date, out _))
        {
            throw new InvalidOperationException("The appointment date is not valid.");
        }

        var patient = await _db.Patients.FirstOrDefaultAsync(p => p.Key == request.PatientId, ct)
            ?? throw new InvalidOperationException("Select a patient who is already registered.");
        var dentist = await _db.Users.FirstOrDefaultAsync(u => u.Key == request.DentistId, ct)
            ?? throw new InvalidOperationException("Select a dentist.");
        var resource = await _db.Set<AppointmentResource>().FirstOrDefaultAsync(r => r.BranchId == request.BranchId && r.DentistId == request.DentistId, ct);
        if (resource is not null)
        {
            var allowed = await _db.Set<AppointmentResourceVisitType>().Where(v => v.ResourceKey == resource.Key).Select(v => v.VisitTypeKey).ToListAsync(ct);
            if (allowed.Count > 0)
            {
                var visit = await _db.Set<AppointmentVisitType>().FirstOrDefaultAsync(v => v.Name == request.VisitType || v.Key == request.VisitType, ct);
                if (visit is null || !allowed.Contains(visit.Key))
                {
                    throw new InvalidOperationException("That visit type is not allowed for this resource.");
                }
            }
        }

        var duration = request.DurationMinutes <= 0 ? 30 : request.DurationMinutes;
        var end = AddMinutes(request.StartTime, duration);
        await EnsureFreeAsync(request.BranchId, request.DentistId, request.ChairId, request.Date, request.StartTime, end, null, null, ct);

        var created = await _clinic.CreateAppointmentAsync(new AppointmentDto
        {
            PatientId = patient.Key,
            PatientName = $"{patient.FirstName} {patient.LastName}".Trim(),
            PatientPhone = patient.Phone,
            DentistId = dentist.Key,
            DentistName = dentist.Name,
            BranchId = request.BranchId,
            ChairId = request.ChairId,
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = end,
            DurationMinutes = duration,
            Type = string.IsNullOrWhiteSpace(request.VisitType) ? "Consultation" : request.VisitType,
            Status = "Scheduled",
            Priority = string.IsNullOrWhiteSpace(request.Priority) ? "Routine" : request.Priority,
            Notes = request.Notes
        }, actor, ct);

        await AttachScheduleAsync(created, request.ChairId, "Appointment", ct);
        await WriteStatusAsync(created.Id, "", "Scheduled", null, actor, "Booked from the appointment board", ct);
        if (!string.IsNullOrWhiteSpace(request.ProcedureName))
        {
            _db.Set<AppointmentProcedure>().Add(New<AppointmentProcedure>(row =>
            {
                row.AppointmentKey = created.Id;
                row.ProcedureCode = request.ProcedureCode ?? string.Empty;
                row.ProcedureName = request.ProcedureName;
                row.ToothNumber = request.ToothNumber;
                row.DurationMinutes = duration;
            }));
        }

        if (request.RepeatWeekly && !string.IsNullOrWhiteSpace(request.RepeatUntil))
        {
            await ExpandWeeklyAsync(created, request, actor, ct);
        }

        await _db.SaveChangesAsync(ct);
        return created;
    }

    public async Task<AppointmentDto> ChangeStatusAsync(string appointmentKey, BoardStatusRequest request, string actor, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The status request was empty.");
        }

        Required((appointmentKey, "Appointment"), (request.Status, "Status"));
        if (!AppointmentStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("That appointment status is not recognized.");
        }

        if (request.Status is "Checked In" or "In Chair" or "Completed")
        {
            return await _checkIns.ArriveAsync(appointmentKey, request, actor, ct);
        }

        var current = await _db.Appointments.FirstOrDefaultAsync(a => a.Key == appointmentKey, ct)
            ?? throw new InvalidOperationException("Appointment not found.");
        if (string.Equals(request.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            var setting = await _db.Set<AppointmentSetting>().FirstOrDefaultAsync(s => s.BranchId == current.BranchId, ct);
            if (setting is { CancellationWindowHours: > 0 }
                && DateTime.TryParse($"{current.Date} {current.StartTime}", out var start)
                && start > DateTime.Now
                && start - DateTime.Now <= TimeSpan.FromHours(setting.CancellationWindowHours))
            {
                throw new InvalidOperationException($"This visit is inside the {setting.CancellationWindowHours}-hour cancel window.");
            }
        }

        var from = current.Status;
        var updated = await _clinic.UpdateAppointmentStatusAsync(appointmentKey, request.Status, actor, ct);
        await WriteStatusAsync(appointmentKey, from, request.Status, request.Reason, actor, request.Reason, ct);
        var schedule = await _db.Set<AppointmentSchedule>().FirstOrDefaultAsync(s => s.AppointmentKey == appointmentKey, ct);
        if (schedule is not null)
        {
            schedule.Status = request.Status;
        }

        if (request.Status is "Cancelled" or "No Show")
        {
            await _checkIns.CloseArrivalAsync(appointmentKey, request.Status, ct);
        }

        await _db.SaveChangesAsync(ct);
        return updated;
    }

    public async Task<AppointmentDto> RescheduleAsync(string appointmentKey, RescheduleBoardRequest request, string actor, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The reschedule request was empty.");
        }

        Required((appointmentKey, "Appointment"), (request.Date, "Date"), (request.StartTime, "Time"));
        if (!DateOnly.TryParse(request.Date, out _))
        {
            throw new InvalidOperationException("The appointment date is not valid.");
        }

        var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.Key == appointmentKey, ct)
            ?? throw new InvalidOperationException("Appointment not found.");
        var duration = request.DurationMinutes <= 0 ? appointment.DurationMinutes : request.DurationMinutes;
        var end = AddMinutes(request.StartTime, duration);
        var dentistId = string.IsNullOrWhiteSpace(request.DentistId) ? appointment.DentistId : request.DentistId;
        var chairId = string.IsNullOrWhiteSpace(request.ChairId) ? appointment.ChairId : request.ChairId;
        await EnsureFreeAsync(appointment.BranchId, dentistId, chairId, request.Date, request.StartTime, end, appointment.Key, null, ct);

        var dentist = await _db.Users.FirstOrDefaultAsync(u => u.Key == dentistId, ct);
        var from = $"{appointment.Date} {appointment.StartTime}";
        var moved = appointment.Date != request.Date
            || appointment.StartTime != request.StartTime
            || appointment.DentistId != dentistId
            || appointment.ChairId != chairId
            || duration != appointment.DurationMinutes;
        appointment.Date = request.Date;
        appointment.StartTime = request.StartTime;
        appointment.EndTime = end;
        appointment.DurationMinutes = duration;
        appointment.DentistId = dentistId;
        appointment.DentistName = dentist?.Name ?? appointment.DentistName;
        appointment.ChairId = chairId;
        if (!string.IsNullOrWhiteSpace(request.VisitType)) appointment.Type = request.VisitType.Trim();
        if (request.Notes is not null) appointment.Notes = request.Notes;
        if (!string.IsNullOrWhiteSpace(request.Priority)) appointment.Priority = request.Priority;
        if (moved) appointment.Status = "Rescheduled";

        var schedule = await _db.Set<AppointmentSchedule>().FirstOrDefaultAsync(s => s.AppointmentKey == appointment.Key, ct);
        if (schedule is not null)
        {
            schedule.Date = request.Date;
            schedule.StartTime = request.StartTime;
            schedule.EndTime = end;
            schedule.DurationMinutes = duration;
            schedule.Status = appointment.Status;
        }

        await WriteStatusAsync(appointment.Key, from, moved ? "Rescheduled" : appointment.Status, request.Reason, actor, moved ? request.Reason : "Details updated", ct);
        await _db.SaveChangesAsync(ct);
        return MapAppointment(appointment);
    }

    public async Task<bool> RemindAsync(string appointmentKey, string actor, CancellationToken ct = default)
    {
        Required((appointmentKey, "Appointment"));
        var appointment = await _db.Appointments.FirstOrDefaultAsync(a => a.Key == appointmentKey, ct)
            ?? throw new InvalidOperationException("Appointment not found.");
        var rule = await _db.Set<AppointmentReminderRule>().FirstOrDefaultAsync(r => r.AppointmentKey == appointmentKey, ct);
        if (rule is null)
        {
            rule = New<AppointmentReminderRule>(row =>
            {
                row.AppointmentKey = appointmentKey;
                row.Channel = "InApp";
                row.MinutesBefore = 60;
            });
            _db.Set<AppointmentReminderRule>().Add(rule);
        }

        _db.Set<AppointmentReminderSend>().Add(New<AppointmentReminderSend>(row =>
        {
            row.AppointmentKey = appointmentKey;
            row.Channel = rule.Channel;
            row.ExecutionTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm");
            row.SentAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm");
            row.Status = "Queued";
            row.Message = $"Reminder for {appointment.PatientName} on {appointment.Date} at {appointment.StartTime} with {appointment.DentistName}. Queued by {actor}.";
        }));
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<BoardBlockDto> BlockAsync(BoardBlockRequest request, string actor, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The block request was empty.");
        }

        Required((request.BranchId, "Clinic"), (request.DentistId, "Dentist"), (request.Date, "Date"), (request.StartTime, "Time"), (request.Reason, "Reason"));
        if (!DateOnly.TryParse(request.Date, out _))
        {
            throw new InvalidOperationException("The block date is not valid.");
        }

        var duration = request.DurationMinutes <= 0 ? 30 : request.DurationMinutes;
        var resource = await _db.Set<AppointmentResource>()
            .FirstOrDefaultAsync(r => r.BranchId == request.BranchId && r.DentistId == request.DentistId, ct);
        var first = await AddBlockAsync(request, actor, request.Date, duration, resource?.Key ?? string.Empty, ct);
        if (request.RepeatWeekly && DateOnly.TryParse(request.Date, out var start) && DateOnly.TryParse(request.RepeatUntil, out var until))
        {
            var count = 1;
            for (var day = start.AddDays(7); day <= until && count < 26; day = day.AddDays(7))
            {
                await AddBlockAsync(request, actor, day.ToString("yyyy-MM-dd"), duration, resource?.Key ?? string.Empty, ct);
                count++;
            }
        }

        await _db.SaveChangesAsync(ct);
        return MapBlock(first);
    }

    public async Task<BoardBlockDto> UpdateBlockAsync(string blockKey, BoardBlockRequest request, string actor, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The block request was empty.");
        }

        Required((blockKey, "Block"));
        var block = await _db.Set<AppointmentBlock>().FirstOrDefaultAsync(b => b.Key == blockKey, ct)
            ?? throw new InvalidOperationException("Block not found.");
        var duration = request.DurationMinutes <= 0 ? Minutes(block.EndTime) - Minutes(block.StartTime) : request.DurationMinutes;
        if (duration <= 0) duration = 30;
        var start = string.IsNullOrWhiteSpace(request.StartTime) ? block.StartTime : request.StartTime;
        var date = string.IsNullOrWhiteSpace(request.Date) ? block.Date : request.Date;
        var end = AddMinutes(start, duration);
        await EnsureFreeAsync(block.BranchId, block.DentistId, block.ChairId, date, start, end, null, block.Key, ct);
        block.Date = date;
        block.StartTime = start;
        block.EndTime = end;
        block.ReasonName = string.IsNullOrWhiteSpace(request.Reason) ? block.ReasonName : request.Reason;
        block.Note = request.Note ?? block.Note;
        var header = await _db.Set<AppointmentBlockHeader>().FirstOrDefaultAsync(b => b.Key == blockKey, ct);
        if (header is not null)
        {
            header.BlockDate = date;
            header.StartTime = start;
            header.DurationMinutes = duration;
            header.Reason = block.ReasonName;
            header.Note = block.Note;
        }

        var schedule = await _db.Set<AppointmentSchedule>().FirstOrDefaultAsync(s => s.BlockKey == blockKey, ct);
        if (schedule is not null)
        {
            schedule.Date = date;
            schedule.StartTime = start;
            schedule.EndTime = end;
            schedule.DurationMinutes = duration;
            schedule.Note = block.Note;
        }

        _db.Set<AppointmentBlockLog>().Add(New<AppointmentBlockLog>(row =>
        {
            row.BlockKey = blockKey;
            row.Action = "Updated";
            row.ActorName = actor;
            row.Note = block.ReasonName;
        }));
        await _db.SaveChangesAsync(ct);
        return MapBlock(block);
    }

    private async Task<AppointmentBlock> AddBlockAsync(BoardBlockRequest request, string actor, string date, int duration, string resourceKey, CancellationToken ct)
    {
        var end = AddMinutes(request.StartTime, duration);
        await EnsureFreeAsync(request.BranchId, request.DentistId, request.ChairId, date, request.StartTime, end, null, null, ct);
        var block = New<AppointmentBlock>(row =>
        {
            row.BranchId = request.BranchId;
            row.ResourceKey = resourceKey;
            row.DentistId = request.DentistId;
            row.ChairId = request.ChairId;
            row.Date = date;
            row.StartTime = request.StartTime;
            row.EndTime = end;
            row.ReasonName = request.Reason;
            row.Note = request.Note;
        });
        _db.Set<AppointmentBlock>().Add(block);
        _db.Set<AppointmentBlockHeader>().Add(New<AppointmentBlockHeader>(row =>
        {
            row.Key = block.Key;
            row.BranchId = request.BranchId;
            row.DentistId = request.DentistId;
            row.BlockDate = date;
            row.StartTime = request.StartTime;
            row.DurationMinutes = duration;
            row.Reason = request.Reason;
            row.Note = request.Note;
        }));
        _db.Set<AppointmentSchedule>().Add(New<AppointmentSchedule>(row =>
        {
            row.BranchId = request.BranchId;
            row.ResourceKey = resourceKey;
            row.BlockKey = block.Key;
            row.Date = date;
            row.StartTime = request.StartTime;
            row.EndTime = end;
            row.Status = "Blocked";
            row.ScheduleType = "Block";
            row.DurationMinutes = duration;
            row.Note = request.Note;
        }));
        _db.Set<AppointmentBlockLog>().Add(New<AppointmentBlockLog>(row =>
        {
            row.BlockKey = block.Key;
            row.Action = "Created";
            row.ActorName = actor;
            row.Note = request.Reason;
        }));
        return block;
    }

    public async Task<bool> RemoveBlockAsync(string blockKey, string actor, CancellationToken ct = default)
    {
        var block = await _db.Set<AppointmentBlock>().FirstOrDefaultAsync(b => b.Key == blockKey, ct)
            ?? throw new InvalidOperationException("Block not found.");
        block.IsDeleted = true;
        var header = await _db.Set<AppointmentBlockHeader>().FirstOrDefaultAsync(b => b.Key == blockKey, ct);
        if (header is not null)
        {
            header.IsDeleted = true;
        }

        var schedule = await _db.Set<AppointmentSchedule>().FirstOrDefaultAsync(s => s.BlockKey == blockKey, ct);
        if (schedule is not null)
        {
            schedule.IsDeleted = true;
        }

        _db.Set<AppointmentBlockLog>().Add(New<AppointmentBlockLog>(row =>
        {
            row.BlockKey = blockKey;
            row.Action = "Removed";
            row.ActorName = actor;
        }));
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<BoardHistoryDto>> HistoryAsync(string appointmentKey, CancellationToken ct = default)
    {
        var changes = await _db.Set<AppointmentStatusChangeLog>()
            .Where(l => l.AppointmentKey == appointmentKey)
            .OrderByDescending(l => l.Id)
            .ToListAsync(ct);
        var reminders = await _db.Set<AppointmentReminderSend>()
            .Where(r => r.AppointmentKey == appointmentKey)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);
        var rows = changes.Select(l => new BoardHistoryDto
        {
            At = l.CreatedDateTime.ToString("yyyy-MM-dd HH:mm"),
            Kind = "Status",
            Summary = string.IsNullOrWhiteSpace(l.FromStatus) ? l.ToStatus : $"{l.FromStatus} → {l.ToStatus}",
            ActorName = l.ActorName
        }).ToList();
        rows.AddRange(reminders.Select(r => new BoardHistoryDto
        {
            At = r.SentAt ?? r.ExecutionTime,
            Kind = "Reminder",
            Summary = r.Message,
            ActorName = r.Channel
        }));
        return rows.OrderByDescending(r => r.At).ToList();
    }

    public async Task<List<BoardHistoryDto>> BlockHistoryAsync(string branchId, string date, CancellationToken ct = default)
    {
        var keys = await _db.Set<AppointmentBlock>().IgnoreQueryFilters()
            .Where(b => b.BranchId == branchId && b.Date == date)
            .Select(b => b.Key)
            .ToListAsync(ct);
        var logs = await _db.Set<AppointmentBlockLog>().Where(l => keys.Contains(l.BlockKey)).OrderByDescending(l => l.Id).ToListAsync(ct);
        return logs.Select(l => new BoardHistoryDto
        {
            At = l.CreatedDateTime.ToString("yyyy-MM-dd HH:mm"),
            Kind = l.Action,
            Summary = l.Note ?? l.Action,
            ActorName = l.ActorName
        }).ToList();
    }

    public async Task<PatientVisitEdgeDto> PatientEdgesAsync(string patientKey, string date, CancellationToken ct = default)
    {
        var visits = await _db.Appointments
            .Where(a => a.PatientId == patientKey && a.Status != "Cancelled")
            .ToListAsync(ct);
        var previous = visits
            .Where(a => string.CompareOrdinal(a.Date, date) < 0)
            .OrderByDescending(a => a.Date)
            .ThenByDescending(a => a.StartTime)
            .FirstOrDefault();
        var next = visits
            .Where(a => string.CompareOrdinal(a.Date, date) > 0)
            .OrderBy(a => a.Date)
            .ThenBy(a => a.StartTime)
            .FirstOrDefault();
        return new PatientVisitEdgeDto
        {
            PreviousAppointmentId = previous?.Key,
            PreviousDate = previous?.Date,
            PreviousTime = previous?.StartTime,
            NextAppointmentId = next?.Key,
            NextDate = next?.Date,
            NextTime = next?.StartTime
        };
    }

    public async Task<List<BoardReportRowDto>> ReportAsync(string branchId, string date, string kind, string? dentistId, string? patientId, CancellationToken ct = default)
    {
        var visits = await _db.Appointments.Where(a => a.BranchId == branchId).ToListAsync(ct);
        var report = (kind ?? "daily").Trim().ToLowerInvariant();
        if (report == "tracking")
        {
            var dayKeys = visits.Where(a => a.Date == date).Select(a => a.Key).ToList();
            var logs = await _db.Set<AppointmentStatusChangeLog>()
                .Where(l => dayKeys.Contains(l.AppointmentKey))
                .OrderByDescending(l => l.Id)
                .ToListAsync(ct);
            return logs.Take(300).Select(log =>
            {
                var visit = visits.First(a => a.Key == log.AppointmentKey);
                return new BoardReportRowDto
                {
                    When = log.CreatedDateTime.ToString("yyyy-MM-dd HH:mm"),
                    AppointmentNumber = visit.AppointmentNumber,
                    PatientName = visit.PatientName,
                    DentistName = visit.DentistName,
                    Date = visit.Date,
                    Time = visit.StartTime,
                    Status = log.ToStatus,
                    Detail = string.IsNullOrWhiteSpace(log.FromStatus) ? log.ToStatus : $"{log.FromStatus} → {log.ToStatus}"
                };
            }).ToList();
        }

        if (report == "blocks")
        {
            var history = await BlockHistoryAsync(branchId, date, ct);
            return history.Select(row => new BoardReportRowDto
            {
                When = row.At,
                Status = row.Kind,
                Detail = row.Summary,
                DentistName = row.ActorName,
                Date = date
            }).ToList();
        }

        IEnumerable<Appointment> rows = report switch
        {
            "noshow" => visits.Where(a => a.Date == date && a.Status == "No Show"),
            "rescheduled" => visits.Where(a => a.Date == date && a.Status == "Rescheduled"),
            "history" => visits.Where(a => string.CompareOrdinal(a.Date, date) <= 0 && (string.IsNullOrWhiteSpace(patientId) || a.PatientId == patientId)),
            "future-patient" => string.IsNullOrWhiteSpace(patientId)
                ? Array.Empty<Appointment>()
                : visits.Where(a => a.PatientId == patientId && string.CompareOrdinal(a.Date, date) > 0 && a.Status != "Cancelled"),
            "future-resource" => visits.Where(a => string.CompareOrdinal(a.Date, date) >= 0 && a.Status != "Cancelled" && (string.IsNullOrWhiteSpace(dentistId) || dentistId == "all" || a.DentistId == dentistId)),
            _ => visits.Where(a => a.Date == date)
        };

        return rows
            .OrderBy(a => a.Date)
            .ThenBy(a => a.StartTime)
            .Take(300)
            .Select(a => new BoardReportRowDto
            {
                When = $"{a.Date} {a.StartTime}",
                AppointmentNumber = a.AppointmentNumber,
                PatientName = a.PatientName,
                DentistName = a.DentistName,
                Date = a.Date,
                Time = a.StartTime,
                Status = a.Status,
                Detail = report == "incident" ? a.AppointmentNumber : $"{a.Type} · {a.Notes}".Trim(' ', '·')
            })
            .ToList();
    }

    public async Task<AppointmentBoardDto> SaveSettingsAsync(BoardSettingsRequest request, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The settings request was empty.");
        }

        Required((request.BranchId, "Clinic"), (request.OpenTime, "Open time"), (request.CloseTime, "Close time"));
        request.WorkingDays ??= [];
        request.Colors ??= [];
        request.VisitColors ??= [];
        request.CategoryColors ??= [];
        var setting = await _db.Set<AppointmentSetting>().FirstOrDefaultAsync(s => s.BranchId == request.BranchId, ct)
            ?? throw new InvalidOperationException("Open the board once so the branch settings exist.");
        if (Minutes(request.CloseTime) <= Minutes(request.OpenTime))
        {
            throw new InvalidOperationException("Close time must be after open time.");
        }

        if (request.WorkingDays.Count > 0 && request.WorkingDays.All(day => !day.IsOpen))
        {
            throw new InvalidOperationException("A location needs at least one open day.");
        }

        foreach (var incoming in request.WorkingDays.Where(day => day.IsOpen))
        {
            var dayOpen = string.IsNullOrWhiteSpace(incoming.OpenTime) ? request.OpenTime : incoming.OpenTime;
            var dayClose = string.IsNullOrWhiteSpace(incoming.CloseTime) ? request.CloseTime : incoming.CloseTime;
            if (Minutes(dayClose) <= Minutes(dayOpen))
            {
                throw new InvalidOperationException("Each open day needs a close time after its open time.");
            }

            if (Minutes(dayOpen) < Minutes(request.OpenTime) || Minutes(dayClose) > Minutes(request.CloseTime))
            {
                throw new InvalidOperationException("A working day's hours must stay inside the location open and close.");
            }
        }

        setting.OpenTime = request.OpenTime;
        setting.CloseTime = request.CloseTime;
        setting.Status = string.Equals(request.Status, "Inactive", StringComparison.OrdinalIgnoreCase) ? "Inactive" : "Active";
        setting.SlotMinutes = request.SlotMinutes is >= 5 and <= 120 && request.SlotMinutes % 5 == 0 ? request.SlotMinutes : 15;
        setting.PatientsPerSlot = request.PatientsPerSlot is >= 1 and <= 15 ? request.PatientsPerSlot : 1;
        setting.CellHeight = request.CellHeight is >= 24 and <= 120 ? request.CellHeight : 32;
        setting.CellWidth = request.CellWidth is >= 80 and <= 280 ? request.CellWidth : 156;
        setting.CellFont = FontName(request.CellFont);
        setting.CellFontSize = request.CellFontSize is >= 9 and <= 18 ? request.CellFontSize : 11;
        setting.HeaderFont = FontName(request.HeaderFont);
        setting.HeaderFontSize = request.HeaderFontSize is >= 9 and <= 18 ? request.HeaderFontSize : 14;
        setting.RefreshSeconds = request.RefreshSeconds is >= 15 and <= 600 ? request.RefreshSeconds : 60;
        setting.BufferMinutes = request.BufferMinutes < 0 ? 0 : request.BufferMinutes;
        setting.CancellationWindowHours = request.CancellationWindowHours < 0 ? 0 : request.CancellationWindowHours;
        setting.MaxAdvanceDays = request.MaxAdvanceDays is >= 1 and <= 730 ? request.MaxAdvanceDays : 90;
        setting.OnlineBookingEnabled = request.OnlineBookingEnabled;
        setting.AllowOverbooking = request.AllowOverbooking;

        var days = await _db.Set<AppointmentSettingWorkingDay>().Where(d => d.BranchId == request.BranchId).ToListAsync(ct);
        foreach (var incoming in request.WorkingDays)
        {
            var day = days.FirstOrDefault(d => d.WorkingDay == incoming.WorkingDay);
            if (day is null)
            {
                continue;
            }

            day.IsOpen = incoming.IsOpen;
            day.OpenTime = string.IsNullOrWhiteSpace(incoming.OpenTime) ? request.OpenTime : incoming.OpenTime;
            day.CloseTime = string.IsNullOrWhiteSpace(incoming.CloseTime) ? request.CloseTime : incoming.CloseTime;
        }

        var colors = await _db.Set<AppointmentSettingStatusColor>().Where(c => c.BranchId == request.BranchId).ToListAsync(ct);
        foreach (var incoming in request.Colors)
        {
            var color = colors.FirstOrDefault(c => c.Status == incoming.Status);
            if (color is not null && !string.IsNullOrWhiteSpace(incoming.ColorCode))
            {
                color.ColorCode = incoming.ColorCode;
            }
        }

        foreach (var incoming in request.VisitColors)
        {
            if (string.IsNullOrWhiteSpace(incoming.ColorCode))
            {
                continue;
            }

            var visit = await _db.Set<AppointmentVisitType>().FirstOrDefaultAsync(v => v.Key == incoming.Status || v.Code == incoming.Status, ct);
            if (visit is not null)
            {
                visit.ColorCode = incoming.ColorCode;
            }
        }

        var categoryRows = await _db.Set<AppointmentSettingVisitTypeColor>().Where(c => c.BranchId == request.BranchId).ToListAsync(ct);
        foreach (var incoming in request.CategoryColors)
        {
            if (string.IsNullOrWhiteSpace(incoming.Status) || string.IsNullOrWhiteSpace(incoming.ColorCode))
            {
                continue;
            }

            if (VisitCategories.All(category => category.Category != incoming.Status))
            {
                continue;
            }

            var row = categoryRows.FirstOrDefault(c => c.Category == incoming.Status);
            if (row is null)
            {
                row = New<AppointmentSettingVisitTypeColor>(item =>
                {
                    item.BranchId = request.BranchId;
                    item.Category = incoming.Status;
                });
                _db.Set<AppointmentSettingVisitTypeColor>().Add(row);
            }

            row.ColorCode = incoming.ColorCode;
        }

        await _db.SaveChangesAsync(ct);
        return await GetBoardAsync(request.BranchId, DateTime.UtcNow.ToString("yyyy-MM-dd"), ct);
    }

    public async Task<BoardResourceDto> SaveResourceAsync(BoardResourceWrite request, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The resource request was empty.");
        }

        request.Departments ??= [];
        request.Shifts ??= [];
        request.VisitTypeIds ??= [];
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new InvalidOperationException("Name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.BranchId))
        {
            throw new InvalidOperationException("Location is required.");
        }

        if (request.Departments.Count == 0 || request.Departments.All(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException("Choose at least one department.");
        }

        if (request.SlotMinutes is < 5 or > 240)
        {
            throw new InvalidOperationException("Time slot must be between 5 and 240 minutes.");
        }

        if (request.PatientsPerSlot < 1)
        {
            throw new InvalidOperationException("Number of patients per slot is required.");
        }

        var resource = string.IsNullOrWhiteSpace(request.Id)
            ? null
            : await _db.Set<AppointmentResource>().FirstOrDefaultAsync(r => r.Key == request.Id, ct);
        if (resource is null)
        {
            resource = New<AppointmentResource>(_ => { });
            var count = await _db.Set<AppointmentResource>().CountAsync(r => r.BranchId == request.BranchId, ct);
            resource.SortOrder = count;
            _db.Set<AppointmentResource>().Add(resource);
        }

        resource.BranchId = request.BranchId;
        resource.Name = request.Name.Trim();
        resource.DentistId = request.DentistId;
        resource.ChairId = request.ChairId;
        resource.Status = request.Status is "On Leave" or "Inactive" ? request.Status : "Active";
        resource.IsOnline = request.IsOnline;
        resource.SlotMinutes = request.SlotMinutes;
        resource.PatientsPerSlot = Math.Min(20, request.PatientsPerSlot);

        var oldDepartments = await _db.Set<AppointmentResourceDepartment>().Where(d => d.ResourceKey == resource.Key).ToListAsync(ct);
        _db.Set<AppointmentResourceDepartment>().RemoveRange(oldDepartments);
        foreach (var name in request.Departments.Select(item => item.Trim()).Where(item => item.Length > 0).Distinct())
        {
            _db.Set<AppointmentResourceDepartment>().Add(New<AppointmentResourceDepartment>(row =>
            {
                row.ResourceKey = resource.Key;
                row.DepartmentName = name;
            }));
        }

        var oldShifts = await _db.Set<AppointmentResourceShift>().Where(s => s.ResourceKey == resource.Key).ToListAsync(ct);
        _db.Set<AppointmentResourceShift>().RemoveRange(oldShifts);
        foreach (var shift in request.Shifts.Where(s => s.WorkDay is >= 0 and <= 6 && Minutes(s.EndTime) > Minutes(s.StartTime)))
        {
            _db.Set<AppointmentResourceShift>().Add(New<AppointmentResourceShift>(row =>
            {
                row.ResourceKey = resource.Key;
                row.WorkDay = shift.WorkDay;
                row.StartTime = shift.StartTime;
                row.EndTime = shift.EndTime;
                row.Status = shift.Status == "Inactive" ? "Inactive" : "Active";
            }));
        }

        var oldVisits = await _db.Set<AppointmentResourceVisitType>().Where(v => v.ResourceKey == resource.Key).ToListAsync(ct);
        _db.Set<AppointmentResourceVisitType>().RemoveRange(oldVisits);
        foreach (var visitId in request.VisitTypeIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct())
        {
            _db.Set<AppointmentResourceVisitType>().Add(New<AppointmentResourceVisitType>(row =>
            {
                row.ResourceKey = resource.Key;
                row.VisitTypeKey = visitId;
            }));
        }

        var provider = await _db.Set<AppointmentBoardProvider>()
            .FirstOrDefaultAsync(p => p.BranchId == request.BranchId && (p.ResourceKey == resource.Key || p.DentistId == request.DentistId), ct);
        if (provider is null && !string.IsNullOrWhiteSpace(request.DentistId))
        {
            var order = await _db.Set<AppointmentBoardProvider>().CountAsync(p => p.BranchId == request.BranchId, ct);
            provider = New<AppointmentBoardProvider>(row =>
            {
                row.BranchId = request.BranchId;
                row.SortOrder = order;
            });
            _db.Set<AppointmentBoardProvider>().Add(provider);
        }

        if (provider is not null)
        {
            provider.ResourceKey = resource.Key;
            provider.DentistId = string.IsNullOrWhiteSpace(request.DentistId) ? provider.DentistId : request.DentistId;
            provider.DisplayName = resource.Name;
            provider.IsVisible = resource.Status != "Inactive";
        }

        await _db.SaveChangesAsync(ct);
        return new BoardResourceDto
        {
            Id = resource.Key,
            Name = resource.Name,
            DentistId = resource.DentistId,
            ChairId = resource.ChairId,
            SlotMinutes = resource.SlotMinutes,
            PatientsPerSlot = resource.PatientsPerSlot,
            Department = request.Departments.First(name => !string.IsNullOrWhiteSpace(name)).Trim(),
            Departments = request.Departments,
            Status = resource.Status,
            IsOnline = resource.IsOnline,
            VisitTypeIds = request.VisitTypeIds
        };
    }

    public async Task<BoardVisitTypeDto> SaveVisitTypeAsync(BoardCatalogRequest request, CancellationToken ct = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Name))
        {
            throw new InvalidOperationException("Visit type name is required.");
        }

        var row = string.IsNullOrWhiteSpace(request.Id)
            ? null
            : await _db.Set<AppointmentVisitType>().FirstOrDefaultAsync(v => v.Key == request.Id, ct);
        if (row is null)
        {
            row = New<AppointmentVisitType>(_ => { });
            _db.Set<AppointmentVisitType>().Add(row);
        }

        row.Name = request.Name.Trim();
        row.Code = string.IsNullOrWhiteSpace(request.Code) ? Initials(row.Name) : request.Code.Trim();
        row.Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category.Trim();
        row.Classification = request.Classification is "FollowUp" or "NoShow" or "Other" ? request.Classification : "New";
        row.DefaultDurationMinutes = request.DefaultDurationMinutes <= 0 ? 30 : request.DefaultDurationMinutes;
        row.ColorCode = string.IsNullOrWhiteSpace(request.ColorCode) ? "#0F766E" : request.ColorCode;
        row.IsActive = true;
        await _db.SaveChangesAsync(ct);
        return new BoardVisitTypeDto
        {
            Id = row.Key,
            Name = row.Name,
            Code = row.Code,
            Category = row.Category,
            Classification = row.Classification,
            DefaultDurationMinutes = row.DefaultDurationMinutes,
            ColorCode = row.ColorCode
        };
    }

    public async Task<BoardReasonDto> SaveReasonAsync(BoardCatalogRequest request, CancellationToken ct = default)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Name))
        {
            throw new InvalidOperationException("Reason name is required.");
        }

        var row = string.IsNullOrWhiteSpace(request.Id)
            ? null
            : await _db.Set<AppointmentReason>().FirstOrDefaultAsync(r => r.Key == request.Id, ct);
        if (row is null)
        {
            row = New<AppointmentReason>(_ => { });
            _db.Set<AppointmentReason>().Add(row);
        }

        row.Name = request.Name.Trim();
        row.Category = string.IsNullOrWhiteSpace(request.Category) ? "Cancel" : request.Category.Trim();
        row.IsActive = true;
        await _db.SaveChangesAsync(ct);
        return new BoardReasonDto { Id = row.Key, Name = row.Name, Category = row.Category };
    }

    public async Task<List<BoardShiftDto>> SaveShiftsAsync(BoardShiftRequest request, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The shift request was empty.");
        }

        Required((request.ResourceId, "Resource"));
        request.Shifts ??= [];
        foreach (var shift in request.Shifts)
        {
            if (shift is null || string.IsNullOrWhiteSpace(shift.StartTime) || string.IsNullOrWhiteSpace(shift.EndTime))
            {
                throw new InvalidOperationException("Each shift needs a start and an end.");
            }
        }

        var existing = await _db.Set<AppointmentResourceShift>().Where(s => s.ResourceKey == request.ResourceId).ToListAsync(ct);
        _db.Set<AppointmentResourceShift>().RemoveRange(existing);
        foreach (var shift in request.Shifts)
        {
            _db.Set<AppointmentResourceShift>().Add(New<AppointmentResourceShift>(row =>
            {
                row.ResourceKey = request.ResourceId;
                row.WorkDay = shift.WorkDay;
                row.StartTime = shift.StartTime;
                row.EndTime = shift.EndTime;
                row.Status = shift.Status == "Inactive" ? "Inactive" : "Active";
            }));
        }

        await _db.SaveChangesAsync(ct);
        return request.Shifts;
    }

    public async Task<BoardSubstitutionDto> SubstituteAsync(BoardSubstitutionRequest request, CancellationToken ct = default)
    {
        if (request is null)
        {
            throw new InvalidOperationException("The substitution request was empty.");
        }

        Required((request.BranchId, "Clinic"), (request.ResourceId, "Resource"), (request.SubstituteResourceId, "Covering resource"), (request.Date, "Date"));
        var row = New<AppointmentResourceSubstitution>(item =>
        {
            item.BranchId = request.BranchId;
            item.ResourceKey = request.ResourceId;
            item.SubstituteResourceKey = request.SubstituteResourceId;
            item.SubstitutionDate = request.Date;
            item.Status = "Active";
        });
        _db.Set<AppointmentResourceSubstitution>().Add(row);
        await _db.SaveChangesAsync(ct);
        return new BoardSubstitutionDto
        {
            Id = row.Key,
            ResourceId = row.ResourceKey,
            SubstituteResourceId = row.SubstituteResourceKey,
            Date = row.SubstitutionDate,
            Status = row.Status
        };
    }

    private async Task ExpandWeeklyAsync(AppointmentDto first, BookBoardAppointmentRequest request, string actor, CancellationToken ct)
    {
        if (!DateOnly.TryParse(request.Date, out var start) || !DateOnly.TryParse(request.RepeatUntil, out var until))
        {
            return;
        }

        var series = New<AppointmentRecurringSeries>(row =>
        {
            row.BranchId = request.BranchId;
            row.PatientId = request.PatientId;
            row.DentistId = request.DentistId;
            row.ChairId = request.ChairId;
            row.VisitType = first.Type;
            row.RecurringType = "Weekly";
            row.StartDate = request.Date;
            row.EndDate = request.RepeatUntil!;
            row.WeekDays = ((int)start.DayOfWeek).ToString();
            row.StartTime = request.StartTime;
            row.DurationMinutes = first.DurationMinutes;
        });
        _db.Set<AppointmentRecurringSeries>().Add(series);
        _db.Set<AppointmentRecurringLink>().Add(New<AppointmentRecurringLink>(row =>
        {
            row.SeriesKey = series.Key;
            row.AppointmentKey = first.Id;
            row.Date = first.Date;
        }));

        var count = 1;
        for (var day = start.AddDays(7); day <= until && count < 26; day = day.AddDays(7))
        {
            var date = day.ToString("yyyy-MM-dd");
            var end = AddMinutes(request.StartTime, first.DurationMinutes);
            await EnsureFreeAsync(request.BranchId, request.DentistId, request.ChairId, date, request.StartTime, end, null, null, ct);
            var created = await _clinic.CreateAppointmentAsync(new AppointmentDto
            {
                PatientId = first.PatientId,
                PatientName = first.PatientName,
                PatientPhone = first.PatientPhone,
                DentistId = first.DentistId,
                DentistName = first.DentistName,
                BranchId = request.BranchId,
                ChairId = request.ChairId,
                Date = date,
                StartTime = request.StartTime,
                EndTime = end,
                DurationMinutes = first.DurationMinutes,
                Type = first.Type,
                Status = "Scheduled",
                Priority = first.Priority,
                Notes = first.Notes
            }, actor, ct);
            await AttachScheduleAsync(created, request.ChairId, "Appointment", ct);
            await WriteStatusAsync(created.Id, "", "Scheduled", null, actor, "Weekly series", ct);
            _db.Set<AppointmentRecurringLink>().Add(New<AppointmentRecurringLink>(row =>
            {
                row.SeriesKey = series.Key;
                row.AppointmentKey = created.Id;
                row.Date = date;
            }));
            count++;
        }

        series.OccurrenceCount = count;
    }

    private async Task AttachScheduleAsync(AppointmentDto appointment, string chairId, string scheduleType, CancellationToken ct)
    {
        var resource = await _db.Set<AppointmentResource>()
            .FirstOrDefaultAsync(r => r.BranchId == appointment.BranchId && (r.DentistId == appointment.DentistId || r.ChairId == chairId), ct);
        _db.Set<AppointmentSchedule>().Add(New<AppointmentSchedule>(row =>
        {
            row.BranchId = appointment.BranchId;
            row.ResourceKey = resource?.Key ?? string.Empty;
            row.AppointmentKey = appointment.Id;
            row.Date = appointment.Date;
            row.StartTime = appointment.StartTime;
            row.EndTime = appointment.EndTime;
            row.Status = appointment.Status;
            row.ScheduleType = scheduleType;
            row.DurationMinutes = appointment.DurationMinutes;
            row.Note = appointment.Notes;
        }));
    }

    private async Task WriteStatusAsync(string appointmentKey, string from, string to, string? reason, string actor, string? note, CancellationToken ct)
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
            row.Note = note;
        }));
        await Task.CompletedTask;
    }

    private async Task EnsureFreeAsync(string branchId, string dentistId, string chairId, string date, string start, string end, string? ignoreKey, string? ignoreBlockKey, CancellationToken ct)
    {
        var visits = await _db.Appointments
            .Where(a => a.BranchId == branchId && a.Date == date && a.Key != ignoreKey && a.Status != "Cancelled" && a.Status != "No Show")
            .ToListAsync(ct);
        var setting = await _db.Set<AppointmentSetting>().FirstOrDefaultAsync(s => s.BranchId == branchId, ct);
        if (string.Equals(setting?.Status, "Inactive", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Appointment setup for this location is inactive.");
        }

        var advance = setting?.MaxAdvanceDays is >= 1 and <= 730 ? setting.MaxAdvanceDays : 90;
        if (DateOnly.TryParse(date, out var day) && day > DateOnly.FromDateTime(DateTime.Today).AddDays(advance))
        {
            throw new InvalidOperationException($"Bookings can be made up to {advance} days ahead.");
        }

        var workingDay = await _db.Set<AppointmentSettingWorkingDay>()
            .FirstOrDefaultAsync(item => item.BranchId == branchId && item.WorkingDay == DayOfWeekNumber(date), ct);
        if (workingDay is { IsOpen: false })
        {
            throw new InvalidOperationException("This location is closed that day.");
        }

        if (workingDay is { IsOpen: true })
        {
            var dayOpen = string.IsNullOrWhiteSpace(workingDay.OpenTime) ? setting?.OpenTime ?? "08:00" : workingDay.OpenTime;
            var dayClose = string.IsNullOrWhiteSpace(workingDay.CloseTime) ? setting?.CloseTime ?? "20:00" : workingDay.CloseTime;
            if (Minutes(start) < Minutes(dayOpen) || Minutes(end) > Minutes(dayClose))
            {
                throw new InvalidOperationException("That time is outside this location's hours.");
            }
        }

        var resource = await _db.Set<AppointmentResource>().FirstOrDefaultAsync(r => r.BranchId == branchId && r.DentistId == dentistId, ct);
        var seats = resource?.PatientsPerSlot is >= 1 and <= 20 ? resource.PatientsPerSlot : (setting?.PatientsPerSlot is >= 1 and <= 15 ? setting.PatientsPerSlot : 1);
        var slot = setting?.SlotMinutes is >= 5 and <= 120 ? setting.SlotMinutes : 15;
        var overlapping = visits.Where(a => a.DentistId == dentistId && SameSlot(start, a.StartTime, slot)).ToList();
        if (setting?.AllowOverbooking != true && overlapping.Count >= seats)
        {
            throw new InvalidOperationException(seats > 1
                ? $"That dentist already has {seats} patients in this time."
                : "That dentist already has a patient in this time.");
        }

        if (!string.IsNullOrWhiteSpace(chairId) && visits.Any(a => a.ChairId == chairId && SameSlot(start, a.StartTime, slot)))
        {
            throw new InvalidOperationException("That chair is already booked in this time.");
        }

        var blocks = await _db.Set<AppointmentBlock>()
            .Where(b => b.BranchId == branchId && b.Date == date && b.DentistId == dentistId)
            .ToListAsync(ct);
        if (blocks.Any(b => b.Key != ignoreBlockKey && Overlaps(start, end, b.StartTime, b.EndTime)))
        {
            throw new InvalidOperationException("That time is blocked.");
        }
    }

    private async Task EnsureDefaultsAsync(string branchId, CancellationToken ct)
    {
        if (!await _db.Set<AppointmentVisitType>().AnyAsync(ct))
        {
            var types = new (string Name, string Code, string Category, int Minutes, string Color)[]
            {
                ("Consultation", "CON", "Diagnostic", 30, "#0F766E"),
                ("Routine checkup", "CHK", "Diagnostic", 30, "#0369A1"),
                ("Scaling", "SCL", "Hygiene", 45, "#15803D"),
                ("Filling", "FIL", "Restorative", 45, "#B45309"),
                ("Root canal", "RCT", "Endodontics", 60, "#7C3AED"),
                ("Extraction", "EXT", "Surgery", 30, "#BE123C"),
                ("Crown preparation", "CRN", "Prosthodontics", 60, "#A16207"),
                ("Emergency", "EMG", "Emergency", 30, "#DC2626"),
                ("Follow-up", "FU", "Diagnostic", 30, "#0369A1")
            };
            foreach (var type in types)
            {
                _db.Set<AppointmentVisitType>().Add(New<AppointmentVisitType>(row =>
                {
                    row.Name = type.Name;
                    row.Code = type.Code;
                    row.Category = type.Category;
                    row.Classification = type.Code == "FU" ? "FollowUp" : "New";
                    row.DefaultDurationMinutes = type.Minutes;
                    row.ColorCode = type.Color;
                }));
            }
        }

        if (!await _db.Set<AppointmentVisitType>().AnyAsync(v => v.Classification == "FollowUp" || v.Name == "Follow-up", ct))
        {
            _db.Set<AppointmentVisitType>().Add(New<AppointmentVisitType>(row =>
            {
                row.Name = "Follow-up";
                row.Code = "FU";
                row.Category = "Diagnostic";
                row.Classification = "FollowUp";
                row.DefaultDurationMinutes = 30;
                row.ColorCode = "#0369A1";
            }));
        }

        if (!await _db.Set<AppointmentReason>().AnyAsync(ct))
        {
            foreach (var reason in new (string Name, string Category)[]
            {
                ("Patient request", "Cancel"),
                ("No answer", "NoShow"),
                ("Running late", "Reschedule"),
                ("Dentist unavailable", "Block"),
                ("Lunch", "Block"),
                ("Chair maintenance", "Block"),
                ("Meeting", "Block")
            })
            {
                _db.Set<AppointmentReason>().Add(New<AppointmentReason>(row =>
                {
                    row.Name = reason.Name;
                    row.Category = reason.Category;
                }));
            }
        }

        if (!await _db.Set<AppointmentStatusColor>().AnyAsync(ct))
        {
            foreach (var color in DefaultColors)
            {
                _db.Set<AppointmentStatusColor>().Add(New<AppointmentStatusColor>(row =>
                {
                    row.Status = color.Status;
                    row.ColorCode = color.Color;
                }));
            }
        }

        if (!await _db.Set<AppointmentSetting>().AnyAsync(s => s.BranchId == branchId, ct))
        {
            _db.Set<AppointmentSetting>().Add(New<AppointmentSetting>(row => row.BranchId = branchId));
            for (var day = 0; day <= 6; day++)
            {
                var open = day is not 0;
                _db.Set<AppointmentSettingWorkingDay>().Add(New<AppointmentSettingWorkingDay>(row =>
                {
                    row.BranchId = branchId;
                    row.WorkingDay = day;
                    row.IsOpen = open;
                    row.OpenTime = day == 6 ? "09:00" : "08:00";
                    row.CloseTime = day == 6 ? "13:00" : "20:00";
                }));
            }

            foreach (var color in DefaultColors)
            {
                _db.Set<AppointmentSettingStatusColor>().Add(New<AppointmentSettingStatusColor>(row =>
                {
                    row.BranchId = branchId;
                    row.Status = color.Status;
                    row.ColorCode = color.Color;
                }));
            }
        }

        var storedCategories = await _db.Set<AppointmentSettingVisitTypeColor>().Where(c => c.BranchId == branchId).Select(c => c.Category).ToListAsync(ct);
        foreach (var category in VisitCategories.Where(item => !storedCategories.Contains(item.Category)))
        {
            _db.Set<AppointmentSettingVisitTypeColor>().Add(New<AppointmentSettingVisitTypeColor>(row =>
            {
                row.BranchId = branchId;
                row.Category = category.Category;
                row.ColorCode = category.Color;
            }));
        }

        if (!await _db.Set<AppointmentResource>().AnyAsync(r => r.BranchId == branchId, ct))
        {
            var chairs = await _db.Chairs.Where(c => c.BranchId == branchId).OrderBy(c => c.Name).ToListAsync(ct);
            var dentists = await _db.Users
                .Where(u => u.BranchId == branchId && (u.Role == "Dentist" || u.Role == "Dental Surgeon" || u.Role == "Clinic Owner"))
                .OrderBy(u => u.Name)
                .ToListAsync(ct);
            var order = 0;
            foreach (var chair in chairs)
            {
                var dentist = dentists.ElementAtOrDefault(order) ?? dentists.FirstOrDefault();
                var resource = New<AppointmentResource>(row =>
                {
                    row.BranchId = branchId;
                    row.Name = chair.Name;
                    row.ChairId = chair.Key;
                    row.DentistId = dentist?.Key ?? string.Empty;
                    row.SortOrder = order;
                });
                _db.Set<AppointmentResource>().Add(resource);
                _db.Set<AppointmentResourceDepartment>().Add(New<AppointmentResourceDepartment>(row =>
                {
                    row.ResourceKey = resource.Key;
                    row.DepartmentName = "Dental";
                }));
                for (var day = 1; day <= 6; day++)
                {
                    _db.Set<AppointmentResourceShift>().Add(New<AppointmentResourceShift>(row =>
                    {
                        row.ResourceKey = resource.Key;
                        row.WorkDay = day;
                        row.StartTime = day == 6 ? "09:00" : "08:00";
                        row.EndTime = day == 6 ? "13:00" : "20:00";
                    }));
                }

                if (dentist is not null && !await _db.Set<AppointmentBoardProvider>().AnyAsync(p => p.BranchId == branchId && p.DentistId == dentist.Key, ct))
                {
                    _db.Set<AppointmentBoardProvider>().Add(New<AppointmentBoardProvider>(row =>
                    {
                        row.BranchId = branchId;
                        row.DentistId = dentist.Key;
                        row.ResourceKey = resource.Key;
                        row.DisplayName = dentist.Name;
                        row.SortOrder = order;
                    }));
                }

                order++;
            }

            foreach (var dentist in dentists.Where(d => !_db.Set<AppointmentBoardProvider>().Local.Any(p => p.DentistId == d.Key)))
            {
                if (await _db.Set<AppointmentBoardProvider>().AnyAsync(p => p.BranchId == branchId && p.DentistId == dentist.Key, ct))
                {
                    continue;
                }

                _db.Set<AppointmentBoardProvider>().Add(New<AppointmentBoardProvider>(row =>
                {
                    row.BranchId = branchId;
                    row.DentistId = dentist.Key;
                    row.DisplayName = dentist.Name;
                    row.SortOrder = order++;
                }));
            }
        }

        await _db.SaveChangesAsync(ct);
    }

    private static BoardBlockDto MapBlock(AppointmentBlock block) => new()
    {
        Id = block.Key,
        DentistId = block.DentistId,
        ChairId = block.ChairId,
        Date = block.Date,
        StartTime = block.StartTime,
        EndTime = block.EndTime,
        Reason = block.ReasonName,
        Note = block.Note
    };

    private static AppointmentDto MapAppointment(Appointment appointment) => new()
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

    private static T New<T>(Action<T> fill) where T : BaseEntity, new()
    {
        var row = new T();
        row.EnsureCreateDefaults();
        fill(row);
        return row;
    }

    private static readonly string[] AppointmentStatuses = ["Scheduled", "Confirmed", "Rescheduled", "Checked In", "In Chair", "Completed", "Cancelled", "No Show"];

    private static void Required(params (string? Value, string Label)[] fields)
    {
        foreach (var (value, label) in fields)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"{label} is required.");
            }
        }
    }

    private static string FontName(string? value)
    {
        var name = (value ?? string.Empty).Trim();
        return name.Length is 0 or > 50 ? "Segoe UI" : name;
    }

    private static int DayOfWeekNumber(string date) =>
        DateOnly.TryParse(date, out var day) ? (int)day.DayOfWeek : 0;

    private static int Minutes(string value)
    {
        var parts = (value ?? "00:00").Split(':');
        var hours = parts.Length > 0 && int.TryParse(parts[0], out var h) ? h : 0;
        var minutes = parts.Length > 1 && int.TryParse(parts[1], out var m) ? m : 0;
        return hours * 60 + minutes;
    }

    private static string AddMinutes(string start, int duration)
    {
        var total = Minutes(start) + duration;
        return $"{total / 60 % 24:00}:{total % 60:00}";
    }

    private static bool Overlaps(string start, string end, string otherStart, string otherEnd) =>
        Minutes(start) < Minutes(otherEnd) && Minutes(otherStart) < Minutes(end);

    private static bool SameSlot(string start, string otherStart, int slotMinutes)
    {
        var slot = slotMinutes < 5 ? 15 : slotMinutes;
        return Minutes(start) / slot == Minutes(otherStart) / slot;
    }

    private static string Initials(string name)
    {
        var letters = new string(name.Where(char.IsLetter).Take(3).ToArray()).ToUpperInvariant();
        return string.IsNullOrWhiteSpace(letters) ? "VIS" : letters;
    }
}
