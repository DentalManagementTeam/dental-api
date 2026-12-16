namespace DMS.Application.Features.Departments;

public interface IDepartmentAdminService
{
    Task<DepartmentPageDto> SearchAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<DepartmentDetailDto?> GetAsync(int id, CancellationToken ct = default);
    Task<List<DepartmentListDto>> LookupAsync(CancellationToken ct = default);
    Task<DepartmentVisitsDto> VisitTypesAsync(CancellationToken ct = default);
    Task<DepartmentDetailDto> SaveAsync(DepartmentDetailDto dto, CancellationToken ct = default);
}

public class DepartmentPageDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public List<DepartmentListDto> Data { get; set; } = new();
}

public class DepartmentListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public int RecordStatusId { get; set; }
}

public class VisitTypeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class DepartmentVisitsDto
{
    public List<VisitTypeDto> Practice { get; set; } = new();
    public List<VisitTypeDto> Appointment { get; set; } = new();
}

public class DepartmentDetailDto : DepartmentListDto
{
    public List<VisitTypeDto> PracticeVisitTypes { get; set; } = new();
    public List<VisitTypeDto> AppointmentVisitTypes { get; set; } = new();
}
