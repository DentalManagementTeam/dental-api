using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>ClaudMD Modules. The top level of the user policy permission tree.</summary>
[Table("Modules")]
public class AccessModule : BaseEntity
{
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(150)]
    public string DisplayName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

/// <summary>HmsDb Screens. A clinic screen that can hold permissions and sit under a parent.</summary>
[Table("Screens")]
public class ClinicScreen : BaseEntity
{
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(150)]
    public string DisplayName { get; set; } = string.Empty;
    public int ObjectType { get; set; } = 1;
    public int ScreenLevel { get; set; } = 1;
    public int SortOrder { get; set; }
    public int? ParentId { get; set; }
    public int ModuleId { get; set; } = 1;
}

/// <summary>HmsDb ScreenPermissions. A permission code attached to one screen.</summary>
[Table("ScreenPermissions")]
public class ScreenPermission : BaseEntity
{
    [MaxLength(50)]
    public string? Code { get; set; }
    [MaxLength(200)]
    public string? Description { get; set; }
    public int? ScreenId { get; set; }
}

/// <summary>HmsDb SubMenu. A menu group, such as the chairside board.</summary>
[Table("SubMenu")]
public class SubMenu : BaseEntity
{
    public int? Code { get; set; }
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string DisplayName { get; set; } = string.Empty;
    public int? SortOrder { get; set; }
    [MaxLength(200)]
    public string? Url { get; set; }
    [MaxLength(80)]
    public string? Icon { get; set; }
    public int? ModuleId { get; set; }
}

/// <summary>HmsDb SubMenuItems. An action on a submenu.</summary>
[Table("SubMenuItems")]
public class SubMenuItem : BaseEntity
{
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    public int ScreenType { get; set; }
    [MaxLength(200)]
    public string DisplayName { get; set; } = string.Empty;
    public int? ScreenLevel { get; set; }
    public int? SortOrder { get; set; }
    [MaxLength(200)]
    public string? Url { get; set; }
    [MaxLength(80)]
    public string? Icon { get; set; }
    public int? ParentId { get; set; }
    public int? SubMenuId { get; set; }
    public int? ModuleId { get; set; }
    public bool IsActiveInPatient { get; set; }
    public bool IsActiveInCheckin { get; set; }
    public bool IsDefault { get; set; }
}

/// <summary>HmsDb Templates. A chart template.</summary>
[Table("Templates")]
public class ChartTemplate : BaseEntity
{
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(100)]
    public string? Description { get; set; }
    public int TemplateTypeId { get; set; } = 1;
    public int? MasterTemplateId { get; set; }
    public bool IsDefaultTemplate { get; set; }
    public int TemplateCategoryId { get; set; } = 1;
}

/// <summary>HmsDb TemplateMenus. A placed chart screen on a template.</summary>
[Table("TemplateMenus")]
public class TemplateMenu : BaseEntity
{
    public int TemplateId { get; set; }
    [Column("EHRTemplateCategoryScreenId")]
    public int EhrTemplateCategoryScreenId { get; set; }
    public bool? IsCopyFromPreviousVisit { get; set; }
    public bool? IsExpanded { get; set; }
    public bool? IsMandatory { get; set; }
    public int? CcValue { get; set; }
    public int? DisplayColumn { get; set; }
    public int? SortOrder { get; set; }
    public int MenuSideId { get; set; } = 1;
    public int? EhrObjectGroupSortOrder { get; set; }
}

/// <summary>HmsDb TemplateVisitTypes. Which visit type uses a template.</summary>
[Table("TemplateVisitTypes")]
public class TemplateVisitType : BaseEntity
{
    public int TemplateId { get; set; }
    public int VisitTypeId { get; set; }
    [MaxLength(80)]
    public string? VisitTypeCode { get; set; }
    [MaxLength(100)]
    public string? VisitTypeName { get; set; }
}

/// <summary>ClaudMD PracticeManagementMenuItems. Which board menu rows a chart template may show after check-in.</summary>
[Table("PracticeManagementMenuItems")]
public class PracticeMenuItem : BaseEntity
{
    public int TemplateId { get; set; }
    public int SubMenuItemId { get; set; }
}
