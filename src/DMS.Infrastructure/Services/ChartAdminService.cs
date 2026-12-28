using DMS.Application.Features.ChartAdmin;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class ChartAdminService : IChartAdminService
{
    private readonly ApplicationDbContext _db;

    public ChartAdminService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ChartAdminBundleDto> GetBundleAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        await EnsureDentalCatalogAsync(ct);
        var screens = await _db.Set<EhrScreen>().OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ToListAsync(ct);
        var groups = await _db.Set<EhrObjectGroup>().OrderBy(x => x.Name).ToListAsync(ct);
        var placements = await _db.Set<EhrTemplateCategoryScreen>().OrderBy(x => x.Id).ToListAsync(ct);
        var menus = await _db.Set<EhrMenuItem>().OrderBy(x => x.Id).ToListAsync(ct);
        var visits = await _db.Set<EhrVisit>().OrderByDescending(x => x.Id).Take(40).ToListAsync(ct);
        var progress = await _db.Set<EhrScreenProgress>().ToListAsync(ct);
        var afterCatalog = await _db.Set<AftercareInstruction>().OrderBy(x => x.Name).ToListAsync(ct);
        var afterHeaders = await _db.Set<EhrAftercareInstruction>().OrderByDescending(x => x.Id).Take(40).ToListAsync(ct);
        var afterDetails = await _db.Set<EhrAftercareInstructionDetail>().ToListAsync(ct);
        var specialCatalog = await _db.Set<SpecialInstruction>().OrderBy(x => x.Title).ToListAsync(ct);
        var specialHeaders = await _db.Set<EhrSpecialInstruction>().OrderByDescending(x => x.Id).Take(40).ToListAsync(ct);
        var specialDetails = await _db.Set<EhrSpecialInstructionDetail>().ToListAsync(ct);

        var screenName = screens.ToDictionary(x => x.Id, x => x.Name);
        var groupName = groups.ToDictionary(x => x.Id, x => x.Name);

        return new ChartAdminBundleDto
        {
            Screens = screens.Select(MapScreen).ToList(),
            Groups = groups.Select(MapGroup).ToList(),
            Placements = placements.Select(x => new ChartPlacementDto
            {
                Id = x.Id,
                TemplateCategoryId = x.TemplateCategoryId,
                EhrScreenId = x.EhrScreenId,
                EhrObjectGroupId = x.EhrObjectGroupId,
                ScreenName = screenName.GetValueOrDefault(x.EhrScreenId),
                GroupName = groupName.GetValueOrDefault(x.EhrObjectGroupId),
            }).ToList(),
            MenuItems = menus.Select(x =>
            {
                var place = placements.FirstOrDefault(p => p.Id == x.EhrTemplateCategoryScreenId);
                var label = place == null ? $"Placement {x.EhrTemplateCategoryScreenId}" : $"{screenName.GetValueOrDefault(place.EhrScreenId)} · {groupName.GetValueOrDefault(place.EhrObjectGroupId)}";
                return new ChartMenuItemDto { Id = x.Id, TemplateId = x.TemplateId, EhrTemplateCategoryScreenId = x.EhrTemplateCategoryScreenId, Label = label };
            }).ToList(),
            Visits = visits.Select(v => new ChartVisitDto
            {
                Id = v.Id,
                CheckInKey = v.CheckInKey,
                DentistId = v.DentistId,
                ProviderSeenAt = v.ProviderSeenAt,
                NurseName = v.NurseName,
                NurseSeenAt = v.NurseSeenAt,
                Room = v.Room,
                IsFirstAid = v.IsFirstAid,
                IsPublish = v.IsPublish,
                IsReadyToCheckout = v.IsReadyToCheckout,
                IsMedication = v.IsMedication,
                BranchId = v.BranchId,
                DoneScreenIds = progress.Where(p => p.EhrVisitId == v.Id).Select(p => p.EhrScreenId).ToList(),
            }).ToList(),
            AftercareCatalog = afterCatalog.Select(x => new InstructionCatalogDto { Id = x.Id, Name = x.Name, Text = x.Description }).ToList(),
            Aftercare = afterHeaders.Select(h => MapVisit(h.Id, h.CheckInKey, afterDetails.Where(d => d.EhrAftercareInstructionId == h.Id).Select(d => d.AftercareInstructionId), afterCatalog.ToDictionary(c => c.Id, c => c.Name))).ToList(),
            SpecialCatalog = specialCatalog.Select(x => new InstructionCatalogDto { Id = x.Id, Name = x.Title, Text = x.Instruction }).ToList(),
            Special = specialHeaders.Select(h => MapVisit(h.Id, h.CheckInKey, specialDetails.Where(d => d.EhrSpecialInstructionId == h.Id).Select(d => d.SpecialInstructionId), specialCatalog.ToDictionary(c => c.Id, c => c.Title))).ToList(),
        };
    }

    public async Task<ChartScreenDto> SaveScreenAsync(ChartScreenDto dto, CancellationToken ct = default)
    {
        var row = dto.Id > 0 ? await _db.Set<EhrScreen>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) : null;
        if (row == null)
        {
            row = new EhrScreen();
            _db.Set<EhrScreen>().Add(row);
        }
        row.Name = dto.Name.Trim();
        row.ObjectType = dto.ObjectType;
        row.SortOrder = dto.SortOrder;
        row.Url = string.IsNullOrWhiteSpace(dto.Url) ? null : dto.Url.Trim();
        await _db.SaveChangesAsync(ct);
        return MapScreen(row);
    }

    public async Task<bool> DeleteScreenAsync(int id, CancellationToken ct = default) => await SoftDelete<EhrScreen>(id, ct);

    public async Task<ChartGroupDto> SaveGroupAsync(ChartGroupDto dto, CancellationToken ct = default)
    {
        var row = dto.Id > 0 ? await _db.Set<EhrObjectGroup>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) : null;
        if (row == null)
        {
            row = new EhrObjectGroup();
            _db.Set<EhrObjectGroup>().Add(row);
        }
        row.Name = dto.Name.Trim();
        row.MenuSideId = dto.MenuSideId;
        row.ParentId = dto.ParentId;
        await _db.SaveChangesAsync(ct);
        return MapGroup(row);
    }

    public async Task<bool> DeleteGroupAsync(int id, CancellationToken ct = default) => await SoftDelete<EhrObjectGroup>(id, ct);

    public async Task<ChartPlacementDto> SavePlacementAsync(ChartPlacementDto dto, CancellationToken ct = default)
    {
        var row = new EhrTemplateCategoryScreen
        {
            TemplateCategoryId = dto.TemplateCategoryId <= 0 ? 1 : dto.TemplateCategoryId,
            EhrScreenId = dto.EhrScreenId,
            EhrObjectGroupId = dto.EhrObjectGroupId,
        };
        _db.Set<EhrTemplateCategoryScreen>().Add(row);
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public async Task<bool> DeletePlacementAsync(int id, CancellationToken ct = default) => await SoftDelete<EhrTemplateCategoryScreen>(id, ct);

    public async Task<ChartMenuItemDto> SaveMenuItemAsync(ChartMenuItemDto dto, CancellationToken ct = default)
    {
        var row = new EhrMenuItem
        {
            TemplateId = dto.TemplateId <= 0 ? 1 : dto.TemplateId,
            EhrTemplateCategoryScreenId = dto.EhrTemplateCategoryScreenId,
        };
        _db.Set<EhrMenuItem>().Add(row);
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public async Task<bool> DeleteMenuItemAsync(int id, CancellationToken ct = default) => await SoftDelete<EhrMenuItem>(id, ct);

    public async Task<ChartVisitDto> SaveVisitAsync(ChartVisitDto dto, CancellationToken ct = default)
    {
        var row = dto.Id > 0 ? await _db.Set<EhrVisit>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) : null;
        if (row == null)
        {
            row = new EhrVisit();
            _db.Set<EhrVisit>().Add(row);
        }
        row.CheckInKey = dto.CheckInKey.Trim();
        row.DentistId = Blank(dto.DentistId);
        row.ProviderSeenAt = Blank(dto.ProviderSeenAt);
        row.NurseName = Blank(dto.NurseName);
        row.NurseSeenAt = Blank(dto.NurseSeenAt);
        row.Room = Blank(dto.Room);
        row.IsFirstAid = dto.IsFirstAid;
        row.IsPublish = dto.IsPublish;
        row.IsReadyToCheckout = dto.IsReadyToCheckout;
        row.IsMedication = dto.IsMedication;
        row.BranchId = Blank(dto.BranchId);
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public async Task<ChartVisitDto?> MarkScreenAsync(int visitId, int screenId, bool done, CancellationToken ct = default)
    {
        var visit = await _db.Set<EhrVisit>().FirstOrDefaultAsync(x => x.Id == visitId, ct);
        if (visit == null) return null;
        var existing = await _db.Set<EhrScreenProgress>().FirstOrDefaultAsync(x => x.EhrVisitId == visitId && x.EhrScreenId == screenId, ct);
        if (done && existing == null)
        {
            _db.Set<EhrScreenProgress>().Add(new EhrScreenProgress { EhrVisitId = visitId, EhrScreenId = screenId });
        }
        else if (!done && existing != null)
        {
            existing.IsDeleted = true;
        }
        await _db.SaveChangesAsync(ct);
        var doneIds = await _db.Set<EhrScreenProgress>().Where(x => x.EhrVisitId == visitId).Select(x => x.EhrScreenId).ToListAsync(ct);
        return new ChartVisitDto
        {
            Id = visit.Id,
            CheckInKey = visit.CheckInKey,
            DentistId = visit.DentistId,
            ProviderSeenAt = visit.ProviderSeenAt,
            NurseName = visit.NurseName,
            NurseSeenAt = visit.NurseSeenAt,
            Room = visit.Room,
            IsFirstAid = visit.IsFirstAid,
            IsPublish = visit.IsPublish,
            IsReadyToCheckout = visit.IsReadyToCheckout,
            IsMedication = visit.IsMedication,
            BranchId = visit.BranchId,
            DoneScreenIds = doneIds,
        };
    }

    public async Task<InstructionCatalogDto> SaveAftercareCatalogAsync(InstructionCatalogDto dto, CancellationToken ct = default)
    {
        var row = new AftercareInstruction { Name = dto.Name.Trim(), Description = Blank(dto.Text) };
        _db.Set<AftercareInstruction>().Add(row);
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public async Task<VisitInstructionDto> SaveAftercareAsync(VisitInstructionDto dto, CancellationToken ct = default)
    {
        var header = await _db.Set<EhrAftercareInstruction>().FirstOrDefaultAsync(x => x.CheckInKey == dto.CheckInKey, ct);
        if (header == null)
        {
            header = new EhrAftercareInstruction { CheckInKey = dto.CheckInKey.Trim() };
            _db.Set<EhrAftercareInstruction>().Add(header);
            await _db.SaveChangesAsync(ct);
        }
        var existing = await _db.Set<EhrAftercareInstructionDetail>().Where(x => x.EhrAftercareInstructionId == header.Id).ToListAsync(ct);
        foreach (var row in existing.Where(x => !dto.CatalogIds.Contains(x.AftercareInstructionId))) row.IsDeleted = true;
        foreach (var id in dto.CatalogIds.Distinct().Where(id => existing.All(x => x.AftercareInstructionId != id)))
        {
            _db.Set<EhrAftercareInstructionDetail>().Add(new EhrAftercareInstructionDetail { EhrAftercareInstructionId = header.Id, AftercareInstructionId = id });
        }
        await _db.SaveChangesAsync(ct);
        dto.Id = header.Id;
        return dto;
    }

    public async Task<InstructionCatalogDto> SaveSpecialCatalogAsync(InstructionCatalogDto dto, CancellationToken ct = default)
    {
        var row = new SpecialInstruction { Title = dto.Name.Trim(), Instruction = Blank(dto.Text) };
        _db.Set<SpecialInstruction>().Add(row);
        await _db.SaveChangesAsync(ct);
        dto.Id = row.Id;
        return dto;
    }

    public async Task<VisitInstructionDto> SaveSpecialAsync(VisitInstructionDto dto, CancellationToken ct = default)
    {
        var header = await _db.Set<EhrSpecialInstruction>().FirstOrDefaultAsync(x => x.CheckInKey == dto.CheckInKey, ct);
        if (header == null)
        {
            header = new EhrSpecialInstruction { CheckInKey = dto.CheckInKey.Trim() };
            _db.Set<EhrSpecialInstruction>().Add(header);
            await _db.SaveChangesAsync(ct);
        }
        var existing = await _db.Set<EhrSpecialInstructionDetail>().Where(x => x.EhrSpecialInstructionId == header.Id).ToListAsync(ct);
        foreach (var row in existing.Where(x => !dto.CatalogIds.Contains(x.SpecialInstructionId))) row.IsDeleted = true;
        foreach (var id in dto.CatalogIds.Distinct().Where(id => existing.All(x => x.SpecialInstructionId != id)))
        {
            _db.Set<EhrSpecialInstructionDetail>().Add(new EhrSpecialInstructionDetail { EhrSpecialInstructionId = header.Id, SpecialInstructionId = id });
        }
        await _db.SaveChangesAsync(ct);
        dto.Id = header.Id;
        return dto;
    }

    public async Task<EhrOpenDto> OpenAsync(string checkInKey, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        await EnsureDentalCatalogAsync(ct);
        var key = (checkInKey ?? string.Empty).Trim();
        var appointment = await _db.Set<Appointment>().FirstOrDefaultAsync(x => x.Key == key || x.AppointmentNumber == key, ct)
            ?? throw new InvalidOperationException("This check-in could not be found.");
        var checkedIn = appointment.Status is "Checked In" or "In Chair" or "Completed";
        if (!checkedIn) throw new InvalidOperationException("The chart opens after the visit is checked in.");

        var templates = await _db.Set<ChartTemplate>().Where(x => x.TemplateCategoryId == 1 && x.RecordStatusId != 2).ToListAsync(ct);
        var links = await _db.Set<TemplateVisitType>().ToListAsync(ct);
        var visitCode = appointment.Type?.Trim() ?? string.Empty;
        var matchedIds = links
            .Where(x => string.Equals(x.VisitTypeCode, visitCode, StringComparison.OrdinalIgnoreCase) || string.Equals(x.VisitTypeName, visitCode, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.TemplateId)
            .ToHashSet();
        var template = templates.FirstOrDefault(x => matchedIds.Contains(x.Id))
            ?? templates.FirstOrDefault(x => x.IsDefaultTemplate)
            ?? templates.FirstOrDefault();

        var visit = await _db.Set<EhrVisit>().FirstOrDefaultAsync(x => x.CheckInKey == appointment.Key, ct);
        if (visit == null)
        {
            visit = new EhrVisit { CheckInKey = appointment.Key, DentistId = appointment.DentistId, Room = appointment.ChairId, BranchId = appointment.BranchId };
            _db.Set<EhrVisit>().Add(visit);
            await _db.SaveChangesAsync(ct);
        }
        var done = await _db.Set<EhrScreenProgress>().Where(x => x.EhrVisitId == visit.Id).Select(x => x.EhrScreenId).ToListAsync(ct);

        var groups = new List<EhrGroupLayoutDto>();
        if (template != null)
        {
            var menus = await _db.Set<TemplateMenu>().Where(x => x.TemplateId == template.Id && x.MenuSideId != 2).OrderBy(x => x.EhrObjectGroupSortOrder).ThenBy(x => x.SortOrder).ToListAsync(ct);
            var placements = await _db.Set<EhrTemplateCategoryScreen>().ToListAsync(ct);
            var screens = await _db.Set<EhrScreen>().ToListAsync(ct);
            var objectGroups = await _db.Set<EhrObjectGroup>().ToListAsync(ct);
            var placeById = placements.ToDictionary(x => x.Id);
            var screenById = screens.ToDictionary(x => x.Id);
            var groupById = objectGroups.ToDictionary(x => x.Id);
            foreach (var menu in menus)
            {
                if (!placeById.TryGetValue(menu.EhrTemplateCategoryScreenId, out var placed)) continue;
                if (!screenById.TryGetValue(placed.EhrScreenId, out var screen)) continue;
                groupById.TryGetValue(placed.EhrObjectGroupId, out var group);
                var bucket = groups.FirstOrDefault(x => x.GroupId == placed.EhrObjectGroupId);
                if (bucket == null)
                {
                    bucket = new EhrGroupLayoutDto { GroupId = placed.EhrObjectGroupId, Name = group?.Name ?? "Chart", SortOrder = menu.EhrObjectGroupSortOrder ?? groups.Count + 1 };
                    groups.Add(bucket);
                }
                bucket.Screens.Add(new EhrScreenLayoutDto
                {
                    ScreenId = screen.Id, Name = screen.Name, Url = screen.Url, Mandatory = menu.IsMandatory == true,
                    CopyFromPrevious = menu.IsCopyFromPreviousVisit == true, CcValue = menu.CcValue, SortOrder = menu.SortOrder ?? screen.SortOrder,
                    Done = done.Contains(screen.Id),
                });
            }
            groups = groups.OrderBy(x => x.SortOrder).ThenBy(x => x.Name).ToList();
        }

        return new EhrOpenDto
        {
            CheckInKey = appointment.Key,
            PatientId = appointment.PatientId,
            PatientName = appointment.PatientName,
            VisitType = appointment.Type,
            Date = appointment.Date,
            StartTime = appointment.StartTime,
            CheckInNumber = appointment.CheckInNumber,
            IncidentNumber = appointment.IncidentNumber,
            ProviderName = appointment.DentistName,
            DentistId = appointment.DentistId,
            BranchId = appointment.BranchId,
            Room = visit.Room,
            Status = appointment.Status,
            TemplateId = template?.Id ?? 0,
            TemplateName = template?.Name ?? string.Empty,
            Message = template == null ? "No active EHR template is set up." : groups.Count == 0 ? "This template has no chart groups yet." : null,
            Visit = new ChartVisitDto
            {
                Id = visit.Id, CheckInKey = visit.CheckInKey, DentistId = visit.DentistId, ProviderSeenAt = visit.ProviderSeenAt,
                NurseName = visit.NurseName, NurseSeenAt = visit.NurseSeenAt, Room = visit.Room, IsFirstAid = visit.IsFirstAid,
                IsPublish = visit.IsPublish, IsReadyToCheckout = visit.IsReadyToCheckout, IsMedication = visit.IsMedication,
                BranchId = visit.BranchId, DoneScreenIds = done,
            },
            Groups = groups,
        };
    }

    private async Task EnsureDentalCatalogAsync(CancellationToken ct)
    {
        var recallId = await _db.Set<EhrScreen>().Where(x => x.Url == "RECALL").Select(x => (int?)x.Id).FirstOrDefaultAsync(ct);
        if (recallId is int readyId)
        {
            var placementIds = await _db.Set<EhrTemplateCategoryScreen>().Where(x => x.EhrScreenId == readyId).Select(x => x.Id).ToListAsync(ct);
            if (placementIds.Count > 0 && await _db.Set<TemplateMenu>().AnyAsync(x => placementIds.Contains(x.EhrTemplateCategoryScreenId), ct)) return;
        }

        async Task<EhrObjectGroup> Group(string name)
        {
            var row = await _db.Set<EhrObjectGroup>().FirstOrDefaultAsync(x => x.Name == name, ct);
            if (row != null) return row;
            row = new EhrObjectGroup { Name = name, MenuSideId = 1 };
            _db.Set<EhrObjectGroup>().Add(row);
            await _db.SaveChangesAsync(ct);
            return row;
        }

        async Task<EhrScreen> Screen(string name, string url, int sort)
        {
            var row = await _db.Set<EhrScreen>().FirstOrDefaultAsync(x => x.Url == url, ct);
            if (row != null)
            {
                row.Name = name;
                row.SortOrder = sort;
                return row;
            }
            row = new EhrScreen { Name = name, Url = url, SortOrder = sort, ObjectType = 1 };
            _db.Set<EhrScreen>().Add(row);
            await _db.SaveChangesAsync(ct);
            return row;
        }

        var subjective = await Group("Subjective Complaints");
        var objective = await Group("Objective Findings");
        var assessment = await Group("Assessment");
        var plan = await Group("Plan");
        var checkout = await Group("Checkout");
        var catalog = new (EhrObjectGroup Group, EhrScreen Screen, int GroupSort, bool Mandatory)[]
        {
            (subjective, await Screen("Today's Chief Complaint", "CC", 1), 1, true),
            (subjective, await Screen("History of Present Illness", "HPI", 2), 1, false),
            (subjective, await Screen("Past Medical History", "PMH", 3), 1, false),
            (subjective, await Screen("Current Meds", "MED", 4), 1, false),
            (subjective, await Screen("Allergy", "ALL", 5), 1, false),
            (objective, await Screen("Examination", "EXAM", 6), 2, false),
            (objective, await Screen("Oral Hygiene", "OH", 7), 2, false),
            (assessment, await Screen("Assessment", "ASSESS", 8), 3, false),
            (assessment, await Screen("Problem List", "PROBLEMS", 9), 3, false),
            (plan, await Screen("Procedures", "PLAN", 10), 4, false),
            (plan, await Screen("Post-operative Instructions", "POSTOP", 11), 4, false),
            (plan, await Screen("Follow-up", "FOLLOW", 12), 4, false),
            (checkout, await Screen("Checkout Note", "CHECKOUT", 13), 5, false),
            (checkout, await Screen("Recall", "RECALL", 14), 5, false),
        };

        var template = await _db.Set<ChartTemplate>().Where(x => x.TemplateCategoryId == 1 && x.RecordStatusId != 2).OrderByDescending(x => x.IsDefaultTemplate).ThenBy(x => x.Id).FirstOrDefaultAsync(ct);
        if (template == null)
        {
            template = new ChartTemplate { Name = "Routine dental visit", Description = "Default dental chart", TemplateTypeId = 1, TemplateCategoryId = 1, IsDefaultTemplate = true };
            _db.Set<ChartTemplate>().Add(template);
            await _db.SaveChangesAsync(ct);
        }

        var existingMenus = await _db.Set<TemplateMenu>().Where(x => x.TemplateId == template.Id).Select(x => x.EhrTemplateCategoryScreenId).ToListAsync(ct);
        var sort = 1;
        foreach (var item in catalog)
        {
            var placement = await _db.Set<EhrTemplateCategoryScreen>().FirstOrDefaultAsync(x => x.EhrScreenId == item.Screen.Id && x.EhrObjectGroupId == item.Group.Id, ct);
            if (placement == null)
            {
                placement = new EhrTemplateCategoryScreen { TemplateCategoryId = 1, EhrScreenId = item.Screen.Id, EhrObjectGroupId = item.Group.Id };
                _db.Set<EhrTemplateCategoryScreen>().Add(placement);
                await _db.SaveChangesAsync(ct);
            }
            if (existingMenus.Contains(placement.Id)) continue;
            _db.Set<TemplateMenu>().Add(new TemplateMenu
            {
                TemplateId = template.Id,
                EhrTemplateCategoryScreenId = placement.Id,
                MenuSideId = 1,
                SortOrder = sort,
                EhrObjectGroupSortOrder = item.GroupSort,
                IsMandatory = item.Mandatory,
                IsExpanded = true,
            });
            sort += 1;
        }
        await _db.SaveChangesAsync(ct);
    }

    private async Task EnsureSeedAsync(CancellationToken ct)
    {
        if (await _db.Set<EhrScreen>().AnyAsync(ct)) return;
        var screens = new[]
        {
            new EhrScreen { Name = "Chief complaint", ObjectType = 1, SortOrder = 1, Url = "CC" },
            new EhrScreen { Name = "History of present illness", ObjectType = 1, SortOrder = 2, Url = "HPI" },
            new EhrScreen { Name = "Allergies", ObjectType = 1, SortOrder = 3, Url = "ALL" },
            new EhrScreen { Name = "Medications", ObjectType = 1, SortOrder = 4, Url = "MED" },
            new EhrScreen { Name = "Dental examination", ObjectType = 1, SortOrder = 5, Url = "EXAM" },
            new EhrScreen { Name = "Treatment plan", ObjectType = 1, SortOrder = 6, Url = "PLAN" },
            new EhrScreen { Name = "Aftercare", ObjectType = 1, SortOrder = 7, Url = "AC" },
        };
        var groups = new[]
        {
            new EhrObjectGroup { Name = "History", MenuSideId = 1 },
            new EhrObjectGroup { Name = "Exam", MenuSideId = 2 },
            new EhrObjectGroup { Name = "Plan", MenuSideId = 2 },
        };
        _db.Set<EhrScreen>().AddRange(screens);
        _db.Set<EhrObjectGroup>().AddRange(groups);
        _db.Set<AftercareInstruction>().AddRange(
            new AftercareInstruction { Name = "Soft diet for 24 hours", Description = "Avoid hard food on the treated side." },
            new AftercareInstruction { Name = "Warm salt-water rinse", Description = "Rinse gently after meals." });
        _db.Set<SpecialInstruction>().AddRange(
            new SpecialInstruction { Title = "Return if swelling increases", Instruction = "Contact the clinic the same day." },
            new SpecialInstruction { Title = "Take the prescribed analgesic", Instruction = "Follow the label. Do not exceed the dose." });
        await _db.SaveChangesAsync(ct);
        int Group(string name) => groups.First(g => g.Name == name).Id;
        foreach (var screen in screens)
        {
            var group = screen.Url is "EXAM" ? "Exam" : screen.Url is "PLAN" or "AC" ? "Plan" : "History";
            _db.Set<EhrTemplateCategoryScreen>().Add(new EhrTemplateCategoryScreen { TemplateCategoryId = 1, EhrScreenId = screen.Id, EhrObjectGroupId = Group(group) });
        }
        await _db.SaveChangesAsync(ct);
    }

    private async Task<bool> SoftDelete<T>(int id, CancellationToken ct) where T : DMS.Domain.Common.BaseEntity
    {
        var row = await _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return false;
        row.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static ChartScreenDto MapScreen(EhrScreen row) => new() { Id = row.Id, Name = row.Name, ObjectType = row.ObjectType, SortOrder = row.SortOrder, Url = row.Url };
    private static ChartGroupDto MapGroup(EhrObjectGroup row) => new() { Id = row.Id, Name = row.Name, MenuSideId = row.MenuSideId, ParentId = row.ParentId };
    private static VisitInstructionDto MapVisit(int id, string checkInKey, IEnumerable<int> ids, Dictionary<int, string> names)
    {
        var list = ids.Distinct().ToList();
        return new VisitInstructionDto { Id = id, CheckInKey = checkInKey, CatalogIds = list, Names = list.Select(x => names.GetValueOrDefault(x) ?? $"#{x}").ToList() };
    }
    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
