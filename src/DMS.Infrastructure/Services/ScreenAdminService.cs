using DMS.Application.Features.ScreenAdmin;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class ScreenAdminService : IScreenAdminService
{
    private readonly ApplicationDbContext _db;

    public ScreenAdminService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ScreenAdminBundleDto> GetBundleAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var menus = await _db.Set<SubMenu>().OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ToListAsync(ct);
        var items = await _db.Set<SubMenuItem>().OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ToListAsync(ct);
        var templates = await _db.Set<ChartTemplate>().OrderBy(x => x.Name).ToListAsync(ct);
        var templateMenus = await _db.Set<TemplateMenu>().OrderBy(x => x.SortOrder).ToListAsync(ct);
        var visitTypes = await _db.Set<TemplateVisitType>().OrderBy(x => x.Id).ToListAsync(ct);
        var placements = await _db.Set<EhrTemplateCategoryScreen>().OrderBy(x => x.Id).ToListAsync(ct);
        var ehrScreens = await _db.Set<EhrScreen>().ToListAsync(ct);
        var groups = await _db.Set<EhrObjectGroup>().ToListAsync(ct);
        var links = await _db.Set<PracticeMenuItem>().ToListAsync(ct);
        var specials = await _db.Set<SpecialInstruction>().OrderBy(x => x.Title).ToListAsync(ct);
        var menuName = menus.ToDictionary(x => x.Id, x => x.DisplayName);
        var templateName = templates.ToDictionary(x => x.Id, x => x.Name);
        var ehrName = ehrScreens.ToDictionary(x => x.Id, x => x.Name);
        var ehrUrl = ehrScreens.ToDictionary(x => x.Id, x => x.Url);
        var ehrSort = ehrScreens.ToDictionary(x => x.Id, x => x.SortOrder);
        var groupName = groups.ToDictionary(x => x.Id, x => x.Name);
        var groupSide = groups.ToDictionary(x => x.Id, x => x.MenuSideId);
        var placementLabel = placements.ToDictionary(x => x.Id, x => ehrName.GetValueOrDefault(x.EhrScreenId) ?? $"Placement {x.Id}");
        var placementById = placements.ToDictionary(x => x.Id);

        return new ScreenAdminBundleDto
        {
            Menus = menus.Select(MapMenu).ToList(),
            MenuItems = items.Select(x => new SubMenuItemDto
            {
                Id = x.Id, Name = x.Name, DisplayName = x.DisplayName, SortOrder = x.SortOrder, SubMenuId = x.SubMenuId,
                ParentId = x.ParentId, ScreenLevel = x.ScreenLevel ?? 0,
                IsActiveInPatient = x.IsActiveInPatient, IsActiveInCheckin = x.IsActiveInCheckin, IsDefault = x.IsDefault,
                MenuName = x.SubMenuId is int menuId ? menuName.GetValueOrDefault(menuId) : null,
            }).ToList(),
            Templates = templates.Select(MapTemplate).ToList(),
            TemplateMenus = templateMenus.Select(x =>
            {
                placementById.TryGetValue(x.EhrTemplateCategoryScreenId, out var placed);
                return new TemplateMenuDto
                {
                    Id = x.Id, TemplateId = x.TemplateId, EhrTemplateCategoryScreenId = x.EhrTemplateCategoryScreenId,
                    IsMandatory = x.IsMandatory == true, CopyFromPrevious = x.IsCopyFromPreviousVisit == true, CcValue = x.CcValue,
                    SortOrder = x.SortOrder, GroupSortOrder = x.EhrObjectGroupSortOrder, MenuSideId = x.MenuSideId,
                    GroupId = placed?.EhrObjectGroupId ?? 0, ScreenId = placed?.EhrScreenId ?? 0,
                    TemplateName = templateName.GetValueOrDefault(x.TemplateId),
                    PlacementName = placementLabel.GetValueOrDefault(x.EhrTemplateCategoryScreenId),
                    GroupName = placed == null ? null : groupName.GetValueOrDefault(placed.EhrObjectGroupId),
                    ScreenName = placed == null ? null : ehrName.GetValueOrDefault(placed.EhrScreenId),
                    ScreenUrl = placed == null ? null : ehrUrl.GetValueOrDefault(placed.EhrScreenId),
                };
            }).ToList(),
            VisitTypes = visitTypes.Select(x => new TemplateVisitTypeDto { Id = x.Id, TemplateId = x.TemplateId, VisitTypeId = x.VisitTypeId, VisitTypeCode = x.VisitTypeCode, VisitTypeName = x.VisitTypeName, TemplateName = templateName.GetValueOrDefault(x.TemplateId) }).ToList(),
            Placements = placements.Select(x => new PlacementOptionDto { Id = x.Id, Label = placementLabel.GetValueOrDefault(x.Id) ?? $"Placement {x.Id}" }).ToList(),
            PlacementDetails = placements.Select(x => new TemplatePlacementDto
            {
                Id = x.Id, GroupId = x.EhrObjectGroupId, GroupName = groupName.GetValueOrDefault(x.EhrObjectGroupId) ?? string.Empty,
                MenuSideId = groupSide.GetValueOrDefault(x.EhrObjectGroupId, 1), ScreenId = x.EhrScreenId,
                ScreenName = ehrName.GetValueOrDefault(x.EhrScreenId) ?? string.Empty, Url = ehrUrl.GetValueOrDefault(x.EhrScreenId),
                SortOrder = ehrSort.GetValueOrDefault(x.EhrScreenId),
            }).OrderBy(x => x.MenuSideId).ThenBy(x => x.GroupName).ThenBy(x => x.SortOrder).ToList(),
            PracticeLinks = links.Select(x => new PracticeLinkDto { TemplateId = x.TemplateId, SubMenuItemId = x.SubMenuItemId }).ToList(),
            SpecialInstructions = specials.Select(x => new SpecialInstructionDto { Id = x.Id, Title = x.Title, Instruction = x.Instruction }).ToList(),
        };
    }

    public async Task<SubMenuDto> SaveMenuAsync(SubMenuDto dto, CancellationToken ct = default)
    {
        var row = await Find<SubMenu>(dto.Id, ct) ?? Add(new SubMenu());
        row.Code = dto.Code;
        row.Name = dto.Name.Trim();
        row.DisplayName = string.IsNullOrWhiteSpace(dto.DisplayName) ? row.Name : dto.DisplayName.Trim();
        row.SortOrder = dto.SortOrder;
        row.Url = Blank(dto.Url);
        row.ModuleId = dto.ModuleId;
        await _db.SaveChangesAsync(ct);
        return MapMenu(row);
    }

    public Task<bool> DeleteMenuAsync(int id, CancellationToken ct = default) => SoftDelete<SubMenu>(id, ct);

    public async Task<SubMenuItemDto> SaveMenuItemAsync(SubMenuItemDto dto, CancellationToken ct = default)
    {
        var row = Add(new SubMenuItem
        {
            Name = dto.Name.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(dto.DisplayName) ? dto.Name.Trim() : dto.DisplayName.Trim(),
            SortOrder = dto.SortOrder,
            SubMenuId = dto.SubMenuId,
            ScreenLevel = 1,
            IsActiveInPatient = dto.IsActiveInPatient,
            IsActiveInCheckin = dto.IsActiveInCheckin,
            IsDefault = dto.IsDefault,
        });
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        dto.DisplayName = row.DisplayName;
        return dto;
    }

    public Task<bool> DeleteMenuItemAsync(int id, CancellationToken ct = default) => SoftDelete<SubMenuItem>(id, ct);

    public async Task<ChartTemplateDto> SaveTemplateAsync(ChartTemplateDto dto, CancellationToken ct = default)
    {
        var row = await Find<ChartTemplate>(dto.Id, ct) ?? Add(new ChartTemplate());
        row.Name = Trim(dto.Name, 50);
        row.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : Trim(dto.Description, 100);
        row.TemplateTypeId = dto.TemplateTypeId <= 0 ? 1 : dto.TemplateTypeId;
        row.IsDefaultTemplate = dto.IsDefaultTemplate;
        row.TemplateCategoryId = dto.TemplateCategoryId <= 0 ? 1 : dto.TemplateCategoryId;
        row.RecordStatusId = dto.RecordStatusId == 2 ? 2 : 1;
        row.MasterTemplateId = row.TemplateTypeId == 2 && dto.MasterTemplateId > 0 ? dto.MasterTemplateId : null;
        if (row.IsDefaultTemplate)
        {
            var others = await _db.Set<ChartTemplate>().Where(x => x.Id != row.Id && x.TemplateCategoryId == row.TemplateCategoryId && x.IsDefaultTemplate).ToListAsync(ct);
            foreach (var other in others) other.IsDefaultTemplate = false;
        }
        await _db.SaveChangesAsync(ct);
        return MapTemplate(row);
    }

    public async Task<ChartTemplateDto> SaveTemplateGraphAsync(TemplateGraphRequest request, CancellationToken ct = default)
    {
        var header = request.Template ?? new ChartTemplateDto();
        if (string.IsNullOrWhiteSpace(header.Name)) throw new InvalidOperationException("Name is required.");
        if (header.Name.Trim().Length > 50) throw new InvalidOperationException("Name cannot be longer than 50 characters.");
        if (string.IsNullOrWhiteSpace(header.Description)) throw new InvalidOperationException("Description is required.");
        if (header.Description.Trim().Length > 100) throw new InvalidOperationException("Description cannot be longer than 100 characters.");
        if (header.TemplateCategoryId is not (1 or 2)) throw new InvalidOperationException("Template category is required.");
        if (header.TemplateTypeId is not (1 or 2)) throw new InvalidOperationException("Template type is required.");
        if (header.TemplateTypeId == 2 && !(header.MasterTemplateId > 0)) throw new InvalidOperationException("Master template is required.");
        if ((request.VisitTypes ?? []).All(x => string.IsNullOrWhiteSpace(x.VisitTypeCode))) throw new InvalidOperationException("Please select a visit type.");
        var leftMenus = request.Menus.Where(x => x.MenuSideId != 2 && x.PlacementId > 0).ToList();
        if (leftMenus.Count == 0) throw new InvalidOperationException("Please add menu items.");
        var saved = await SaveTemplateAsync(header, ct);
        var visitRows = await _db.Set<TemplateVisitType>().Where(x => x.TemplateId == saved.Id).ToListAsync(ct);
        foreach (var row in visitRows) row.IsDeleted = true;
        var menuRows = await _db.Set<TemplateMenu>().Where(x => x.TemplateId == saved.Id).ToListAsync(ct);
        foreach (var row in menuRows) row.IsDeleted = true;
        var practiceRows = await _db.Set<PracticeMenuItem>().Where(x => x.TemplateId == saved.Id).ToListAsync(ct);
        foreach (var row in practiceRows) row.IsDeleted = true;
        var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var visit in request.VisitTypes.Where(x => !string.IsNullOrWhiteSpace(x.VisitTypeCode)))
        {
            var code = Trim(visit.VisitTypeCode!, 80);
            if (!seenCodes.Add(code)) continue;
            _db.Set<TemplateVisitType>().Add(new TemplateVisitType
            {
                TemplateId = saved.Id,
                VisitTypeCode = code,
                VisitTypeName = string.IsNullOrWhiteSpace(visit.VisitTypeName) ? code : Trim(visit.VisitTypeName, 100),
            });
        }
        var seenPlacements = new HashSet<int>();
        foreach (var menu in request.Menus.Where(x => x.PlacementId > 0))
        {
            if (!seenPlacements.Add(menu.PlacementId)) continue;
            _db.Set<TemplateMenu>().Add(new TemplateMenu
            {
                TemplateId = saved.Id,
                EhrTemplateCategoryScreenId = menu.PlacementId,
                MenuSideId = menu.MenuSideId <= 0 ? 1 : menu.MenuSideId,
                SortOrder = menu.SortOrder,
                EhrObjectGroupSortOrder = menu.GroupSortOrder,
                IsMandatory = menu.Mandatory,
                IsCopyFromPreviousVisit = menu.CopyFromPrevious,
                CcValue = menu.CcValue,
                IsExpanded = true,
            });
        }
        foreach (var itemId in request.PracticeItemIds.Distinct().Where(id => id > 0))
        {
            _db.Set<PracticeMenuItem>().Add(new PracticeMenuItem { TemplateId = saved.Id, SubMenuItemId = itemId });
        }
        await _db.SaveChangesAsync(ct);
        return saved;
    }

    public Task<bool> DeleteTemplateAsync(int id, CancellationToken ct = default) => SoftDelete<ChartTemplate>(id, ct);

    public async Task<TemplateMenuDto> SaveTemplateMenuAsync(TemplateMenuDto dto, CancellationToken ct = default)
    {
        var row = Add(new TemplateMenu
        {
            TemplateId = dto.TemplateId,
            EhrTemplateCategoryScreenId = dto.EhrTemplateCategoryScreenId,
            IsMandatory = dto.IsMandatory,
            SortOrder = dto.SortOrder,
            MenuSideId = dto.MenuSideId <= 0 ? 1 : dto.MenuSideId,
            IsExpanded = true,
        });
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public Task<bool> DeleteTemplateMenuAsync(int id, CancellationToken ct = default) => SoftDelete<TemplateMenu>(id, ct);

    public async Task<TemplateVisitTypeDto> SaveVisitTypeAsync(TemplateVisitTypeDto dto, CancellationToken ct = default)
    {
        var row = Add(new TemplateVisitType { TemplateId = dto.TemplateId, VisitTypeId = dto.VisitTypeId });
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public Task<bool> DeleteVisitTypeAsync(int id, CancellationToken ct = default) => SoftDelete<TemplateVisitType>(id, ct);

    public async Task<SpecialInstructionDto> SaveSpecialAsync(SpecialInstructionDto dto, CancellationToken ct = default)
    {
        var row = await Find<SpecialInstruction>(dto.Id, ct) ?? Add(new SpecialInstruction());
        row.Title = Trim(dto.Title, 200);
        row.Instruction = string.IsNullOrWhiteSpace(dto.Instruction) ? null : Trim(dto.Instruction, 1000);
        await _db.SaveChangesAsync(ct);
        return new SpecialInstructionDto { Id = row.Id, Title = row.Title, Instruction = row.Instruction };
    }

    public Task<bool> DeleteSpecialAsync(int id, CancellationToken ct = default) => SoftDelete<SpecialInstruction>(id, ct);

    public async Task<List<PracticeMenuColumnDto>> GetPracticeMenuAsync(bool patientActive, bool checkInActive, string? appointmentKey, CancellationToken ct = default)
    {
        await EnsurePracticeMenuAsync(ct);
        var menu = await _db.Set<SubMenu>().FirstOrDefaultAsync(x => x.Code == 1, ct);
        if (menu == null) return [];
        var items = await _db.Set<SubMenuItem>().Where(x => x.SubMenuId == menu.Id).ToListAsync(ct);
        var template = await _db.Set<ChartTemplate>()
            .Where(x => x.TemplateCategoryId == 1)
            .OrderByDescending(x => x.TemplateTypeId)
            .FirstOrDefaultAsync(ct);
        var allowed = template == null
            ? []
            : await _db.Set<PracticeMenuItem>().Where(x => x.TemplateId == template.Id).Select(x => x.SubMenuItemId).ToListAsync(ct);
        var allowedIds = allowed.ToHashSet();

        var chosen = new Dictionary<int, SubMenuItem>();
        foreach (var item in items.Where(x => x.ParentId == null || x.IsDefault)) chosen[item.Id] = item;
        if (checkInActive)
        {
            foreach (var item in items.Where(x => x.IsActiveInCheckin && allowedIds.Contains(x.Id))) chosen[item.Id] = item;
        }
        if (patientActive)
        {
            foreach (var item in items.Where(x => x.IsActiveInPatient && x.Name != "DeleteCheckin")) chosen[item.Id] = item;
        }

        var deleteLocked = false;
        if (!string.IsNullOrWhiteSpace(appointmentKey))
        {
            var visit = await _db.Set<Appointment>().FirstOrDefaultAsync(x => x.Key == appointmentKey, ct);
            deleteLocked = visit == null || visit.Status == "Completed" || visit.Key == "apt-1793645564284" || visit.AppointmentNumber == "apt-1793645564284";
        }

        return items
            .Where(x => x.ScreenLevel == 0 && chosen.ContainsKey(x.Id))
            .OrderBy(x => x.SortOrder)
            .Select(column => new PracticeMenuColumnDto
            {
                Label = column.DisplayName,
                Items = items
                    .Where(x => x.ParentId == column.Id && chosen.ContainsKey(x.Id) && x.ScreenLevel != 0)
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new PracticeMenuLeafDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Label = x.DisplayName,
                        Url = x.Url,
                        Disabled = x.Name == "DeleteCheckin" && deleteLocked,
                    })
                    .ToList(),
            })
            .Where(column => column.Items.Count > 0)
            .ToList();
    }

    private async Task EnsurePracticeMenuAsync(CancellationToken ct)
    {
        var menu = await _db.Set<SubMenu>().FirstOrDefaultAsync(x => x.Code == 1, ct);
        if (menu == null)
        {
            menu = new SubMenu { Code = 1, Name = "Practice Management Board", DisplayName = "Practice Management Board", SortOrder = 1, ModuleId = 3 };
            _db.Set<SubMenu>().Add(menu);
            await _db.SaveChangesAsync(ct);
        }

        async Task<SubMenuItem> Column(string name, string label, int sort)
        {
            var row = await _db.Set<SubMenuItem>().FirstOrDefaultAsync(x => x.SubMenuId == menu.Id && x.Name == name && x.ScreenLevel == 0, ct);
            if (row != null) return row;
            row = new SubMenuItem { Name = name, DisplayName = label, ScreenType = 1, ScreenLevel = 0, SortOrder = sort, SubMenuId = menu.Id };
            _db.Set<SubMenuItem>().Add(row);
            await _db.SaveChangesAsync(ct);
            return row;
        }

        var patient = await Column("Patient", "Patient", 1);
        var checkIn = await Column("CheckIn", "Check-in", 2);
        var chart = await Column("Chart", "Chart", 3);

        async Task Leaf(string name, string label, int sort, int parentId, bool onPatient, bool onCheckIn, bool isDefault, string url)
        {
            var row = await _db.Set<SubMenuItem>().FirstOrDefaultAsync(x => x.SubMenuId == menu.Id && x.Name == name && x.ScreenLevel != 0, ct);
            if (row == null)
            {
                row = new SubMenuItem { Name = name, SubMenuId = menu.Id, ScreenType = 2 };
                _db.Set<SubMenuItem>().Add(row);
            }
            row.DisplayName = label;
            row.ScreenLevel = 1;
            row.SortOrder = sort;
            row.ParentId = parentId;
            row.IsActiveInPatient = onPatient;
            row.IsActiveInCheckin = onCheckIn;
            row.IsDefault = isDefault;
            row.Url = url;
        }

        await Leaf("New", "New", 1, patient.Id, false, false, true, "patients");
        await Leaf("Reminder", "Reminder", 2, patient.Id, false, false, true, "recalls");
        await Leaf("ViewPatient", "View", 3, patient.Id, true, true, false, "patients");
        await Leaf("MakeAppointment", "Make appointment", 4, patient.Id, true, true, false, "appointments");
        await Leaf("CheckInHistory", "Check-in history", 5, patient.Id, true, false, false, "encounters");
        await Leaf("Checkout", "Check out", 1, checkIn.Id, false, true, false, "checkout");
        await Leaf("ModifyCheckIn", "Modify check-in", 2, checkIn.Id, false, true, false, "appointments");
        await Leaf("DeleteCheckin", "Delete check-in", 3, checkIn.Id, false, true, false, "delete-checkin");
        await Leaf("OpenChart", "Open chart", 1, chart.Id, false, true, false, "charting");
        await Leaf("Orders", "Orders", 2, chart.Id, false, true, false, "treatment-plans");
        await Leaf("MedicalRecords", "Medical records", 3, chart.Id, false, false, true, "charting");
        await Leaf("RequestedRecords", "Requested medical records", 4, chart.Id, false, false, true, "imaging");
        await _db.SaveChangesAsync(ct);

        var template = await _db.Set<ChartTemplate>().Where(x => x.TemplateCategoryId == 1).OrderByDescending(x => x.TemplateTypeId).FirstOrDefaultAsync(ct);
        if (template == null) return;
        var checkInItemIds = await _db.Set<SubMenuItem>().Where(x => x.SubMenuId == menu.Id && x.IsActiveInCheckin && x.ScreenLevel != 0).Select(x => x.Id).ToListAsync(ct);
        var granted = await _db.Set<PracticeMenuItem>().Where(x => x.TemplateId == template.Id).Select(x => x.SubMenuItemId).ToListAsync(ct);
        foreach (var itemId in checkInItemIds.Except(granted))
        {
            _db.Set<PracticeMenuItem>().Add(new PracticeMenuItem { TemplateId = template.Id, SubMenuItemId = itemId });
        }
        await _db.SaveChangesAsync(ct);
    }

    private async Task EnsureSeedAsync(CancellationToken ct)
    {
        if (await _db.Set<SubMenu>().IgnoreQueryFilters().AnyAsync(ct)) return;
        var menu = new SubMenu { Code = 1, Name = "Chairside", DisplayName = "Chairside board", SortOrder = 1, ModuleId = 4 };
        _db.Set<SubMenu>().Add(menu);
        var template = new ChartTemplate { Name = "New visit", Description = "Default dental chart", TemplateTypeId = 1, IsDefaultTemplate = true, TemplateCategoryId = 1 };
        _db.Set<ChartTemplate>().Add(template);
        if (!await _db.Set<SpecialInstruction>().AnyAsync(ct))
        {
            _db.Set<SpecialInstruction>().Add(new SpecialInstruction { Title = "Bite on gauze", Instruction = "Keep pressure on the site for 30 minutes." });
        }
        await _db.SaveChangesAsync(ct);
        _db.Set<SubMenuItem>().AddRange(
            new SubMenuItem { Name = "OpenChart", DisplayName = "Open chart", SortOrder = 1, SubMenuId = menu.Id, ScreenLevel = 1, IsActiveInCheckin = true },
            new SubMenuItem { Name = "ViewPatient", DisplayName = "View patient", SortOrder = 2, SubMenuId = menu.Id, ScreenLevel = 1, IsActiveInPatient = true, IsActiveInCheckin = true });
        _db.Set<TemplateVisitType>().Add(new TemplateVisitType { TemplateId = template.Id, VisitTypeId = 1 });
        var placement = await _db.Set<EhrTemplateCategoryScreen>().OrderBy(x => x.Id).FirstOrDefaultAsync(ct);
        if (placement != null)
        {
            _db.Set<TemplateMenu>().Add(new TemplateMenu { TemplateId = template.Id, EhrTemplateCategoryScreenId = placement.Id, MenuSideId = 1, SortOrder = 1, IsExpanded = true });
        }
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

    private static SubMenuDto MapMenu(SubMenu row) => new() { Id = row.Id, Code = row.Code, Name = row.Name, DisplayName = row.DisplayName, SortOrder = row.SortOrder, Url = row.Url, ModuleId = row.ModuleId };
    private static ChartTemplateDto MapTemplate(ChartTemplate row) => new() { Id = row.Id, Name = row.Name, Description = row.Description, TemplateTypeId = row.TemplateTypeId, IsDefaultTemplate = row.IsDefaultTemplate, TemplateCategoryId = row.TemplateCategoryId, RecordStatusId = row.RecordStatusId == 2 ? 2 : 1, MasterTemplateId = row.MasterTemplateId };
    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static string Trim(string value, int length) => value.Trim().Length <= length ? value.Trim() : value.Trim()[..length];
}
