using DMS.Application.Common.Exceptions;
using DMS.Application.Features.DataGroups;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class DataGroupAdminService : IDataGroupAdminService
{
    private readonly ApplicationDbContext _db;

    public DataGroupAdminService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<DataGroupPageDto<DataGroupTypeDto>> SearchTypesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size) = Page(page, pageSize);
        var text = searchText?.Trim();
        var query = _db.Set<DataGroupType>().Where(x => text == null || text == "" || x.Description.Contains(text));
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * size).Take(size).ToListAsync(ct);
        return new DataGroupPageDto<DataGroupTypeDto> { Page = pageNumber, PageSize = size, TotalRecords = total, Data = rows.Select(MapType).ToList() };
    }

    public async Task<DataGroupTypeDto?> GetTypeAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<DataGroupType>().FirstOrDefaultAsync(x => x.Id == id, ct);
        return row == null ? null : MapType(row);
    }

    public async Task<List<DataGroupTypeDto>> TypeLookupAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await _db.Set<DataGroupType>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Description).Take(200)
            .Select(x => new DataGroupTypeDto { Id = x.Id, Description = x.Description, IsAllowDelete = x.IsAllowDelete, RecordStatusId = x.RecordStatusId }).ToListAsync(ct);
    }

    public async Task<DataGroupTypeDto> SaveTypeAsync(DataGroupTypeDto dto, CancellationToken ct = default)
    {
        var description = dto.Description?.Trim() ?? "";
        if (description.Length == 0) throw new ValidationException(new Dictionary<string, string[]> { ["description"] = ["Description is required."] });
        if (description.Length > 50) throw new ValidationException(new Dictionary<string, string[]> { ["description"] = ["Description allowed maximum 50 characters."] });
        var row = dto.Id > 0 ? await _db.Set<DataGroupType>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) : null;
        if (dto.Id > 0 && row == null) throw new NotFoundException("Group type", dto.Id);
        row ??= new DataGroupType();
        if (row.Id == 0) _db.Set<DataGroupType>().Add(row);
        row.Description = description;
        row.IsAllowDelete = dto.IsAllowDelete;
        row.RecordStatusId = dto.RecordStatusId == 2 ? 2 : 1;
        await _db.SaveChangesAsync(ct);
        return MapType(row);
    }

    public async Task<DataGroupPageDto<DataGroupRowDto>> SearchDataAsync(string? searchText, int? groupTypeId, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size) = Page(page, pageSize);
        var text = searchText?.Trim();
        var query = _db.Set<DataGroup>().Where(x =>
            (groupTypeId == null || groupTypeId == 0 || x.DataGroupTypeId == groupTypeId) &&
            (text == null || text == "" || x.Description.Contains(text)));
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.SequenceNumber).ThenBy(x => x.Description).Skip((pageNumber - 1) * size).Take(size).ToListAsync(ct);
        var names = await _db.Set<DataGroupType>().Where(x => rows.Select(r => r.DataGroupTypeId).Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.Description, ct);
        return new DataGroupPageDto<DataGroupRowDto>
        {
            Page = pageNumber,
            PageSize = size,
            TotalRecords = total,
            Data = rows.Select(row => MapData(row, names.GetValueOrDefault(row.DataGroupTypeId))).ToList(),
        };
    }

    public async Task<DataGroupRowDto?> GetDataAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<DataGroup>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return null;
        var type = await _db.Set<DataGroupType>().FirstOrDefaultAsync(x => x.Id == row.DataGroupTypeId, ct);
        return MapData(row, type?.Description);
    }

    public async Task<DataGroupRowDto> SaveDataAsync(DataGroupRowDto dto, CancellationToken ct = default)
    {
        var description = dto.Description?.Trim() ?? "";
        if (description.Length == 0) throw new ValidationException(new Dictionary<string, string[]> { ["description"] = ["Description is required."] });
        if (description.Length > 150) throw new ValidationException(new Dictionary<string, string[]> { ["description"] = ["Description allowed maximum 150 characters."] });
        if (dto.SequenceNumber is < 0 or > 99999) throw new ValidationException(new Dictionary<string, string[]> { ["sequenceNumber"] = ["Sequence number allowed maximum 5 digits."] });
        var type = await _db.Set<DataGroupType>().FirstOrDefaultAsync(x => x.Id == dto.DataGroupTypeId && x.RecordStatusId != 2, ct);
        if (type == null) throw new ValidationException(new Dictionary<string, string[]> { ["dataGroupTypeId"] = ["Group type is required."] });
        var row = dto.Id > 0 ? await _db.Set<DataGroup>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) : null;
        if (dto.Id > 0 && row == null) throw new NotFoundException("Group data", dto.Id);
        row ??= new DataGroup();
        if (row.Id == 0) _db.Set<DataGroup>().Add(row);
        row.DataGroupTypeId = type.Id;
        row.Description = description;
        row.SequenceNumber = dto.SequenceNumber;
        row.RecordStatusId = dto.RecordStatusId == 2 ? 2 : 1;
        await _db.SaveChangesAsync(ct);
        return MapData(row, type.Description);
    }

    private async Task EnsureSeedAsync(CancellationToken ct)
    {
        if (await _db.Set<DataGroupType>().AnyAsync(ct)) return;
        var visit = new DataGroupType { Description = "Visit type", IsAllowDelete = false };
        var finding = new DataGroupType { Description = "Finding", IsAllowDelete = true };
        _db.Set<DataGroupType>().AddRange(visit, finding);
        await _db.SaveChangesAsync(ct);
        _db.Set<DataGroup>().AddRange(
            new DataGroup { DataGroupTypeId = visit.Id, Description = "Periodic exam", SequenceNumber = 1 },
            new DataGroup { DataGroupTypeId = visit.Id, Description = "Emergency", SequenceNumber = 2 },
            new DataGroup { DataGroupTypeId = finding.Id, Description = "Caries", SequenceNumber = 1 },
            new DataGroup { DataGroupTypeId = finding.Id, Description = "Fracture", SequenceNumber = 2 });
        await _db.SaveChangesAsync(ct);
    }

    private static (int Page, int Size) Page(int page, int pageSize) => (page < 1 ? 1 : page, pageSize is < 1 or > 100 ? 25 : pageSize);
    private static DataGroupTypeDto MapType(DataGroupType row) => new() { Id = row.Id, Description = row.Description, IsAllowDelete = row.IsAllowDelete, RecordStatusId = row.RecordStatusId };
    private static DataGroupRowDto MapData(DataGroup row, string? typeName) => new() { Id = row.Id, DataGroupTypeId = row.DataGroupTypeId, GroupTypeDescription = typeName, Description = row.Description, SequenceNumber = row.SequenceNumber, RecordStatusId = row.RecordStatusId };
}
