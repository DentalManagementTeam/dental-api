using DMS.Application.Features.UserAccess;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

/// <summary>
/// The ClaudMD user policy permission tree: the Modules, Screens, and ScreenPermissions catalog,
/// the policy module, screen, and permission rows, and the access a signed-in user gets from them.
/// </summary>
public partial class UserAccessAdminService
{
    private const string SuperAdministrator = "Super Administrator";
    private static readonly SemaphoreSlim CatalogLock = new(1, 1);
    private static bool _catalogReady;

    public async Task<List<AccessTreeNodeDto>> GetPermissionTreeAsync(CancellationToken ct = default)
    {
        await EnsureCatalogAsync(ct);
        var modules = await _db.Set<AccessModule>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.SortOrder).ToListAsync(ct);
        var screens = await _db.Set<ClinicScreen>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync(ct);
        var permissions = await _db.Set<ScreenPermission>().Where(x => x.RecordStatusId != 2 && x.ScreenId != null).ToListAsync(ct);
        var permissionsByScreen = permissions.GroupBy(x => x.ScreenId!.Value).ToDictionary(g => g.Key, g => g.OrderBy(PermissionOrder).ThenBy(x => x.Id).ToList());

        AccessTreeNodeDto ScreenNode(ClinicScreen screen) => new()
        {
            Key = $"s{screen.Id}", Id = screen.Id, Type = "screen", Label = $"{screen.DisplayName} - {screen.Id}",
            Children = screens.Where(x => x.ParentId == screen.Id).Select(ScreenNode)
                .Concat(permissionsByScreen.GetValueOrDefault(screen.Id, []).Select(x => new AccessTreeNodeDto
                {
                    Key = $"p{x.Id}", Id = x.Id, Type = "permission", Label = $"{x.Code} - {x.Id}",
                })).ToList(),
        };

        return modules.Select(module => new AccessTreeNodeDto
        {
            Key = $"m{module.Id}", Id = module.Id, Type = "module", Label = module.DisplayName,
            Children = screens.Where(x => x.ModuleId == module.Id && x.ParentId == null).Select(ScreenNode).ToList(),
        }).ToList();
    }

    public async Task<UserAccessDto> GetUserAccessAsync(int userId, string role, CancellationToken ct = default)
    {
        await EnsureCatalogAsync(ct);
        var activeModules = _db.Set<AccessModule>().Where(x => x.RecordStatusId != 2);
        var activeScreens = _db.Set<ClinicScreen>().Where(x => x.RecordStatusId != 2);
        var activePermissions = _db.Set<ScreenPermission>().Where(x => x.RecordStatusId != 2);

        if (role == SuperAdministrator)
        {
            return new UserAccessDto
            {
                Source = "all",
                Modules = await activeModules.OrderBy(x => x.SortOrder).Select(x => x.Name).ToListAsync(ct),
                Screens = await activeScreens.OrderBy(x => x.SortOrder).Select(x => x.Name).ToListAsync(ct),
                Permissions = await (from permission in activePermissions
                                     join screen in activeScreens on permission.ScreenId equals screen.Id
                                     select screen.Name + "." + permission.Code).ToListAsync(ct),
            };
        }

        var groupId = await (from profile in _db.Set<ClinicUserProfile>()
                             join grp in _db.Set<AccessGroup>() on profile.AccessGroupId equals grp.Id
                             where profile.UserId == userId && profile.RecordStatusId != 2 && grp.RecordStatusId != 2
                             select (int?)grp.Id).FirstOrDefaultAsync(ct);
        if (groupId == null) return new UserAccessDto { Source = "role" };

        var policyIds = from link in _db.Set<AccessGroupPolicy>()
                        join policy in _db.Set<AccessPolicy>() on link.AccessPolicyId equals policy.Id
                        where link.AccessGroupId == groupId && policy.RecordStatusId != 2
                        select policy.Id;
        var policyModules = from row in _db.Set<AccessPolicyModule>()
                            join module in activeModules on row.ModuleId equals module.Id
                            where policyIds.Contains(row.AccessPolicyId)
                            select new { row.Id, module.Name, module.SortOrder };
        var policyScreens = from row in _db.Set<AccessPolicyModuleScreen>()
                            join module in policyModules on row.AccessPolicyModuleId equals module.Id
                            join screen in activeScreens on row.ScreenId equals screen.Id
                            select new { row.Id, screen.Name, screen.SortOrder };
        var granted = from row in _db.Set<AccessPolicyScreenPermission>()
                      join screen in policyScreens on row.AccessPolicyModuleScreenId equals screen.Id
                      join permission in activePermissions on row.PermissionId equals permission.Id
                      select screen.Name + "." + permission.Code;

        return new UserAccessDto
        {
            Source = "policy",
            Modules = (await policyModules.OrderBy(x => x.SortOrder).Select(x => x.Name).ToListAsync(ct)).Distinct().ToList(),
            Screens = (await policyScreens.OrderBy(x => x.SortOrder).Select(x => x.Name).ToListAsync(ct)).Distinct().ToList(),
            Permissions = (await granted.ToListAsync(ct)).Distinct().ToList(),
        };
    }

    private async Task<(List<int> PermissionIds, List<int> ScreenIds)> LoadGrantsAsync(int policyId, CancellationToken ct)
    {
        var screens = from row in _db.Set<AccessPolicyModuleScreen>()
                      join module in _db.Set<AccessPolicyModule>() on row.AccessPolicyModuleId equals module.Id
                      where module.AccessPolicyId == policyId
                      select row;
        var screenIds = await screens.Select(x => x.ScreenId).Distinct().ToListAsync(ct);
        var permissionIds = await (from row in _db.Set<AccessPolicyScreenPermission>()
                                   join screen in screens on row.AccessPolicyModuleScreenId equals screen.Id
                                   join permission in _db.Set<ScreenPermission>() on row.PermissionId equals permission.Id
                                   select row.PermissionId).Distinct().ToListAsync(ct);
        return (permissionIds, screenIds);
    }

    /// <summary>Stores a policy's permissions as module, screen, and permission rows, keeping rows that are still granted.</summary>
    private async Task SaveGrantsAsync(int policyId, IEnumerable<int> permissionIds, CancellationToken ct)
    {
        var ids = permissionIds.Where(x => x > 0).Distinct().ToList();
        var granted = await _db.Set<ScreenPermission>().Where(x => ids.Contains(x.Id) && x.ScreenId != null && x.RecordStatusId != 2)
            .Select(x => new { x.Id, ScreenId = x.ScreenId!.Value }).ToListAsync(ct);
        if (granted.Count != ids.Count) Fail("permissionIds", "Choose permissions from the list.");
        var screens = await _db.Set<ClinicScreen>().Where(x => x.RecordStatusId != 2).Select(x => new { x.Id, x.ParentId, x.ModuleId }).ToDictionaryAsync(x => x.Id, ct);

        var wanted = new Dictionary<int, HashSet<int>>();
        foreach (var item in granted)
        {
            if (!screens.ContainsKey(item.ScreenId)) Fail("permissionIds", "Choose permissions from the list.");
            if (!wanted.TryGetValue(item.ScreenId, out var set)) wanted[item.ScreenId] = set = new HashSet<int>();
            set.Add(item.Id);
            var parentId = screens[item.ScreenId].ParentId;
            while (parentId is int id && screens.TryGetValue(id, out var parent) && wanted.TryAdd(parent.Id, new HashSet<int>()))
                parentId = parent.ParentId;
        }
        var wantedModules = wanted.Keys.Select(x => screens[x].ModuleId).ToHashSet();

        var moduleRows = await _db.Set<AccessPolicyModule>().Where(x => x.AccessPolicyId == policyId).ToListAsync(ct);
        var moduleRowIds = moduleRows.Select(x => x.Id).ToList();
        var screenRows = await _db.Set<AccessPolicyModuleScreen>().Where(x => moduleRowIds.Contains(x.AccessPolicyModuleId)).ToListAsync(ct);
        var screenRowIds = screenRows.Select(x => x.Id).ToList();
        var permissionRows = await _db.Set<AccessPolicyScreenPermission>().Where(x => screenRowIds.Contains(x.AccessPolicyModuleScreenId)).ToListAsync(ct);

        var moduleByModuleId = new Dictionary<int, AccessPolicyModule>();
        foreach (var row in moduleRows)
        {
            if (wantedModules.Contains(row.ModuleId) && moduleByModuleId.TryAdd(row.ModuleId, row)) continue;
            row.IsDeleted = true;
        }
        foreach (var moduleId in wantedModules.Where(x => !moduleByModuleId.ContainsKey(x)))
        {
            var row = new AccessPolicyModule { AccessPolicyId = policyId, ModuleId = moduleId };
            _db.Set<AccessPolicyModule>().Add(row);
            moduleByModuleId[moduleId] = row;
        }
        await _db.SaveChangesAsync(ct);

        var screenByScreenId = new Dictionary<int, AccessPolicyModuleScreen>();
        foreach (var row in screenRows)
        {
            var keep = wanted.ContainsKey(row.ScreenId)
                && moduleByModuleId[screens[row.ScreenId].ModuleId].Id == row.AccessPolicyModuleId
                && screenByScreenId.TryAdd(row.ScreenId, row);
            if (!keep) row.IsDeleted = true;
        }
        foreach (var screenId in wanted.Keys.Where(x => !screenByScreenId.ContainsKey(x)))
        {
            var row = new AccessPolicyModuleScreen { AccessPolicyModuleId = moduleByModuleId[screens[screenId].ModuleId].Id, ScreenId = screenId };
            _db.Set<AccessPolicyModuleScreen>().Add(row);
            screenByScreenId[screenId] = row;
        }
        await _db.SaveChangesAsync(ct);

        var kept = new HashSet<(int, int)>();
        var screenRowToScreen = screenByScreenId.ToDictionary(x => x.Value.Id, x => x.Key);
        foreach (var row in permissionRows)
        {
            var keep = screenRowToScreen.TryGetValue(row.AccessPolicyModuleScreenId, out var screenId)
                && wanted[screenId].Contains(row.PermissionId)
                && kept.Add((screenId, row.PermissionId));
            if (!keep) row.IsDeleted = true;
        }
        foreach (var (screenId, set) in wanted)
        {
            foreach (var permissionId in set.Where(x => !kept.Contains((screenId, x))))
                _db.Set<AccessPolicyScreenPermission>().Add(new AccessPolicyScreenPermission { AccessPolicyModuleScreenId = screenByScreenId[screenId].Id, PermissionId = permissionId });
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task EnsureCatalogAsync(CancellationToken ct = default)
    {
        if (_catalogReady) return;
        await CatalogLock.WaitAsync(ct);
        try
        {
            if (_catalogReady) return;
            await SyncCatalogAsync(ct);
            await ConvertLegacyPoliciesAsync(ct);
            _catalogReady = true;
        }
        finally
        {
            CatalogLock.Release();
        }
    }

    /// <summary>Brings the Modules, Screens, and ScreenPermissions rows in line with <see cref="AccessCatalog"/>.</summary>
    private async Task SyncCatalogAsync(CancellationToken ct)
    {
        var modules = await _db.Set<AccessModule>().IgnoreQueryFilters().OrderBy(x => x.IsDeleted).ThenBy(x => x.Id).ToListAsync(ct);
        var claimedModules = new HashSet<AccessModule>();
        var moduleRows = new List<(CatalogModule Item, AccessModule Row)>();
        foreach (var (item, index) in AccessCatalog.Modules.Select((x, i) => (x, i)))
        {
            var row = modules.FirstOrDefault(x => !claimedModules.Contains(x) && string.Equals(x.Name, item.Name, StringComparison.OrdinalIgnoreCase));
            if (row == null) _db.Set<AccessModule>().Add(row = new AccessModule());
            claimedModules.Add(row);
            row.Name = item.Name;
            row.DisplayName = item.DisplayName;
            row.SortOrder = index + 1;
            row.IsDeleted = false;
            row.RecordStatusId = 1;
            moduleRows.Add((item, row));
        }
        foreach (var row in modules.Where(x => !claimedModules.Contains(x))) row.IsDeleted = true;
        await _db.SaveChangesAsync(ct);

        var screens = await _db.Set<ClinicScreen>().IgnoreQueryFilters().OrderBy(x => x.IsDeleted).ThenBy(x => x.Id).ToListAsync(ct);
        var claimedScreens = new HashSet<ClinicScreen>();
        var placed = new List<(CatalogScreen Item, ClinicScreen Row, CatalogScreen? Parent)>();
        var sortOrder = 0;
        void Place(CatalogScreen item, int moduleId, CatalogScreen? parent, int level)
        {
            var row = screens.FirstOrDefault(x => !claimedScreens.Contains(x) && string.Equals(x.Name, item.Name, StringComparison.OrdinalIgnoreCase));
            if (row == null) _db.Set<ClinicScreen>().Add(row = new ClinicScreen());
            claimedScreens.Add(row);
            row.Name = item.Name;
            row.DisplayName = item.DisplayName;
            row.ModuleId = moduleId;
            row.ScreenLevel = level;
            row.SortOrder = ++sortOrder;
            row.IsDeleted = false;
            row.RecordStatusId = 1;
            placed.Add((item, row, parent));
            foreach (var child in item.Children) Place(child, moduleId, item, level + 1);
        }
        foreach (var (item, row) in moduleRows)
            foreach (var screen in item.Screens) Place(screen, row.Id, null, 1);
        foreach (var row in screens.Where(x => !claimedScreens.Contains(x))) row.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        foreach (var (_, row, parent) in placed)
            row.ParentId = parent == null ? null : placed.First(x => x.Item == parent).Row.Id;
        await _db.SaveChangesAsync(ct);

        var permissions = await _db.Set<ScreenPermission>().IgnoreQueryFilters().OrderBy(x => x.IsDeleted).ThenBy(x => x.Id).ToListAsync(ct);
        var claimedPermissions = new HashSet<ScreenPermission>();
        foreach (var (item, screen, _) in placed)
        {
            foreach (var code in item.Permissions)
            {
                var row = permissions.FirstOrDefault(x => !claimedPermissions.Contains(x) && x.ScreenId == screen.Id && string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
                if (row == null) _db.Set<ScreenPermission>().Add(row = new ScreenPermission { ScreenId = screen.Id });
                claimedPermissions.Add(row);
                row.Code = code;
                row.Description = $"{code} {item.DisplayName}";
                row.IsDeleted = false;
                row.RecordStatusId = 1;
            }
        }
        foreach (var row in permissions.Where(x => !claimedPermissions.Contains(x))) row.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
    }

    /// <summary>Moves policies saved with the old flat View/Add/Edit/Delete grid onto the permission tree, once.</summary>
    private async Task ConvertLegacyPoliciesAsync(CancellationToken ct)
    {
        var exists = await _db.Database.SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'dbo.AccessPolicyPermission', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]").SingleAsync(ct);
        if (exists == 0) return;
        var rows = await _db.Database.SqlQueryRaw<LegacyPolicyRow>(
            "SELECT AccessPolicyId, ScreenKey, CanView, CanAdd, CanEdit, CanDelete FROM dbo.AccessPolicyPermission WHERE IsDeleted = 0").ToListAsync(ct);
        if (rows.Count == 0) return;

        var catalog = await (from permission in _db.Set<ScreenPermission>()
                             join screen in _db.Set<ClinicScreen>() on permission.ScreenId equals screen.Id
                             select new { permission.Id, permission.Code, screen.Name }).ToListAsync(ct);
        var withTree = await _db.Set<AccessPolicyModule>().Select(x => x.AccessPolicyId).Distinct().ToListAsync(ct);
        foreach (var policy in rows.GroupBy(x => x.AccessPolicyId).Where(x => !withTree.Contains(x.Key)))
        {
            var ids = new HashSet<int>();
            foreach (var row in policy)
            {
                if (!AccessCatalog.LegacyScreenKeys.TryGetValue(row.ScreenKey, out var names)) continue;
                var codes = new[] { row.CanView ? "View" : null, row.CanAdd ? "Add" : null, row.CanEdit ? "Edit" : null, row.CanDelete ? "Delete" : null }.OfType<string>().ToHashSet();
                foreach (var item in catalog.Where(x => names.Contains(x.Name) && x.Code != null && codes.Contains(x.Code))) ids.Add(item.Id);
            }
            await SaveGrantsAsync(policy.Key, ids, ct);
        }
        await _db.Database.ExecuteSqlRawAsync("UPDATE dbo.AccessPolicyPermission SET IsDeleted = 1 WHERE IsDeleted = 0", ct);
    }

    private async Task<List<int>> CatalogPermissionIdsAsync(IReadOnlyDictionary<string, string[]> grants, CancellationToken ct)
    {
        var names = grants.Keys.ToList();
        var catalog = await (from permission in _db.Set<ScreenPermission>()
                             join screen in _db.Set<ClinicScreen>() on permission.ScreenId equals screen.Id
                             where names.Contains(screen.Name)
                             select new { permission.Id, permission.Code, screen.Name }).ToListAsync(ct);
        return catalog.Where(x => x.Code != null && grants[x.Name].Contains(x.Code)).Select(x => x.Id).ToList();
    }

    private static int PermissionOrder(ScreenPermission permission)
    {
        var index = Array.IndexOf(AccessCatalog.FullAccess, permission.Code);
        return index < 0 ? AccessCatalog.FullAccess.Length : index;
    }

    private sealed class LegacyPolicyRow
    {
        public int AccessPolicyId { get; set; }
        public string ScreenKey { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
