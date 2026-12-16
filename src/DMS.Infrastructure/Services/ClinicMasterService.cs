using DMS.Application.Common.Exceptions;
using DMS.Application.Features.ClinicMasters;
using DMS.Domain.Common;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class ClinicMasterService : IClinicMasterService
{
    private readonly ApplicationDbContext _db;

    public ClinicMasterService(ApplicationDbContext db) => _db = db;

    public async Task<MasterPageDto<DocumentTabDto>> SearchTabsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size) = Page(page, pageSize);
        var text = searchText?.Trim();
        var query = _db.Set<DocumentTab>().Where(x => text == null || text == "" || x.Description.Contains(text));
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.Id).Skip((pageNumber - 1) * size).Take(size).ToListAsync(ct);
        return new MasterPageDto<DocumentTabDto> { Page = pageNumber, PageSize = size, TotalRecords = total, Data = rows.Select(MapTab).ToList() };
    }

    public async Task<DocumentTabDto?> GetTabAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<DocumentTab>().FirstOrDefaultAsync(x => x.Id == id, ct);
        return row == null ? null : MapTab(row);
    }

    public async Task<List<DocumentTabDto>> TabLookupAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await _db.Set<DocumentTab>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Description).Take(200).Select(x => new DocumentTabDto { Id = x.Id, Description = x.Description, RecordStatusId = x.RecordStatusId }).ToListAsync(ct);
    }

    public async Task<DocumentTabDto> SaveTabAsync(DocumentTabDto dto, CancellationToken ct = default)
    {
        var description = dto.Description?.Trim() ?? "";
        if (description.Length == 0) Fail("description", "Description is required.");
        if (description.Length > 100) Fail("description", "Description allowed maximum 100 characters.");
        if (await _db.Set<DocumentTab>().AnyAsync(x => x.Id != dto.Id && x.Description == description, ct)) Fail("description", "Description already exists.");
        var row = await LoadOrNew<DocumentTab>(dto.Id, "Tab", ct);
        row.Description = description;
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        return MapTab(row);
    }

    public async Task<MasterPageDto<DocumentTitleDto>> SearchTitlesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size) = Page(page, pageSize);
        var text = searchText?.Trim();
        var query = _db.Set<DocumentTitle>().Where(x => text == null || text == "" || x.Title.Contains(text));
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.Title).Skip((pageNumber - 1) * size).Take(size).ToListAsync(ct);
        return new MasterPageDto<DocumentTitleDto> { Page = pageNumber, PageSize = size, TotalRecords = total, Data = rows.Select(x => MapTitle(x, null)).ToList() };
    }

    public async Task<DocumentTitleDto?> GetTitleAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<DocumentTitle>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return null;
        var tab = await _db.Set<DocumentTab>().FirstOrDefaultAsync(x => x.Id == row.DocumentTabId, ct);
        return MapTitle(row, tab?.Description);
    }

    public async Task<DocumentTitleDto> SaveTitleAsync(DocumentTitleDto dto, CancellationToken ct = default)
    {
        var title = dto.Title?.Trim() ?? "";
        if (title.Length == 0) Fail("title", "Document title is required.");
        if (title.Length > 100) Fail("title", "Document title allowed maximum 100 characters.");
        if (dto.YearsToRetain is < 0 or > 99) Fail("yearsToRetain", "Years to retain must be between 0 and 99.");
        var tab = await _db.Set<DocumentTab>().FirstOrDefaultAsync(x => x.Id == dto.DocumentTabId && x.RecordStatusId != 2, ct);
        if (tab == null) Fail("documentTabId", "Tab name is required.");
        if (await _db.Set<DocumentTitle>().AnyAsync(x => x.Id != dto.Id && x.Title == title, ct)) Fail("title", "Document title already exists.");
        var row = await LoadOrNew<DocumentTitle>(dto.Id, "Document title", ct);
        row.Title = title;
        row.DocumentTabId = tab.Id;
        row.AttachToBill = dto.AttachToBill;
        row.AttachToReferral = dto.AttachToReferral;
        row.IndexFromBoard = dto.IndexFromBoard;
        row.PatientPortal = dto.PatientPortal;
        row.SensitiveDocument = dto.SensitiveDocument;
        row.ActiveDocument = dto.ActiveDocument;
        row.YearsToRetain = dto.YearsToRetain;
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        return MapTitle(row, tab.Description);
    }

    public async Task<MasterPageDto<Icd10ListDto>> SearchIcdAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size) = Page(page, pageSize);
        var text = searchText?.Trim();
        var query = _db.Set<Icd10Code>().Where(x => text == null || text == "" || x.Code.Contains(text) || x.ShortDescription.Contains(text));
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.Code).Skip((pageNumber - 1) * size).Take(size).ToListAsync(ct);
        return new MasterPageDto<Icd10ListDto> { Page = pageNumber, PageSize = size, TotalRecords = total, Data = rows.Select(x => new Icd10ListDto { Id = x.Id, Code = x.Code, ShortDescription = x.ShortDescription, RecordStatusId = x.RecordStatusId }).ToList() };
    }

    public async Task<Icd10DetailDto?> GetIcdAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<Icd10Code>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return null;
        var sites = await Links(id, ct);
        return MapIcd(row, sites.sites, sites.aftercare);
    }

    public async Task<Icd10LookupsDto> IcdLookupsAsync(CancellationToken ct = default)
    {
        var sites = await _db.Set<BodyPart>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Name).Select(x => new NamedIdDto { Id = x.Id, Name = x.Name }).ToListAsync(ct);
        var aftercare = await _db.Set<AftercareInstruction>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Name).Select(x => new NamedIdDto { Id = x.Id, Name = x.Name }).ToListAsync(ct);
        return new Icd10LookupsDto { OralSites = sites, Aftercare = aftercare };
    }

    public async Task<Icd10DetailDto> SaveIcdAsync(Icd10DetailDto dto, CancellationToken ct = default)
    {
        var code = dto.Code?.Trim().ToUpperInvariant() ?? "";
        var shortText = dto.ShortDescription?.Trim() ?? "";
        var longText = dto.LongDescription?.Trim() ?? "";
        var group = dto.DiagnosisGroupCode?.Trim();
        if (code.Length == 0) Fail("code", "Diagnosis code is required.");
        if (code.Length > 20) Fail("code", "Diagnosis code allowed maximum 20 characters.");
        if (shortText.Length == 0) Fail("shortDescription", "Short description is required.");
        if (shortText.Length > 300) Fail("shortDescription", "Short description allowed maximum 300 characters.");
        if (longText.Length == 0) Fail("longDescription", "Long description is required.");
        if (longText.Length > 300) Fail("longDescription", "Long description allowed maximum 300 characters.");
        if (group?.Length > 20) Fail("diagnosisGroupCode", "Diagnosis group code allowed maximum 20 characters.");
        if (await _db.Set<Icd10Code>().AnyAsync(x => x.Id != dto.Id && x.Code == code, ct)) Fail("code", "Diagnosis code already exists.");
        var siteIds = dto.OralSites.Select(x => x.Id).Distinct().ToList();
        var careIds = dto.Aftercare.Select(x => x.Id).Distinct().ToList();
        var sites = await _db.Set<BodyPart>().Where(x => siteIds.Contains(x.Id)).ToListAsync(ct);
        var care = await _db.Set<AftercareInstruction>().Where(x => careIds.Contains(x.Id)).ToListAsync(ct);
        if (sites.Count != siteIds.Count) Fail("oralSites", "Choose an oral site from the list.");
        if (care.Count != careIds.Count) Fail("aftercare", "Choose an aftercare instruction from the list.");
        var row = await LoadOrNew<Icd10Code>(dto.Id, "ICD-10", ct);
        row.Code = code;
        row.ShortDescription = shortText;
        row.LongDescription = longText;
        row.DiagnosisGroupCode = string.IsNullOrEmpty(group) ? null : group;
        row.IsCommonDiagnosis = dto.IsCommonDiagnosis;
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        await SyncLinks<Icd10OralSite>(row.Id, siteIds, x => x.Icd10CodeId, x => x.BodyPartId, id => new Icd10OralSite { Icd10CodeId = row.Id, BodyPartId = id }, ct);
        await SyncLinks<Icd10Aftercare>(row.Id, careIds, x => x.Icd10CodeId, x => x.AftercareInstructionId, id => new Icd10Aftercare { Icd10CodeId = row.Id, AftercareInstructionId = id }, ct);
        return MapIcd(row, sites.Select(x => new NamedIdDto { Id = x.Id, Name = x.Name }).ToList(), care.Select(x => new NamedIdDto { Id = x.Id, Name = x.Name }).ToList());
    }

    private async Task<(List<NamedIdDto> sites, List<NamedIdDto> aftercare)> Links(int id, CancellationToken ct)
    {
        var siteIds = await _db.Set<Icd10OralSite>().Where(x => x.Icd10CodeId == id).Select(x => x.BodyPartId).ToListAsync(ct);
        var careIds = await _db.Set<Icd10Aftercare>().Where(x => x.Icd10CodeId == id).Select(x => x.AftercareInstructionId).ToListAsync(ct);
        var sites = await _db.Set<BodyPart>().Where(x => siteIds.Contains(x.Id)).Select(x => new NamedIdDto { Id = x.Id, Name = x.Name }).ToListAsync(ct);
        var care = await _db.Set<AftercareInstruction>().Where(x => careIds.Contains(x.Id)).Select(x => new NamedIdDto { Id = x.Id, Name = x.Name }).ToListAsync(ct);
        return (sites, care);
    }

    private async Task SyncLinks<T>(int ownerId, List<int> wanted, System.Linq.Expressions.Expression<Func<T, int>> owner, System.Linq.Expressions.Expression<Func<T, int>> child, Func<int, T> create, CancellationToken ct) where T : BaseEntity
    {
        var rows = await _db.Set<T>().Where(BuildEquals(owner, ownerId)).ToListAsync(ct);
        var childGet = child.Compile();
        foreach (var row in rows.Where(x => !wanted.Contains(childGet(x)))) row.IsDeleted = true;
        foreach (var id in wanted.Where(id => rows.All(x => childGet(x) != id))) _db.Set<T>().Add(create(id));
        await _db.SaveChangesAsync(ct);
    }

    private static System.Linq.Expressions.Expression<Func<T, bool>> BuildEquals<T>(System.Linq.Expressions.Expression<Func<T, int>> selector, int id)
    {
        var body = System.Linq.Expressions.Expression.Equal(selector.Body, System.Linq.Expressions.Expression.Constant(id));
        return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, selector.Parameters);
    }

    private async Task EnsureSeedAsync(CancellationToken ct)
    {
        if (!await _db.Set<DocumentTab>().AnyAsync(ct))
        {
            var tabs = new[] { "Clinical notes", "Radiographs", "Lab reports", "Consents", "Billing", "Insurance", "Referrals" }
                .Select(name => new DocumentTab { Description = name }).ToList();
            _db.Set<DocumentTab>().AddRange(tabs);
            await _db.SaveChangesAsync(ct);
            _db.Set<DocumentTitle>().AddRange(
                new DocumentTitle { Title = "Clinical note", DocumentTabId = tabs[0].Id, ActiveDocument = true },
                new DocumentTitle { Title = "Radiograph", DocumentTabId = tabs[1].Id, IndexFromBoard = true, ActiveDocument = true },
                new DocumentTitle { Title = "Lab report", DocumentTabId = tabs[2].Id, ActiveDocument = true },
                new DocumentTitle { Title = "Consent", DocumentTabId = tabs[3].Id, SensitiveDocument = true, ActiveDocument = true, YearsToRetain = 7 },
                new DocumentTitle { Title = "Invoice", DocumentTabId = tabs[4].Id, AttachToBill = true, ActiveDocument = true },
                new DocumentTitle { Title = "Referral", DocumentTabId = tabs[6].Id, AttachToReferral = true, ActiveDocument = true });
            await _db.SaveChangesAsync(ct);
        }
        if (!await _db.Set<Icd10Code>().AnyAsync(ct))
        {
            _db.Set<Icd10Code>().AddRange(
                new Icd10Code { Code = "K02.9", ShortDescription = "Dental caries, unspecified", LongDescription = "Dental caries, unspecified", IsCommonDiagnosis = true },
                new Icd10Code { Code = "K04.0", ShortDescription = "Pulpitis", LongDescription = "Pulpitis", IsCommonDiagnosis = true },
                new Icd10Code { Code = "K05.1", ShortDescription = "Chronic gingivitis", LongDescription = "Chronic gingivitis", IsCommonDiagnosis = true },
                new Icd10Code { Code = "K08.1", ShortDescription = "Complete loss of teeth", LongDescription = "Complete loss of teeth", IsCommonDiagnosis = false },
                new Icd10Code { Code = "S02.5", ShortDescription = "Fracture of tooth", LongDescription = "Fracture of tooth", IsCommonDiagnosis = true });
            await _db.SaveChangesAsync(ct);
        }
    }

    private async Task<T> LoadOrNew<T>(int id, string name, CancellationToken ct) where T : BaseEntity, new()
    {
        if (id <= 0) { var created = new T(); _db.Set<T>().Add(created); return created; }
        var row = await _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) throw new NotFoundException(name, id);
        return row;
    }

    private static DocumentTabDto MapTab(DocumentTab row) => new() { Id = row.Id, Description = row.Description, RecordStatusId = row.RecordStatusId };
    private static DocumentTitleDto MapTitle(DocumentTitle row, string? tab) => new()
    {
        Id = row.Id, Title = row.Title, DocumentTabId = row.DocumentTabId, TabDescription = tab,
        AttachToBill = row.AttachToBill, AttachToReferral = row.AttachToReferral, IndexFromBoard = row.IndexFromBoard,
        PatientPortal = row.PatientPortal, SensitiveDocument = row.SensitiveDocument, ActiveDocument = row.ActiveDocument,
        YearsToRetain = row.YearsToRetain, RecordStatusId = row.RecordStatusId,
    };
    private static Icd10DetailDto MapIcd(Icd10Code row, List<NamedIdDto> sites, List<NamedIdDto> care) => new()
    {
        Id = row.Id, Code = row.Code, ShortDescription = row.ShortDescription, LongDescription = row.LongDescription,
        DiagnosisGroupCode = row.DiagnosisGroupCode, IsCommonDiagnosis = row.IsCommonDiagnosis, RecordStatusId = row.RecordStatusId,
        OralSites = sites, Aftercare = care,
    };
    private static (int Page, int Size) Page(int page, int pageSize) => (page < 1 ? 1 : page, pageSize is < 1 or > 100 ? 25 : pageSize);
    private static int Status(int value) => value == 2 ? 2 : 1;
    private static void Fail(string field, string message) => throw new ValidationException(new Dictionary<string, string[]> { [field] = [message] });
}
