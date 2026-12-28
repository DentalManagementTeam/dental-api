using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>Visit types that can be booked on the appointment board.</summary>
[Table("AppointmentVisitType")]
public class AppointmentVisitType : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    /// <summary>New opens a case. FollowUp reuses the open case. NoShow creates neither.</summary>
    public string Classification { get; set; } = "New";
    public int DefaultDurationMinutes { get; set; } = 30;
    public string ColorCode { get; set; } = "#0F766E";
    public bool IsActive { get; set; } = true;
}

/// <summary>Reasons for cancel, no-show, reschedule, and time blocks.</summary>
[Table("AppointmentReason")]
public class AppointmentReason : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Cancel";
    public bool IsActive { get; set; } = true;
}

/// <summary>A repeating series. Each generated visit is linked from AppointmentRecurrings.</summary>
[Table("AppointmentRecurring")]
public class AppointmentRecurringSeries : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string VisitType { get; set; } = string.Empty;
    public string RecurringType { get; set; } = "Weekly";
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public string WeekDays { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 30;
    public int OccurrenceCount { get; set; }
}

/// <summary>One generated visit that belongs to a series.</summary>
[Table("AppointmentRecurrings")]
public class AppointmentRecurringLink : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string SeriesKey { get; set; } = string.Empty;
    public string AppointmentKey { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}

/// <summary>A bookable column: a dentist, a chair, or both.</summary>
[Table("AppointmentResources")]
public class AppointmentResource : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public int SlotMinutes { get; set; } = 30;
    public int PatientsPerSlot { get; set; } = 1;
    public string WorkingDays { get; set; } = "1,2,3,4,5,6";
    public bool IsOnline { get; set; }
    public string Status { get; set; } = "Active";
    public int SortOrder { get; set; }
}

[Table("AppointmentResourceDepartments")]
public class AppointmentResourceDepartment : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string ResourceKey { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = "Dental";
}

[Table("AppointmentResourceShifts")]
public class AppointmentResourceShift : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string ResourceKey { get; set; } = string.Empty;
    public int WorkDay { get; set; }
    public string StartTime { get; set; } = "08:00";
    public string EndTime { get; set; } = "20:00";
    public string Status { get; set; } = "Active";
}

[Table("AppointmentResourceSubstitutions")]
public class AppointmentResourceSubstitution : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string ResourceKey { get; set; } = string.Empty;
    public string SubstituteResourceKey { get; set; } = string.Empty;
    public string SubstitutionDate { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public string? RemovedAt { get; set; }
}

/// <summary>Legacy block row: one blocked stretch for a dentist.</summary>
[Table("AppointmentBlock")]
public class AppointmentBlockHeader : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string BlockDate { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Note { get; set; }
}

/// <summary>Board block, including the resource and optional series.</summary>
[Table("AppointmentBlocks")]
public class AppointmentBlock : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string ResourceKey { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string ReasonKey { get; set; } = string.Empty;
    public string ReasonName { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string? RecurringKey { get; set; }
}

[Table("AppointmentBlockLog")]
public class AppointmentBlockLog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BlockKey { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string? Note { get; set; }
}

[Table("AppointmentProcedure")]
public class AppointmentProcedure : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string AppointmentKey { get; set; } = string.Empty;
    public string ProcedureCode { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string? ToothNumber { get; set; }
    public int DurationMinutes { get; set; }
}

/// <summary>When a reminder should be sent for a visit.</summary>
[Table("AppointmentReminder")]
public class AppointmentReminderRule : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string AppointmentKey { get; set; } = string.Empty;
    public string Channel { get; set; } = "InApp";
    public int MinutesBefore { get; set; } = 60;
}

/// <summary>Each reminder attempt.</summary>
[Table("AppointmentReminders")]
public class AppointmentReminderSend : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string AppointmentKey { get; set; } = string.Empty;
    public string Channel { get; set; } = "InApp";
    public string ExecutionTime { get; set; } = string.Empty;
    public string? SentAt { get; set; }
    public string Status { get; set; } = "Queued";
    public string Message { get; set; } = string.Empty;
}

[Table("AppointmentSchedules")]
public class AppointmentSchedule : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string ResourceKey { get; set; } = string.Empty;
    public string AppointmentKey { get; set; } = string.Empty;
    public string? BlockKey { get; set; }
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public string ScheduleType { get; set; } = "Appointment";
    public int DurationMinutes { get; set; }
    public string? Note { get; set; }
}

[Table("AppointmentSettings")]
public class AppointmentSetting : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string OpenTime { get; set; } = "08:00";
    public string CloseTime { get; set; } = "20:00";
    public string Status { get; set; } = "Active";
    public int SlotMinutes { get; set; } = 30;
    public int PatientsPerSlot { get; set; } = 1;
    public int CellHeight { get; set; } = 48;
    public int CellWidth { get; set; } = 156;
    public string CellFont { get; set; } = "Segoe UI";
    public int CellFontSize { get; set; } = 11;
    public string HeaderFont { get; set; } = "Segoe UI";
    public int HeaderFontSize { get; set; } = 14;
    public int RefreshSeconds { get; set; } = 60;
    public int BufferMinutes { get; set; }
    public int CancellationWindowHours { get; set; } = 4;
    public int MaxAdvanceDays { get; set; } = 90;
    public bool OnlineBookingEnabled { get; set; }
    public bool AllowOverbooking { get; set; }
}

[Table("AppointmentStatusColor")]
public class AppointmentStatusColor : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string Status { get; set; } = string.Empty;
    public string ColorCode { get; set; } = "#FF92CC";
}

[Table("AppointmentSettingStatusColors")]
public class AppointmentSettingStatusColor : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ColorCode { get; set; } = "#FF92CC";
}

[Table("AppointmentSettingVisitTypeCategoryColors")]
public class AppointmentSettingVisitTypeColor : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ColorCode { get; set; } = "#0F766E";
}

[Table("AppointmentSettingWorkingDays")]
public class AppointmentSettingWorkingDay : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public int WorkingDay { get; set; }
    public bool IsOpen { get; set; } = true;
    public string OpenTime { get; set; } = "08:00";
    public string CloseTime { get; set; } = "20:00";
}

[Table("AppointmentStatusChangeLogs")]
public class AppointmentStatusChangeLog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string AppointmentKey { get; set; } = string.Empty;
    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string ActorName { get; set; } = string.Empty;
}

[Table("AppointmentStatusLog")]
public class AppointmentStatusLog : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string AppointmentKey { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string? Note { get; set; }
}

/// <summary>Which dentist columns appear on a branch board, and in what order.</summary>
[Table("AppointmentBoardProvider")]
public class AppointmentBoardProvider : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ResourceKey { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
}

/// <summary>Visit types this resource is allowed to book.</summary>
[Table("AppointmentResourceVisitTypes")]
public class AppointmentResourceVisitType : BaseEntity
{
    public string Key { get; set; } = Guid.NewGuid().ToString("N");
    public string ResourceKey { get; set; } = string.Empty;
    public string VisitTypeKey { get; set; } = string.Empty;
}
