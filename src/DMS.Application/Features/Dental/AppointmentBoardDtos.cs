namespace DMS.Application.Features.Dental;

public class AppointmentBoardDto
{
    public string BranchId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string OpenTime { get; set; } = "08:00";
    public string CloseTime { get; set; } = "20:00";
    public string SettingStatus { get; set; } = "Active";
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
    public bool IsOpen { get; set; } = true;
    public List<BoardProviderDto> Providers { get; set; } = new();
    public List<BoardBlockDto> Blocks { get; set; } = new();
    public List<BoardVisitTypeDto> VisitTypes { get; set; } = new();
    public List<BoardReasonDto> Reasons { get; set; } = new();
    public List<BoardColorDto> Colors { get; set; } = new();
    public List<BoardColorDto> CategoryColors { get; set; } = new();
    public List<BoardResourceDto> Resources { get; set; } = new();
    public List<BoardShiftDto> Shifts { get; set; } = new();
    public List<BoardSubstitutionDto> Substitutions { get; set; } = new();
    public List<BoardWorkingDayDto> WorkingDays { get; set; } = new();
}

public class BoardProviderDto
{
    public string Id { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ResourceKey { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int PatientsPerSlot { get; set; } = 1;
    public int SlotMinutes { get; set; } = 30;
    public string Status { get; set; } = "Active";
    public bool IsOnline { get; set; }
}

public class BoardBlockDto
{
    public string Id { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public class BoardVisitTypeDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Classification { get; set; } = "New";
    public int DefaultDurationMinutes { get; set; }
    public string ColorCode { get; set; } = string.Empty;
}

public class BoardReasonDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class BoardColorDto
{
    public string Status { get; set; } = string.Empty;
    public string ColorCode { get; set; } = string.Empty;
}

public class BoardResourceDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public int SlotMinutes { get; set; }
    public int PatientsPerSlot { get; set; } = 1;
    public string Department { get; set; } = "Dental";
    public List<string> Departments { get; set; } = new();
    public string Status { get; set; } = "Active";
    public bool IsOnline { get; set; }
    public List<string> VisitTypeIds { get; set; } = new();
}

public class BoardShiftDto
{
    public string ResourceId { get; set; } = string.Empty;
    public int WorkDay { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
}

public class BoardSubstitutionDto
{
    public string Id { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public string SubstituteResourceId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class BoardWorkingDayDto
{
    public int WorkingDay { get; set; }
    public bool IsOpen { get; set; }
    public string OpenTime { get; set; } = string.Empty;
    public string CloseTime { get; set; } = string.Empty;
}

public class BoardHistoryDto
{
    public string At { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
}

public class PatientVisitEdgeDto
{
    public string? PreviousAppointmentId { get; set; }
    public string? PreviousDate { get; set; }
    public string? PreviousTime { get; set; }
    public string? NextAppointmentId { get; set; }
    public string? NextDate { get; set; }
    public string? NextTime { get; set; }
}

public class BookBoardAppointmentRequest
{
    public string BranchId { get; set; } = string.Empty;
    public string PatientId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 30;
    public string VisitType { get; set; } = string.Empty;
    public string Priority { get; set; } = "Routine";
    public string? Notes { get; set; }
    public string? ProcedureName { get; set; }
    public string? ProcedureCode { get; set; }
    public string? ToothNumber { get; set; }
    public bool RepeatWeekly { get; set; }
    public string? RepeatUntil { get; set; }
}

public class RescheduleBoardRequest
{
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? VisitType { get; set; }
    public string? Notes { get; set; }
    public string? Priority { get; set; }
}

public class BoardStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string? ChiefComplaint { get; set; }
    public string? IncidentId { get; set; }
    public bool NewCase { get; set; }
}

public class BoardBlockRequest
{
    public string BranchId { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 30;
    public string Reason { get; set; } = string.Empty;
    public string? Note { get; set; }
    public bool RepeatWeekly { get; set; }
    public string? RepeatUntil { get; set; }
}

public class BoardReportRowDto
{
    public string When { get; set; } = string.Empty;
    public string AppointmentNumber { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DentistName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
}

public class BoardSettingsRequest
{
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
    public List<BoardWorkingDayDto> WorkingDays { get; set; } = new();
    public List<BoardColorDto> Colors { get; set; } = new();
    public List<BoardColorDto> VisitColors { get; set; } = new();
    public List<BoardColorDto> CategoryColors { get; set; } = new();
}

public class BoardResourceWrite
{
    public string? Id { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DentistId { get; set; } = string.Empty;
    public string ChairId { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public bool IsOnline { get; set; }
    public int SlotMinutes { get; set; } = 30;
    public int PatientsPerSlot { get; set; } = 1;
    public List<string> Departments { get; set; } = new();
    public List<BoardShiftDto> Shifts { get; set; } = new();
    public List<string> VisitTypeIds { get; set; } = new();
}

public class BoardCatalogRequest
{
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Classification { get; set; }
    public string? Code { get; set; }
    public int DefaultDurationMinutes { get; set; } = 30;
    public string? ColorCode { get; set; }
}

public class BoardShiftRequest
{
    public string ResourceId { get; set; } = string.Empty;
    public List<BoardShiftDto> Shifts { get; set; } = new();
}

public class BoardSubstitutionRequest
{
    public string BranchId { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public string SubstituteResourceId { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}

public interface IAppointmentBoardService
{
    Task<AppointmentBoardDto> GetBoardAsync(string branchId, string date, CancellationToken ct = default);
    Task<List<BoardBlockDto>> GetBlocksAsync(string branchId, string from, string to, string? dentistId, CancellationToken ct = default);
    Task<AppointmentDto> BookAsync(BookBoardAppointmentRequest request, string actor, CancellationToken ct = default);
    Task<AppointmentDto> ChangeStatusAsync(string appointmentKey, BoardStatusRequest request, string actor, CancellationToken ct = default);
    Task<AppointmentDto> RescheduleAsync(string appointmentKey, RescheduleBoardRequest request, string actor, CancellationToken ct = default);
    Task<bool> RemindAsync(string appointmentKey, string actor, CancellationToken ct = default);
    Task<BoardBlockDto> BlockAsync(BoardBlockRequest request, string actor, CancellationToken ct = default);
    Task<BoardBlockDto> UpdateBlockAsync(string blockKey, BoardBlockRequest request, string actor, CancellationToken ct = default);
    Task<bool> RemoveBlockAsync(string blockKey, string actor, CancellationToken ct = default);
    Task<List<BoardReportRowDto>> ReportAsync(string branchId, string date, string kind, string? dentistId, string? patientId, CancellationToken ct = default);
    Task<List<BoardHistoryDto>> HistoryAsync(string appointmentKey, CancellationToken ct = default);
    Task<List<BoardHistoryDto>> BlockHistoryAsync(string branchId, string date, CancellationToken ct = default);
    Task<PatientVisitEdgeDto> PatientEdgesAsync(string patientKey, string date, CancellationToken ct = default);
    Task<AppointmentBoardDto> SaveSettingsAsync(BoardSettingsRequest request, CancellationToken ct = default);
    Task<BoardVisitTypeDto> SaveVisitTypeAsync(BoardCatalogRequest request, CancellationToken ct = default);
    Task<BoardReasonDto> SaveReasonAsync(BoardCatalogRequest request, CancellationToken ct = default);
    Task<List<BoardShiftDto>> SaveShiftsAsync(BoardShiftRequest request, CancellationToken ct = default);
    Task<BoardResourceDto> SaveResourceAsync(BoardResourceWrite request, CancellationToken ct = default);
    Task<BoardSubstitutionDto> SubstituteAsync(BoardSubstitutionRequest request, CancellationToken ct = default);
}
