using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

[Table("DocumentTab")]
public class DocumentTab : BaseEntity
{
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;
}

[Table("DocumentTitle")]
public class DocumentTitle : BaseEntity
{
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;
    public int DocumentTabId { get; set; }
    public bool AttachToBill { get; set; }
    public bool AttachToReferral { get; set; }
    public bool IndexFromBoard { get; set; }
    public bool PatientPortal { get; set; }
    public bool SensitiveDocument { get; set; }
    public bool ActiveDocument { get; set; }
    public int? YearsToRetain { get; set; }
}

[Table("Icd10Code")]
public class Icd10Code : BaseEntity
{
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;
    [MaxLength(300)]
    public string ShortDescription { get; set; } = string.Empty;
    [MaxLength(300)]
    public string LongDescription { get; set; } = string.Empty;
    [MaxLength(20)]
    public string? DiagnosisGroupCode { get; set; }
    public bool IsCommonDiagnosis { get; set; }
}

[Table("Icd10OralSite")]
public class Icd10OralSite : BaseEntity
{
    public int Icd10CodeId { get; set; }
    public int BodyPartId { get; set; }
}

[Table("Icd10Aftercare")]
public class Icd10Aftercare : BaseEntity
{
    public int Icd10CodeId { get; set; }
    public int AftercareInstructionId { get; set; }
}

[Table("AccessPolicy")]
public class AccessPolicy : BaseEntity
{
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;
}

/// <summary>ClaudMD PolicyModules. A module that a user policy opens.</summary>
[Table("AccessPolicyModule")]
public class AccessPolicyModule : BaseEntity
{
    public int AccessPolicyId { get; set; }
    public int ModuleId { get; set; }
}

/// <summary>ClaudMD PolicyModuleScreens. A screen, or a parent screen of one, inside a policy module.</summary>
[Table("AccessPolicyModuleScreen")]
public class AccessPolicyModuleScreen : BaseEntity
{
    public int AccessPolicyModuleId { get; set; }
    public int ScreenId { get; set; }
}

/// <summary>ClaudMD PolicyScreenPermissions. A screen permission granted by a policy.</summary>
[Table("AccessPolicyScreenPermission")]
public class AccessPolicyScreenPermission : BaseEntity
{
    public int AccessPolicyModuleScreenId { get; set; }
    public int PermissionId { get; set; }
}

[Table("AccessGroup")]
public class AccessGroup : BaseEntity
{
    [MaxLength(3)]
    public string Code { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(80)]
    public string RoleName { get; set; } = "Receptionist";
}

[Table("AccessGroupPolicy")]
public class AccessGroupPolicy : BaseEntity
{
    public int AccessGroupId { get; set; }
    public int AccessPolicyId { get; set; }
}

[Table("ClinicUserProfile")]
public class ClinicUserProfile : BaseEntity
{
    public int UserId { get; set; }
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;
    [MaxLength(10)]
    public string? Initials { get; set; }
    [MaxLength(100)]
    public string? Title { get; set; }
    [MaxLength(100)]
    public string LoginId { get; set; } = string.Empty;
    [MaxLength(100)]
    public string? Email { get; set; }
    [MaxLength(20)]
    public string? CellPhone { get; set; }
    [MaxLength(80)]
    public string Department { get; set; } = string.Empty;
    public int AccessGroupId { get; set; }
    [MaxLength(64)]
    public string DefaultBranchKey { get; set; } = string.Empty;
    public bool IsBiller { get; set; }
    [MaxLength(20)]
    public string? Phone { get; set; }
}

[Table("ClinicUserBranch")]
public class ClinicUserBranch : BaseEntity
{
    public int ClinicUserProfileId { get; set; }
    [MaxLength(64)]
    public string BranchKey { get; set; } = string.Empty;
}
