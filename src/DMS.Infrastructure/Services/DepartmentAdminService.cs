using DMS.Application.Common.Exceptions;
using DMS.Application.Features.Departments;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class DepartmentAdminService : IDepartmentAdminService
{
    private readonly ApplicationDbContext _db;
    public DepartmentAdminService(ApplicationDbContext db) => _db = db;

    public async Task<DepartmentPageDto> SearchAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size) = Page(page, pageSize);
        var text = searchText?.Trim();
        var query = _db.Set<ClinicDepartment>().Where(x => text == null || text == "" || x.Name.Contains(text) || x.Abbreviation.Contains(text));
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * size).Take(size).ToListAsync(ct);
        return new DepartmentPageDto { Page = pageNumber, PageSize = size, TotalRecords = total, Data = rows.Select(MapList).ToList() };
    }

    public async Task<DepartmentDetailDto?> GetAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<ClinicDepartment>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return null;
        var links = await Links(id, ct);
        return Map(row, links.practice, links.appointment);
    }

    public async Task<List<DepartmentListDto>> LookupAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await _db.Set<ClinicDepartment>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Name)
            .Select(x => new DepartmentListDto { Id = x.Id, Name = x.Name, Abbreviation = x.Abbreviation, RecordStatusId = x.RecordStatusId }).ToListAsync(ct);
    }

    public async Task<DepartmentVisitsDto> VisitTypesAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var rows = await _db.Set<DentalVisitType>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Code).ToListAsync(ct);
        return new DepartmentVisitsDto
        {
            Practice = rows.Where(x => x.Kind == 1).Select(MapVisit).ToList(),
            Appointment = rows.Where(x => x.Kind == 2).Select(MapVisit).ToList(),
        };
    }

    public async Task<DepartmentDetailDto> SaveAsync(DepartmentDetailDto dto, CancellationToken ct = default)
    {
        var name = dto.Name?.Trim() ?? "";
        var abbreviation = dto.Abbreviation?.Trim().ToUpperInvariant() ?? "";
        if (name.Length == 0) Fail("name", "Name is required.");
        if (name.Length > 100) Fail("name", "Name allowed maximum 100 characters.");
        if (abbreviation.Length == 0) Fail("abbreviation", "Abbreviation is required.");
        if (abbreviation.Length > 6) Fail("abbreviation", "Abbreviation allowed maximum 6 characters.");
        var names = await _db.Set<ClinicDepartment>().Where(x => x.Id != dto.Id).Select(x => new { x.Name, x.Abbreviation }).ToListAsync(ct);
        if (names.Any(x => string.Equals(x.Name.Trim(), name, StringComparison.OrdinalIgnoreCase))) Fail("name", "Name already exists.");
        if (names.Any(x => string.Equals(x.Abbreviation.Trim(), abbreviation, StringComparison.OrdinalIgnoreCase))) Fail("abbreviation", "Abbreviation already exists.");
        var practiceIds = dto.PracticeVisitTypes.Select(x => x.Id).Distinct().ToList();
        var appointmentIds = dto.AppointmentVisitTypes.Select(x => x.Id).Distinct().ToList();
        var practice = await _db.Set<DentalVisitType>().Where(x => practiceIds.Contains(x.Id) && x.Kind == 1).ToListAsync(ct);
        var appointment = await _db.Set<DentalVisitType>().Where(x => appointmentIds.Contains(x.Id) && x.Kind == 2).ToListAsync(ct);
        if (practice.Count != practiceIds.Count) Fail("practiceVisitTypes", "Choose a practice visit type from the list.");
        if (appointment.Count != appointmentIds.Count) Fail("appointmentVisitTypes", "Choose an appointment visit type from the list.");
        ClinicDepartment row;
        if (dto.Id > 0)
        {
            row = await _db.Set<ClinicDepartment>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) ?? throw new NotFoundException("Department", dto.Id);
        }
        else
        {
            row = new ClinicDepartment();
            _db.Set<ClinicDepartment>().Add(row);
        }
        row.Name = name;
        row.Abbreviation = abbreviation;
        row.RecordStatusId = dto.RecordStatusId == 2 ? 2 : 1;
        await _db.SaveChangesAsync(ct);
        await ReplaceLinks(row.Id, 1, practiceIds, ct);
        await ReplaceLinks(row.Id, 2, appointmentIds, ct);
        return Map(row, practice.Select(MapVisit).ToList(), appointment.Select(MapVisit).ToList());
    }

    private async Task ReplaceLinks(int departmentId, int kind, List<int> wanted, CancellationToken ct)
    {
        var rows = await _db.Set<ClinicDepartmentVisit>().Where(x => x.ClinicDepartmentId == departmentId && x.Kind == kind).ToListAsync(ct);
        foreach (var row in rows.Where(x => !wanted.Contains(x.DentalVisitTypeId))) row.IsDeleted = true;
        foreach (var id in wanted.Where(id => rows.All(x => x.DentalVisitTypeId != id)))
            _db.Set<ClinicDepartmentVisit>().Add(new ClinicDepartmentVisit { ClinicDepartmentId = departmentId, DentalVisitTypeId = id, Kind = kind });
        await _db.SaveChangesAsync(ct);
    }

    private async Task<(List<VisitTypeDto> practice, List<VisitTypeDto> appointment)> Links(int id, CancellationToken ct)
    {
        var links = await _db.Set<ClinicDepartmentVisit>().Where(x => x.ClinicDepartmentId == id).ToListAsync(ct);
        var typeIds = links.Select(x => x.DentalVisitTypeId).Distinct().ToList();
        var types = await _db.Set<DentalVisitType>().Where(x => typeIds.Contains(x.Id)).ToListAsync(ct);
        List<VisitTypeDto> Pick(int kind) => links.Where(x => x.Kind == kind).Select(x => types.FirstOrDefault(type => type.Id == x.DentalVisitTypeId)).Where(x => x != null).Select(x => MapVisit(x!)).ToList();
        return (Pick(1), Pick(2));
    }

    private async Task EnsureSeedAsync(CancellationToken ct)
    {
        if (!await _db.Set<DentalVisitType>().AnyAsync(ct))
        {
            _db.Set<DentalVisitType>().AddRange(
                Visit("EX", "Exam", 1), Visit("HYG", "Hygiene", 1), Visit("RES", "Restorative", 1), Visit("EXT", "Extraction", 1), Visit("EMR", "Emergency treatment", 1),
                Visit("NP", "New patient", 2), Visit("RC", "Recall", 2), Visit("CON", "Consultation", 2), Visit("EMG", "Emergency visit", 2), Visit("FU", "Follow-up", 2));
            await _db.SaveChangesAsync(ct);
        }
        if (await _db.Set<ClinicDepartment>().AnyAsync(ct)) return;
        _db.Set<ClinicDepartment>().AddRange(
            Dept("Billing & Finance", "BILL"),
            Dept("Clinic Administration & HR", "HR"),
            Dept("Clinical Support", "CLIN"),
            Dept("Front Desk & Patient Relations", "DESK"),
            Dept("Dental Laboratory", "LAB"),
            Dept("Inventory & Sterilization", "INV"));
        await _db.SaveChangesAsync(ct);
    }

    private static DentalVisitType Visit(string code, string description, int kind) => new() { Code = code, Description = description, Kind = kind };
    private static ClinicDepartment Dept(string name, string abbreviation) => new() { Name = name, Abbreviation = abbreviation };
    private static DepartmentListDto MapList(ClinicDepartment row) => new() { Id = row.Id, Name = row.Name, Abbreviation = row.Abbreviation, RecordStatusId = row.RecordStatusId };
    private static VisitTypeDto MapVisit(DentalVisitType row) => new() { Id = row.Id, Code = row.Code, Description = row.Description };
    private static DepartmentDetailDto Map(ClinicDepartment row, List<VisitTypeDto> practice, List<VisitTypeDto> appointment) => new()
    {
        Id = row.Id, Name = row.Name, Abbreviation = row.Abbreviation, RecordStatusId = row.RecordStatusId,
        PracticeVisitTypes = practice, AppointmentVisitTypes = appointment,
    };
    private static (int Page, int Size) Page(int page, int pageSize) => (page < 1 ? 1 : page, pageSize is < 1 or > 100 ? 25 : pageSize);
    private static void Fail(string field, string message) => throw new ValidationException(new Dictionary<string, string[]> { [field] = [message] });
}
