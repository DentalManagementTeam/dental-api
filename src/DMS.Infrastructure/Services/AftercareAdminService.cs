using System.Text.RegularExpressions;
using DMS.Application.Common.Exceptions;
using DMS.Application.Features.Aftercare;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class AftercareAdminService : IAftercareAdminService
{
    private static readonly SemaphoreSlim SeedLock = new(1, 1);
    private static readonly string[] SeedParts = ["Tooth", "Gum", "Jaw", "Lip", "Tongue", "Palate", "Cheek"];
    private readonly ApplicationDbContext _db;

    public AftercareAdminService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<AftercarePageDto> SearchAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureAsync(ct);
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 25 : pageSize;
        var text = searchText?.Trim();
        var query = _db.Set<AftercareInstruction>().Where(x => text == null || text == "" || x.Name.Contains(text));
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new AftercarePageDto
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = total,
            Data = rows.Select(row => new AftercareInstructionDto { Id = row.Id, Name = row.Name, Description = row.Description ?? "", RecordStatusId = row.RecordStatusId }).ToList(),
        };
    }

    public async Task<AftercareInstructionDto?> GetAsync(int id, CancellationToken ct = default)
    {
        await EnsureAsync(ct);
        var row = await _db.Set<AftercareInstruction>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return null;
        var parts = await Links(id, ct);
        return Map(row, parts);
    }

    public async Task<List<AftercareBodyPartDto>> BodyPartsAsync(CancellationToken ct = default)
    {
        await EnsureAsync(ct);
        return await _db.Set<BodyPart>().OrderBy(x => x.Name).Select(x => new AftercareBodyPartDto { Id = x.Id, Name = x.Name }).ToListAsync(ct);
    }

    public async Task<AftercareInstructionDto> SaveAsync(AftercareInstructionDto dto, CancellationToken ct = default)
    {
        await EnsureAsync(ct);
        var name = dto.Name?.Trim() ?? "";
        if (name.Length == 0) throw new ValidationException(new Dictionary<string, string[]> { ["name"] = ["Name is required."] });
        if (name.Length > 50) throw new ValidationException(new Dictionary<string, string[]> { ["name"] = ["Name allowed maximum 50 characters."] });
        var html = dto.Description?.Trim() ?? "";
        if (Plain(html).Length == 0) throw new ValidationException(new Dictionary<string, string[]> { ["description"] = ["Description is required."] });
        if (html.Length > 4000) html = html[..4000];
        var partIds = (dto.BodyParts ?? new List<AftercareBodyPartDto>()).Select(x => x.Id).Where(x => x > 0).Distinct().ToList();
        if (partIds.Count == 0) throw new ValidationException(new Dictionary<string, string[]> { ["bodyParts"] = ["Oral site is required."] });
        var known = await _db.Set<BodyPart>().Where(x => partIds.Contains(x.Id)).Select(x => x.Id).ToListAsync(ct);
        if (known.Count != partIds.Count) throw new ValidationException(new Dictionary<string, string[]> { ["bodyParts"] = ["Choose an oral site from the list."] });

        var row = dto.Id > 0 ? await _db.Set<AftercareInstruction>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) : null;
        if (dto.Id > 0 && row == null) throw new NotFoundException("Aftercare instruction", dto.Id);
        row ??= new AftercareInstruction();
        if (row.Id == 0) _db.Set<AftercareInstruction>().Add(row);
        row.Name = name;
        row.Description = html;
        row.RecordStatusId = dto.RecordStatusId == 2 ? 2 : 1;
        await _db.SaveChangesAsync(ct);

        var existing = await _db.Set<AftercareInstructionBodyPart>().Where(x => x.AftercareInstructionId == row.Id).ToListAsync(ct);
        foreach (var link in existing.Where(x => !partIds.Contains(x.BodyPartId))) link.IsDeleted = true;
        foreach (var id in partIds.Where(id => existing.All(x => x.BodyPartId != id)))
        {
            _db.Set<AftercareInstructionBodyPart>().Add(new AftercareInstructionBodyPart { AftercareInstructionId = row.Id, BodyPartId = id });
        }
        await _db.SaveChangesAsync(ct);
        return Map(row, await Links(row.Id, ct));
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<AftercareInstruction>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return false;
        row.IsDeleted = true;
        var links = await _db.Set<AftercareInstructionBodyPart>().Where(x => x.AftercareInstructionId == id).ToListAsync(ct);
        foreach (var link in links) link.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<List<AftercareBodyPartDto>> Links(int instructionId, CancellationToken ct)
    {
        var ids = await _db.Set<AftercareInstructionBodyPart>().Where(x => x.AftercareInstructionId == instructionId).Select(x => x.BodyPartId).ToListAsync(ct);
        return await _db.Set<BodyPart>().Where(x => ids.Contains(x.Id)).OrderBy(x => x.Name).Select(x => new AftercareBodyPartDto { Id = x.Id, Name = x.Name }).ToListAsync(ct);
    }

    private static AftercareInstructionDto Map(AftercareInstruction row, List<AftercareBodyPartDto> parts) => new()
    {
        Id = row.Id,
        Name = row.Name,
        Description = row.Description ?? "",
        RecordStatusId = row.RecordStatusId,
        BodyParts = parts,
    };

    private static string Plain(string html) => Regex.Replace(html, "<[^>]+>", " ").Replace("&nbsp;", " ", StringComparison.OrdinalIgnoreCase).Trim();

    private async Task EnsureAsync(CancellationToken ct)
    {
        await _db.Database.ExecuteSqlRawAsync("""
            IF EXISTS (
                SELECT 1 FROM sys.columns c
                JOIN sys.tables t ON c.object_id = t.object_id
                WHERE t.name = 'AftercareInstruction' AND c.name = 'Description' AND c.max_length > 0 AND c.max_length < 8000)
            ALTER TABLE AftercareInstruction ALTER COLUMN Description nvarchar(4000) NULL;
            """, ct);
        await SeedLock.WaitAsync(ct);
        try
        {
            var rows = await _db.Set<BodyPart>().OrderBy(x => x.Id).ToListAsync(ct);
            foreach (var group in rows.GroupBy(x => x.Name))
            {
                var keep = group.First();
                foreach (var extra in group.Skip(1))
                {
                    var links = await _db.Set<AftercareInstructionBodyPart>().Where(x => x.BodyPartId == extra.Id).ToListAsync(ct);
                    foreach (var link in links) link.BodyPartId = keep.Id;
                    extra.IsDeleted = true;
                }
            }
            var names = rows.Where(x => !x.IsDeleted).Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var name in SeedParts.Where(name => !names.Contains(name)))
            {
                _db.Set<BodyPart>().Add(new BodyPart { Name = name });
            }
            await _db.SaveChangesAsync(ct);
        }
        finally
        {
            SeedLock.Release();
        }
    }
}
