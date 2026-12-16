using DMS.Application.Features.MacroAdmin;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class MacroAdminService : IMacroAdminService
{
    private readonly ApplicationDbContext _db;

    public MacroAdminService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<MacroAdminBundleDto> GetBundleAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var groups = await _db.Set<MacroGroup>().OrderBy(x => x.Name).ToListAsync(ct);
        var groupValues = await _db.Set<MacroGroupValue>().OrderBy(x => x.GroupValue).ToListAsync(ct);
        var masters = await _db.Set<MacroMaster>().OrderBy(x => x.MacroName).ToListAsync(ct);
        var permissions = await _db.Set<MacroMasterPermission>().OrderBy(x => x.Id).ToListAsync(ct);
        var fields = await _db.Set<MacroField>().OrderBy(x => x.Name).ToListAsync(ct);
        var parameters = await _db.Set<MacroFieldParameter>().OrderBy(x => x.Parameter).ToListAsync(ct);
        var fieldGroups = await _db.Set<MacroFieldGroup>().OrderBy(x => x.Name).ToListAsync(ct);
        var fieldGroupValues = await _db.Set<MacroFieldGroupValue>().OrderBy(x => x.GroupValue).ToListAsync(ct);
        var groupName = groups.ToDictionary(x => x.Id, x => x.Name);
        var masterName = masters.ToDictionary(x => x.Id, x => x.MacroName);
        var fieldName = fields.ToDictionary(x => x.Id, x => x.Name);
        var fieldGroupName = fieldGroups.ToDictionary(x => x.Id, x => x.Name);

        return new MacroAdminBundleDto
        {
            Groups = groups.Select(MapGroup).ToList(),
            GroupValues = groupValues.Select(x => new MacroGroupValueDto
            {
                Id = x.Id, MacroGroupId = x.MacroGroupId, GroupValue = x.GroupValue, ServiceCode = x.ServiceCode, Qty = x.Qty,
                GroupName = groupName.GetValueOrDefault(x.MacroGroupId),
            }).ToList(),
            Masters = masters.Select(x => new MacroMasterDto
            {
                Id = x.Id, MacroGroupId = x.MacroGroupId, MacroName = x.MacroName, Description = x.Description, BranchId = x.BranchId,
                GroupName = groupName.GetValueOrDefault(x.MacroGroupId),
            }).ToList(),
            Permissions = permissions.Select(x => new MacroPermissionDto
            {
                Id = x.Id, MacroMasterId = x.MacroMasterId, PermissionType = x.PermissionType, TargetId = x.TargetId, BodyPart = x.BodyPart, BodyPartId = x.BodyPartId,
                MacroName = masterName.GetValueOrDefault(x.MacroMasterId),
            }).ToList(),
            Fields = fields.Select(MapField).ToList(),
            Parameters = parameters.Select(x => new MacroParameterDto
            {
                Id = x.Id, MacroFieldId = x.MacroFieldId, Parameter = x.Parameter, Type = x.Type,
                FieldName = fieldName.GetValueOrDefault(x.MacroFieldId),
            }).ToList(),
            FieldGroups = fieldGroups.Select(x => new MacroFieldGroupDto { Id = x.Id, Name = x.Name, BranchId = x.BranchId }).ToList(),
            FieldGroupValues = fieldGroupValues.Select(x => new MacroFieldGroupValueDto
            {
                Id = x.Id, MacroFieldGroupId = x.MacroFieldGroupId, GroupValue = x.GroupValue, ChargeItemId = x.ChargeItemId, Qty = x.Qty,
                GroupName = fieldGroupName.GetValueOrDefault(x.MacroFieldGroupId),
            }).ToList(),
        };
    }

    public async Task<MacroGroupDto> SaveGroupAsync(MacroGroupDto dto, CancellationToken ct = default)
    {
        var row = await Find<MacroGroup>(dto.Id, ct) ?? Add(new MacroGroup());
        row.Name = dto.Name.Trim();
        row.BranchId = Blank(dto.BranchId);
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        return MapGroup(row);
    }

    public Task<bool> DeleteGroupAsync(int id, CancellationToken ct = default) => SoftDelete<MacroGroup>(id, ct);

    public async Task<MacroGroupValueDto> SaveGroupValueAsync(MacroGroupValueDto dto, CancellationToken ct = default)
    {
        var row = await Find<MacroGroupValue>(dto.Id, ct) ?? Add(new MacroGroupValue());
        row.MacroGroupId = dto.MacroGroupId;
        row.GroupValue = dto.GroupValue.Trim();
        row.ServiceCode = dto.ServiceCode.Trim();
        row.Qty = dto.Qty < 1 ? 1 : dto.Qty;
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public Task<bool> DeleteGroupValueAsync(int id, CancellationToken ct = default) => SoftDelete<MacroGroupValue>(id, ct);

    public async Task<MacroMasterDto> SaveMasterAsync(MacroMasterDto dto, CancellationToken ct = default)
    {
        var row = await Find<MacroMaster>(dto.Id, ct) ?? Add(new MacroMaster());
        row.MacroGroupId = dto.MacroGroupId;
        row.MacroName = dto.MacroName.Trim();
        row.Description = dto.Description?.Trim() ?? string.Empty;
        row.BranchId = Blank(dto.BranchId);
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        dto.RecordStatusId = row.RecordStatusId;
        return dto;
    }

    public Task<bool> DeleteMasterAsync(int id, CancellationToken ct = default) => SoftDelete<MacroMaster>(id, ct);

    public async Task<MacroPermissionDto> SavePermissionAsync(MacroPermissionDto dto, CancellationToken ct = default)
    {
        var row = Add(new MacroMasterPermission
        {
            MacroMasterId = dto.MacroMasterId,
            PermissionType = dto.PermissionType is >= 1 and <= 4 ? dto.PermissionType : 2,
            TargetId = dto.TargetId,
            BodyPart = Blank(dto.BodyPart),
            BodyPartId = dto.BodyPartId,
        });
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public Task<bool> DeletePermissionAsync(int id, CancellationToken ct = default) => SoftDelete<MacroMasterPermission>(id, ct);

    public async Task<MacroFieldDto> SaveFieldAsync(MacroFieldDto dto, CancellationToken ct = default)
    {
        var row = await Find<MacroField>(dto.Id, ct) ?? Add(new MacroField());
        row.Name = dto.Name.Trim();
        row.Description = dto.Description?.Trim() ?? string.Empty;
        row.Query = dto.Query?.Trim() ?? string.Empty;
        row.BranchId = Blank(dto.BranchId);
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        if (dto.Parameters != null)
        {
            var existing = await _db.Set<MacroFieldParameter>().Where(x => x.MacroFieldId == row.Id).ToListAsync(ct);
            var keep = dto.Parameters.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();
            foreach (var old in existing.Where(x => !keep.Contains(x.Id))) old.IsDeleted = true;
            foreach (var item in dto.Parameters.Where(x => !string.IsNullOrWhiteSpace(x.Parameter)))
            {
                var current = item.Id > 0 ? existing.FirstOrDefault(x => x.Id == item.Id) : null;
                if (current == null)
                {
                    _db.Set<MacroFieldParameter>().Add(new MacroFieldParameter { MacroFieldId = row.Id, Parameter = item.Parameter.Trim(), Type = MatchType(item.Type) });
                }
                else
                {
                    current.Parameter = item.Parameter.Trim();
                    current.Type = MatchType(item.Type);
                }
            }
            await _db.SaveChangesAsync(ct);
        }
        return await GetFieldAsync(row.Id, ct) ?? MapField(row);
    }

    public Task<bool> DeleteFieldAsync(int id, CancellationToken ct = default) => SoftDelete<MacroField>(id, ct);

    public async Task<MacroParameterDto> SaveParameterAsync(MacroParameterDto dto, CancellationToken ct = default)
    {
        var row = Add(new MacroFieldParameter
        {
            MacroFieldId = dto.MacroFieldId,
            Parameter = dto.Parameter.Trim(),
            Type = dto.Type is >= 1 and <= 3 ? dto.Type : 3,
        });
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public Task<bool> DeleteParameterAsync(int id, CancellationToken ct = default) => SoftDelete<MacroFieldParameter>(id, ct);

    public async Task<MacroFieldGroupDto> SaveFieldGroupAsync(MacroFieldGroupDto dto, CancellationToken ct = default)
    {
        var row = await Find<MacroFieldGroup>(dto.Id, ct) ?? Add(new MacroFieldGroup());
        row.Name = dto.Name.Trim();
        row.BranchId = Blank(dto.BranchId);
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        if (dto.Values != null)
        {
            var existing = await _db.Set<MacroFieldGroupValue>().Where(x => x.MacroFieldGroupId == row.Id).ToListAsync(ct);
            var keep = dto.Values.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();
            foreach (var old in existing.Where(x => !keep.Contains(x.Id))) old.IsDeleted = true;
            foreach (var item in dto.Values.Where(x => !string.IsNullOrWhiteSpace(x.GroupValue)))
            {
                var current = item.Id > 0 ? existing.FirstOrDefault(x => x.Id == item.Id) : null;
                if (current == null)
                {
                    _db.Set<MacroFieldGroupValue>().Add(new MacroFieldGroupValue { MacroFieldGroupId = row.Id, GroupValue = item.GroupValue.Trim(), Qty = item.Qty <= 0 ? 1 : item.Qty, ChargeItemId = item.ChargeItemId });
                }
                else
                {
                    current.GroupValue = item.GroupValue.Trim();
                    current.Qty = item.Qty <= 0 ? 1 : item.Qty;
                    current.ChargeItemId = item.ChargeItemId;
                }
            }
            await _db.SaveChangesAsync(ct);
        }
        return await GetFieldGroupAsync(row.Id, ct) ?? dto;
    }

    public Task<bool> DeleteFieldGroupAsync(int id, CancellationToken ct = default) => SoftDelete<MacroFieldGroup>(id, ct);

    public async Task<MacroFieldGroupValueDto> SaveFieldGroupValueAsync(MacroFieldGroupValueDto dto, CancellationToken ct = default)
    {
        var row = await Find<MacroFieldGroupValue>(dto.Id, ct) ?? Add(new MacroFieldGroupValue());
        row.MacroFieldGroupId = dto.MacroFieldGroupId;
        row.GroupValue = dto.GroupValue.Trim();
        row.ChargeItemId = dto.ChargeItemId;
        row.Qty = dto.Qty <= 0 ? 1 : dto.Qty;
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public Task<bool> DeleteFieldGroupValueAsync(int id, CancellationToken ct = default) => SoftDelete<MacroFieldGroupValue>(id, ct);

    public async Task<MacroPageDto<MacroGroupDto>> SearchGroupsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await PageAsync(_db.Set<MacroGroup>().Where(x => searchText == null || searchText == "" || x.Name.Contains(searchText)).OrderBy(x => x.Name), page, pageSize, MapGroup, ct);
    }

    public async Task<MacroPageDto<MacroFieldDto>> SearchFieldsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await PageAsync(_db.Set<MacroField>().Where(x => searchText == null || searchText == "" || x.Name.Contains(searchText)).OrderBy(x => x.Name), page, pageSize, MapField, ct);
    }

    public async Task<MacroFieldDto?> GetFieldAsync(int id, CancellationToken ct = default)
    {
        var row = await Find<MacroField>(id, ct);
        if (row == null) return null;
        var dto = MapField(row);
        dto.Parameters = await _db.Set<MacroFieldParameter>().Where(x => x.MacroFieldId == id).OrderBy(x => x.Parameter)
            .Select(x => new MacroParameterDto { Id = x.Id, MacroFieldId = x.MacroFieldId, Parameter = x.Parameter, Type = x.Type }).ToListAsync(ct);
        return dto;
    }

    public async Task<MacroPageDto<MacroFieldGroupDto>> SearchFieldGroupsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await PageAsync(_db.Set<MacroFieldGroup>().Where(x => searchText == null || searchText == "" || x.Name.Contains(searchText)).OrderBy(x => x.Name), page, pageSize, row => new MacroFieldGroupDto { Id = row.Id, Name = row.Name, BranchId = row.BranchId, RecordStatusId = row.RecordStatusId }, ct);
    }

    public async Task<MacroFieldGroupDto?> GetFieldGroupAsync(int id, CancellationToken ct = default)
    {
        var row = await Find<MacroFieldGroup>(id, ct);
        if (row == null) return null;
        var values = await _db.Set<MacroFieldGroupValue>().Where(x => x.MacroFieldGroupId == id).OrderBy(x => x.GroupValue).ToListAsync(ct);
        return new MacroFieldGroupDto
        {
            Id = row.Id,
            Name = row.Name,
            BranchId = row.BranchId,
            RecordStatusId = row.RecordStatusId,
            Values = values.Select(x => new MacroFieldGroupValueDto { Id = x.Id, MacroFieldGroupId = x.MacroFieldGroupId, GroupValue = x.GroupValue, Qty = x.Qty, ChargeItemId = x.ChargeItemId }).ToList(),
        };
    }

    public async Task<MacroPageDto<MacroMasterDto>> SearchMastersAsync(string? searchText, int? macroGroupId, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var groups = await _db.Set<MacroGroup>().ToListAsync(ct);
        var names = groups.ToDictionary(x => x.Id, x => x.Name);
        var query = _db.Set<MacroMaster>().AsQueryable();
        if (macroGroupId is > 0) query = query.Where(x => x.MacroGroupId == macroGroupId);
        if (!string.IsNullOrWhiteSpace(searchText)) query = query.Where(x => x.MacroName.Contains(searchText));
        return await PageAsync(query.OrderBy(x => x.MacroName), page, pageSize, row => new MacroMasterDto
        {
            Id = row.Id, MacroGroupId = row.MacroGroupId, MacroName = row.MacroName, Description = row.Description, BranchId = row.BranchId,
            GroupName = names.GetValueOrDefault(row.MacroGroupId), RecordStatusId = row.RecordStatusId,
        }, ct);
    }

    public async Task<MacroMasterDto?> GetMasterAsync(int id, CancellationToken ct = default)
    {
        var row = await Find<MacroMaster>(id, ct);
        if (row == null) return null;
        var group = await _db.Set<MacroGroup>().FirstOrDefaultAsync(x => x.Id == row.MacroGroupId, ct);
        return new MacroMasterDto { Id = row.Id, MacroGroupId = row.MacroGroupId, MacroName = row.MacroName, Description = row.Description, BranchId = row.BranchId, GroupName = group?.Name, RecordStatusId = row.RecordStatusId };
    }

    public async Task<MacroPageDto<MacroSpecialDto>> SearchSpecialAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await PageAsync(_db.Set<SpecialInstruction>().Where(x => searchText == null || searchText == "" || x.Title.Contains(searchText)).OrderBy(x => x.Title), page, pageSize, row => new MacroSpecialDto { Id = row.Id, Title = row.Title, Instruction = row.Instruction ?? string.Empty, RecordStatusId = row.RecordStatusId }, ct);
    }

    public async Task<MacroSpecialDto?> GetSpecialAsync(int id, CancellationToken ct = default)
    {
        var row = await Find<SpecialInstruction>(id, ct);
        return row == null ? null : new MacroSpecialDto { Id = row.Id, Title = row.Title, Instruction = row.Instruction ?? string.Empty, RecordStatusId = row.RecordStatusId };
    }

    public async Task<MacroSpecialDto> SaveSpecialAsync(MacroSpecialDto dto, CancellationToken ct = default)
    {
        var title = (dto.Title ?? string.Empty).Trim();
        if (title.Length == 0) throw new InvalidOperationException("Title is required.");
        if (title.Length > 60) throw new InvalidOperationException("Title allowed maximum 60 characters.");
        var instruction = (dto.Instruction ?? string.Empty).Trim();
        var plain = System.Text.RegularExpressions.Regex.Replace(instruction, "<[^>]+>", " ").Replace("&nbsp;", " ", StringComparison.OrdinalIgnoreCase).Trim();
        if (plain.Length == 0) throw new InvalidOperationException("Instruction is required.");
        if (instruction.Length > 4000) throw new InvalidOperationException("Instruction allowed maximum 4000 characters.");
        var taken = await _db.Set<SpecialInstruction>().IgnoreQueryFilters().AnyAsync(x => x.Id != dto.Id && x.Title == title, ct);
        if (taken) throw new InvalidOperationException("Title already exists.");
        var row = await Find<SpecialInstruction>(dto.Id, ct) ?? Add(new SpecialInstruction());
        row.Title = title;
        row.Instruction = instruction;
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        return new MacroSpecialDto { Id = row.Id, Title = row.Title, Instruction = row.Instruction ?? string.Empty, RecordStatusId = row.RecordStatusId };
    }

    public Task<bool> DeleteSpecialAsync(int id, CancellationToken ct = default) => SoftDelete<SpecialInstruction>(id, ct);

    private async Task EnsureSeedAsync(CancellationToken ct)
    {
        if (await _db.Set<MacroGroup>().AnyAsync(ct)) return;
        var exam = new MacroGroup { Name = "Clinical note" };
        var after = new MacroGroup { Name = "Post-operative" };
        _db.Set<MacroGroup>().AddRange(exam, after);
        var findings = new MacroFieldGroup { Name = "Common findings" };
        _db.Set<MacroFieldGroup>().Add(findings);
        var patient = new MacroField { Name = "Patient name", Description = "The patient on the visit.", Query = string.Empty };
        _db.Set<MacroField>().Add(patient);
        await _db.SaveChangesAsync(ct);
        _db.Set<MacroGroupValue>().AddRange(
            new MacroGroupValue { MacroGroupId = exam.Id, GroupValue = "Periodic exam", ServiceCode = "D0120", Qty = 1 },
            new MacroGroupValue { MacroGroupId = after.Id, GroupValue = "Extraction aftercare", ServiceCode = "D7140", Qty = 1 });
        var master = new MacroMaster { MacroGroupId = exam.Id, MacroName = "New patient exam", Description = "Chief complaint, examination, and plan." };
        _db.Set<MacroMaster>().Add(master);
        _db.Set<MacroFieldGroupValue>().Add(new MacroFieldGroupValue { MacroFieldGroupId = findings.Id, GroupValue = "Caries", Qty = 1 });
        _db.Set<MacroFieldParameter>().Add(new MacroFieldParameter { MacroFieldId = patient.Id, Parameter = "PatientId", Type = 3 });
        await _db.SaveChangesAsync(ct);
        _db.Set<MacroMasterPermission>().Add(new MacroMasterPermission { MacroMasterId = master.Id, PermissionType = 4, BodyPart = "Tooth" });
        await _db.SaveChangesAsync(ct);
    }

    private async Task<T?> Find<T>(int id, CancellationToken ct) where T : DMS.Domain.Common.BaseEntity
        => id > 0 ? await _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct) : null;

    private T Add<T>(T row) where T : class
    {
        _db.Set<T>().Add(row);
        return row;
    }

    private async Task<bool> SoftDelete<T>(int id, CancellationToken ct) where T : DMS.Domain.Common.BaseEntity
    {
        var row = await _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return false;
        row.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<MacroPageDto<TDto>> PageAsync<TEntity, TDto>(IQueryable<TEntity> query, int page, int pageSize, Func<TEntity, TDto> map, CancellationToken ct)
        where TEntity : class
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 25 : pageSize;
        var total = await query.CountAsync(ct);
        var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new MacroPageDto<TDto> { Page = page, PageSize = pageSize, TotalRecords = total, Data = rows.Select(map).ToList() };
    }

    private static MacroGroupDto MapGroup(MacroGroup row) => new() { Id = row.Id, Name = row.Name, BranchId = row.BranchId, RecordStatusId = row.RecordStatusId };
    private static MacroFieldDto MapField(MacroField row) => new() { Id = row.Id, Name = row.Name, Description = row.Description, Query = row.Query, BranchId = row.BranchId, RecordStatusId = row.RecordStatusId };
    private static int Status(int value) => value == 2 ? 2 : 1;
    private static int MatchType(int value) => value is >= 1 and <= 3 ? value : 3;
    private static string Trim(string value, int length)
    {
        var text = value.Trim();
        return text.Length <= length ? text : text[..length];
    }
    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
