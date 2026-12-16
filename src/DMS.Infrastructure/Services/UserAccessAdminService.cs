using DMS.Application.Common.Exceptions;
using DMS.Application.Common.Interfaces;
using DMS.Application.Features.UserAccess;
using DMS.Domain.Common;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public partial class UserAccessAdminService : IUserAccessAdminService
{
    private static readonly string[] Roles = ["Super Administrator", "Clinic Owner", "Branch Administrator", "Dentist", "Dental Surgeon", "Receptionist"];
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;

    public UserAccessAdminService(ApplicationDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<AccessPageDto<PolicyListDto>> SearchPoliciesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size, text) = Page(page, pageSize, searchText);
        var id = int.TryParse(text, out var number) ? number : 0;
        var query = _db.Set<AccessPolicy>().Where(x => text == "" || x.Id == id || x.Name.Contains(text) || x.Description.Contains(text));
        return await Pack(query.OrderBy(x => x.Name), pageNumber, size, x => new PolicyListDto { Id = x.Id, Name = x.Name, Description = x.Description, RecordStatusId = x.RecordStatusId }, ct);
    }

    public async Task<PolicyDetailDto?> GetPolicyAsync(int id, CancellationToken ct = default)
    {
        await EnsureCatalogAsync(ct);
        var row = await _db.Set<AccessPolicy>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return null;
        return await MapPolicyAsync(row, ct);
    }

    public async Task<List<PolicyListDto>> PolicyLookupAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await _db.Set<AccessPolicy>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Name)
            .Select(x => new PolicyListDto { Id = x.Id, Name = x.Name, Description = x.Description, RecordStatusId = x.RecordStatusId }).ToListAsync(ct);
    }

    public async Task<PolicyDetailDto> SavePolicyAsync(PolicyDetailDto dto, CancellationToken ct = default)
    {
        await EnsureCatalogAsync(ct);
        var name = dto.Name?.Trim() ?? "";
        var description = dto.Description?.Trim() ?? "";
        if (name.Length == 0) Fail("name", "Name is required.");
        if (name.Length > 50) Fail("name", "Name allowed maximum 50 characters.");
        if (description.Length == 0) Fail("description", "Description is required.");
        if (description.Length > 200) Fail("description", "Description allowed maximum 200 characters.");
        if (await _db.Set<AccessPolicy>().AnyAsync(x => x.Id != dto.Id && x.Name == name, ct)) Fail("name", "Name already exists.");
        var row = await LoadOrNew<AccessPolicy>(dto.Id, "User policy", ct);
        row.Name = name;
        row.Description = description;
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await SaveGrantsAsync(row.Id, dto.PermissionIds, ct);
            await transaction.CommitAsync(ct);
        });
        return await MapPolicyAsync(row, ct);
    }

    public async Task<AccessPageDto<GroupListDto>> SearchGroupsAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        var (pageNumber, size, text) = Page(page, pageSize, searchText);
        var query = _db.Set<AccessGroup>().Where(x => text == "" || x.Code.Contains(text) || x.Description.Contains(text));
        return await Pack(query.OrderBy(x => x.Code), pageNumber, size, x => new GroupListDto { Id = x.Id, Code = x.Code, Description = x.Description, RoleName = x.RoleName, RecordStatusId = x.RecordStatusId }, ct);
    }

    public async Task<GroupDetailDto?> GetGroupAsync(int id, CancellationToken ct = default)
    {
        var row = await _db.Set<AccessGroup>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row == null) return null;
        var ids = await _db.Set<AccessGroupPolicy>().Where(x => x.AccessGroupId == id).Select(x => x.AccessPolicyId).ToListAsync(ct);
        return new GroupDetailDto { Id = row.Id, Code = row.Code, Description = row.Description, RoleName = row.RoleName, RecordStatusId = row.RecordStatusId, PolicyIds = ids };
    }

    public async Task<List<GroupListDto>> GroupLookupAsync(CancellationToken ct = default)
    {
        await EnsureSeedAsync(ct);
        return await _db.Set<AccessGroup>().Where(x => x.RecordStatusId != 2).OrderBy(x => x.Code).Select(x => new GroupListDto { Id = x.Id, Code = x.Code, Description = x.Description, RoleName = x.RoleName, RecordStatusId = x.RecordStatusId }).ToListAsync(ct);
    }

    public async Task<GroupDetailDto> SaveGroupAsync(GroupDetailDto dto, CancellationToken ct = default)
    {
        var code = dto.Code?.Trim().ToUpperInvariant() ?? "";
        var description = dto.Description?.Trim() ?? "";
        var policyIds = dto.PolicyIds.Distinct().Where(x => x > 0).ToList();
        if (code.Length is < 1 or > 3) Fail("code", "Code allowed maximum 3 characters.");
        if (description.Length == 0) Fail("description", "Description is required.");
        if (description.Length > 100) Fail("description", "Description allowed maximum 100 characters.");
        if (policyIds.Count == 0) Fail("policyIds", "Select at least one user policy.");
        if (await _db.Set<AccessGroup>().AnyAsync(x => x.Id != dto.Id && x.Code == code, ct)) Fail("code", "Code already exists.");
        var policies = await _db.Set<AccessPolicy>().Where(x => policyIds.Contains(x.Id) && x.RecordStatusId != 2).Select(x => x.Id).ToListAsync(ct);
        if (policies.Count != policyIds.Count) Fail("policyIds", "Choose a user policy from the list.");
        var row = await LoadOrNew<AccessGroup>(dto.Id, "User group", ct);
        row.Code = code;
        row.Description = description;
        row.RoleName = Roles.Contains(description) ? description : row.Id == 0 ? "Receptionist" : row.RoleName;
        row.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        var links = await _db.Set<AccessGroupPolicy>().Where(x => x.AccessGroupId == row.Id).ToListAsync(ct);
        foreach (var link in links.Where(x => !policyIds.Contains(x.AccessPolicyId))) link.IsDeleted = true;
        foreach (var id in policyIds.Where(id => links.All(x => x.AccessPolicyId != id)))
            _db.Set<AccessGroupPolicy>().Add(new AccessGroupPolicy { AccessGroupId = row.Id, AccessPolicyId = id });
        await _db.SaveChangesAsync(ct);
        return new GroupDetailDto { Id = row.Id, Code = row.Code, Description = row.Description, RoleName = row.RoleName, RecordStatusId = row.RecordStatusId, PolicyIds = policyIds };
    }

    public async Task<AccessPageDto<ProfileListDto>> SearchProfilesAsync(string? searchText, int page, int pageSize, CancellationToken ct = default)
    {
        var (pageNumber, size, text) = Page(page, pageSize, searchText);
        var users = _db.Set<User>().Where(x => !x.IsDeleted);
        var query = from profile in _db.Set<ClinicUserProfile>()
                    join user in users on profile.UserId equals user.Id
                    where text == "" || profile.FirstName.Contains(text) || profile.LastName.Contains(text) || profile.LoginId.Contains(text) || user.Email.Contains(text)
                    select new ProfileListDto { Id = profile.Id, FirstName = profile.FirstName, LastName = profile.LastName, LoginId = profile.LoginId, Email = user.Email, Department = profile.Department, RecordStatusId = profile.RecordStatusId };
        var total = await query.CountAsync(ct);
        var rows = await query.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).Skip((pageNumber - 1) * size).Take(size).ToListAsync(ct);
        return new AccessPageDto<ProfileListDto> { Page = pageNumber, PageSize = size, TotalRecords = total, Data = rows };
    }

    public async Task<ProfileDetailDto?> GetProfileAsync(int id, CancellationToken ct = default)
    {
        var profile = await _db.Set<ClinicUserProfile>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (profile == null) return null;
        var user = await _db.Set<User>().FirstOrDefaultAsync(x => x.Id == profile.UserId, ct);
        var group = await _db.Set<AccessGroup>().FirstOrDefaultAsync(x => x.Id == profile.AccessGroupId, ct);
        var branch = await _db.Branches.FirstOrDefaultAsync(x => x.Key == profile.DefaultBranchKey, ct);
        var keys = await _db.Set<ClinicUserBranch>().Where(x => x.ClinicUserProfileId == id).Select(x => x.BranchKey).ToListAsync(ct);
        return MapProfile(profile, user?.Email ?? "", group?.Code, branch?.Name, keys);
    }

    public async Task<ProfileDetailDto> SaveProfileAsync(ProfileDetailDto dto, CancellationToken ct = default)
    {
        var first = dto.FirstName?.Trim() ?? "";
        var last = dto.LastName?.Trim() ?? "";
        var login = dto.LoginId?.Trim() ?? "";
        var email = dto.Email?.Trim().ToLowerInvariant() ?? "";
        var department = dto.Department?.Trim() ?? "";
        var phone = dto.Phone?.Trim();
        var cell = dto.CellPhone?.Trim() ?? "";
        var password = dto.Password?.Trim() ?? "";
        if (first.Length is 0 or > 50) Fail("firstName", "First name is required and allowed maximum 50 characters.");
        if (last.Length is 0 or > 50) Fail("lastName", "Last name is required and allowed maximum 50 characters.");
        if (login.Length is 0 or > 100) Fail("loginId", "Login ID is required and allowed maximum 100 characters.");
        if (email.Length is 0 or > 100 || !email.Contains('@') || !email.Contains('.')) Fail("email", "E-mail is required.");
        var departmentRow = await _db.Set<ClinicDepartment>().FirstOrDefaultAsync(x => x.RecordStatusId != 2 && x.Name == department, ct);
        if (departmentRow == null || departmentRow.Name.Length > 80) Fail("department", "Choose a department from the list.");
        department = departmentRow.Name;
        if ((dto.Initials?.Trim().Length ?? 0) > 10) Fail("initials", "Initial allowed maximum 10 characters.");
        if ((dto.Title?.Trim().Length ?? 0) > 100) Fail("title", "Title allowed maximum 100 characters.");
        if ((phone?.Length ?? 0) > 20) Fail("phone", "Phone allowed maximum 20 characters.");
        if (cell.Length is 0 or > 20) Fail("cellPhone", "Cell phone is required and allowed maximum 20 characters.");
        var group = await _db.Set<AccessGroup>().FirstOrDefaultAsync(x => x.Id == dto.AccessGroupId && x.RecordStatusId != 2, ct);
        if (group == null) Fail("accessGroupId", "User group is required.");
        var branch = await _db.Branches.FirstOrDefaultAsync(x => x.Key == dto.DefaultBranchKey && !x.IsDeleted, ct);
        if (branch == null) Fail("defaultBranchKey", "Default location is required.");
        var keys = dto.BranchKeys.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList();
        var known = await _db.Branches.Where(x => keys.Contains(x.Key) && !x.IsDeleted).Select(x => x.Key).ToListAsync(ct);
        if (known.Count != keys.Count) Fail("branchKeys", "Choose a location from the list.");
        if (await _db.Set<ClinicUserProfile>().AnyAsync(x => x.Id != dto.Id && x.LoginId == login, ct)) Fail("loginId", "Login ID already exists.");

        ClinicUserProfile profile;
        User user;
        if (dto.Id > 0)
        {
            profile = await _db.Set<ClinicUserProfile>().FirstOrDefaultAsync(x => x.Id == dto.Id, ct) ?? throw new NotFoundException("User profile", dto.Id);
            user = await _db.Set<User>().FirstOrDefaultAsync(x => x.Id == profile.UserId, ct) ?? throw new NotFoundException("User", profile.UserId);
            if (user.Key == "u-admin")
            {
                email = user.Email;
                if (password.Length > 0) Fail("password", "This sign-in password stays as it is.");
            }
            else if (password.Length > 0)
            {
                if (password.Length < 8) Fail("password", "Password allowed minimum 8 characters.");
                user.PasswordHash = _hasher.Hash(password);
            }
        }
        else
        {
            if (password.Length < 8) Fail("password", "Password is required and allowed minimum 8 characters.");
            user = new User { Key = Guid.NewGuid().ToString(), PasswordHash = _hasher.Hash(password) };
            _db.Set<User>().Add(user);
            profile = new ClinicUserProfile();
            _db.Set<ClinicUserProfile>().Add(profile);
        }
        if (await _db.Set<User>().AnyAsync(x => x.Id != user.Id && x.Email == email, ct)) Fail("email", "E-mail already exists.");
        user.Name = $"{first} {last}".Trim();
        user.Email = email;
        user.Phone = phone ?? "";
        user.Role = group.RoleName;
        user.BranchId = branch.Key;
        user.IsActive = dto.RecordStatusId != 2;
        user.RecordStatusId = Status(dto.RecordStatusId);
        profile.FirstName = first;
        profile.LastName = last;
        profile.Initials = string.IsNullOrWhiteSpace(dto.Initials) ? null : dto.Initials.Trim();
        profile.Title = string.IsNullOrWhiteSpace(dto.Title) ? null : dto.Title.Trim();
        profile.LoginId = login;
        profile.Department = department;
        profile.AccessGroupId = group.Id;
        profile.DefaultBranchKey = branch.Key;
        profile.IsBiller = dto.IsBiller;
        profile.Email = email;
        profile.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone;
        profile.CellPhone = cell;
        profile.RecordStatusId = Status(dto.RecordStatusId);
        await _db.SaveChangesAsync(ct);
        profile.UserId = user.Id;
        var links = await _db.Set<ClinicUserBranch>().Where(x => x.ClinicUserProfileId == profile.Id).ToListAsync(ct);
        foreach (var link in links.Where(x => !keys.Contains(x.BranchKey))) link.IsDeleted = true;
        foreach (var key in keys.Where(key => links.All(x => x.BranchKey != key)))
            _db.Set<ClinicUserBranch>().Add(new ClinicUserBranch { ClinicUserProfileId = profile.Id, BranchKey = key });
        await _db.SaveChangesAsync(ct);
        return MapProfile(profile, user.Email, group.Code, branch.Name, keys);
    }

    private async Task EnsureSeedAsync(CancellationToken ct)
    {
        await EnsureCatalogAsync(ct);
        if (await _db.Set<AccessPolicy>().AnyAsync(ct)) return;
        var clinical = new AccessPolicy { Name = "Clinical", Description = "Chart, patients, and appointments" };
        var desk = new AccessPolicy { Name = "Front desk", Description = "Appointments and patient records" };
        var billing = new AccessPolicy { Name = "Billing", Description = "Invoices and payments" };
        _db.Set<AccessPolicy>().AddRange(clinical, desk, billing);
        await _db.SaveChangesAsync(ct);
        var full = AccessCatalog.FullAccess;
        await SaveGrantsAsync(clinical.Id, await CatalogPermissionIdsAsync(new Dictionary<string, string[]> { ["patients"] = full, ["appointments"] = full, ["charting"] = full }, ct), ct);
        await SaveGrantsAsync(desk.Id, await CatalogPermissionIdsAsync(new Dictionary<string, string[]> { ["patients"] = ["View", "Add", "Edit"], ["appointments"] = full }, ct), ct);
        await SaveGrantsAsync(billing.Id, await CatalogPermissionIdsAsync(new Dictionary<string, string[]> { ["billing"] = full }, ct), ct);
        var owner = new AccessGroup { Code = "OWN", Description = "Clinic Owner", RoleName = "Clinic Owner" };
        var dentist = new AccessGroup { Code = "DEN", Description = "Dentist", RoleName = "Dentist" };
        var deskGroup = new AccessGroup { Code = "REC", Description = "Receptionist", RoleName = "Receptionist" };
        _db.Set<AccessGroup>().AddRange(owner, dentist, deskGroup);
        await _db.SaveChangesAsync(ct);
        _db.Set<AccessGroupPolicy>().AddRange(
            new AccessGroupPolicy { AccessGroupId = owner.Id, AccessPolicyId = clinical.Id },
            new AccessGroupPolicy { AccessGroupId = owner.Id, AccessPolicyId = desk.Id },
            new AccessGroupPolicy { AccessGroupId = owner.Id, AccessPolicyId = billing.Id },
            new AccessGroupPolicy { AccessGroupId = dentist.Id, AccessPolicyId = clinical.Id },
            new AccessGroupPolicy { AccessGroupId = deskGroup.Id, AccessPolicyId = desk.Id });
        await _db.SaveChangesAsync(ct);
    }

    private async Task<AccessPageDto<TOut>> Pack<TIn, TOut>(IQueryable<TIn> query, int page, int size, System.Linq.Expressions.Expression<Func<TIn, TOut>> map, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var rows = await query.Skip((page - 1) * size).Take(size).Select(map).ToListAsync(ct);
        return new AccessPageDto<TOut> { Page = page, PageSize = size, TotalRecords = total, Data = rows };
    }

    private async Task<T> LoadOrNew<T>(int id, string name, CancellationToken ct) where T : BaseEntity, new()
    {
        if (id <= 0) { var created = new T(); _db.Set<T>().Add(created); return created; }
        return await _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException(name, id);
    }

    private async Task<PolicyDetailDto> MapPolicyAsync(AccessPolicy row, CancellationToken ct)
    {
        var (permissionIds, screenIds) = await LoadGrantsAsync(row.Id, ct);
        return new PolicyDetailDto
        {
            Id = row.Id, Name = row.Name, Description = row.Description, RecordStatusId = row.RecordStatusId,
            PermissionIds = permissionIds, ScreenIds = screenIds,
        };
    }
    private static GroupListDto MapGroup(AccessGroup row) => new() { Id = row.Id, Code = row.Code, Description = row.Description, RoleName = row.RoleName, RecordStatusId = row.RecordStatusId };
    private static ProfileDetailDto MapProfile(ClinicUserProfile profile, string email, string? code, string? branchName, List<string> keys) => new()
    {
        Id = profile.Id, FirstName = profile.FirstName, LastName = profile.LastName, Initials = profile.Initials, Title = profile.Title,
        LoginId = profile.LoginId, Email = string.IsNullOrWhiteSpace(profile.Email) ? email : profile.Email, Phone = profile.Phone, CellPhone = profile.CellPhone, Department = profile.Department, AccessGroupId = profile.AccessGroupId,
        AccessGroupCode = code, DefaultBranchKey = profile.DefaultBranchKey, DefaultBranchName = branchName, BranchKeys = keys,
        IsBiller = profile.IsBiller, RecordStatusId = profile.RecordStatusId,
    };
    private static (int Page, int Size, string Text) Page(int page, int pageSize, string? search) => (page < 1 ? 1 : page, pageSize is < 1 or > 100 ? 25 : pageSize, search?.Trim() ?? "");
    private static int Status(int value) => value == 2 ? 2 : 1;
    private static void Fail(string field, string message) => throw new ValidationException(new Dictionary<string, string[]> { [field] = [message] });
}
