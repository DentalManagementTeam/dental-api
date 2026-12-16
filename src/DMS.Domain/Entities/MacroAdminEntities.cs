using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>HmsDb MacroGroup. A family of chart macros, such as exam notes or post-op text.</summary>
[Table("MacroGroup")]
public class MacroGroup : BaseEntity
{
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(64)]
    public string? BranchId { get; set; }
}

/// <summary>HmsDb MacroGroupValue. One selectable line inside a macro group, with a service code and quantity.</summary>
[Table("MacroGroupValue")]
public class MacroGroupValue : BaseEntity
{
    public int MacroGroupId { get; set; }
    [MaxLength(200)]
    public string GroupValue { get; set; } = string.Empty;
    [MaxLength(40)]
    public string ServiceCode { get; set; } = string.Empty;
    public int Qty { get; set; }
}

/// <summary>HmsDb MacroMaster. A named macro that belongs to one group.</summary>
[Table("MacroMaster")]
public class MacroMaster : BaseEntity
{
    public int MacroGroupId { get; set; }
    [MaxLength(120)]
    public string MacroName { get; set; } = string.Empty;
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(64)]
    public string? BranchId { get; set; }
}

/// <summary>HmsDb MacroMasterPermission. Who or what a macro applies to. PermissionType: 1 location, 2 service code, 3 provider, 4 body part.</summary>
[Table("MacroMasterPermission")]
public class MacroMasterPermission : BaseEntity
{
    public int MacroMasterId { get; set; }
    public int PermissionType { get; set; }
    public int? TargetId { get; set; }
    [MaxLength(120)]
    public string? BodyPart { get; set; }
    public int? BodyPartId { get; set; }
}

/// <summary>HmsDb MacroField. A merge field. Query is stored as text and is never executed.</summary>
[Table("MacroField")]
public class MacroField : BaseEntity
{
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(4000)]
    public string Query { get; set; } = string.Empty;
    [MaxLength(64)]
    public string? BranchId { get; set; }
}

/// <summary>HmsDb MacroFieldParameter. How a field is matched. Type: 1 like, 2 in, 3 equal.</summary>
[Table("MacroFieldParameter")]
public class MacroFieldParameter : BaseEntity
{
    public int MacroFieldId { get; set; }
    [MaxLength(80)]
    public string Parameter { get; set; } = string.Empty;
    public int Type { get; set; } = 3;
}

/// <summary>HmsDb MacroFieldGroup. A named set of field answers.</summary>
[Table("MacroFieldGroup")]
public class MacroFieldGroup : BaseEntity
{
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(64)]
    public string? BranchId { get; set; }
}

/// <summary>HmsDb MacroFieldGroupValue. One answer in a field group, with quantity and an optional charge item.</summary>
[Table("MacroFieldGroupValue")]
public class MacroFieldGroupValue : BaseEntity
{
    public int MacroFieldGroupId { get; set; }
    [MaxLength(200)]
    public string GroupValue { get; set; } = string.Empty;
    public int? ChargeItemId { get; set; }
    public decimal Qty { get; set; }
}
