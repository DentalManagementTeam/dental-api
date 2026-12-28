using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>HmsDb EhrScreens. A chart section that can be placed on a visit template.</summary>
[Table("EhrScreens")]
public class EhrScreen : BaseEntity
{
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    public int ObjectType { get; set; } = 1;
    public int SortOrder { get; set; }
    [MaxLength(80)]
    public string? Url { get; set; }
}

/// <summary>HmsDb EhrObjectGroups. Left or right group that holds chart screens.</summary>
[Table("EhrObjectGroups")]
public class EhrObjectGroup : BaseEntity
{
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    public int MenuSideId { get; set; } = 1;
    public int? ParentId { get; set; }
}

/// <summary>HmsDb EHRTemplateCategoryScreen. Which screen sits in which group for a template category.</summary>
[Table("EHRTemplateCategoryScreen")]
public class EhrTemplateCategoryScreen : BaseEntity
{
    public int TemplateCategoryId { get; set; } = 1;
    public int EhrScreenId { get; set; }
    public int EhrObjectGroupId { get; set; }
}

/// <summary>HmsDb EhrMenuItems. A template's link to a placed screen.</summary>
[Table("EhrMenuItems")]
public class EhrMenuItem : BaseEntity
{
    public int TemplateId { get; set; } = 1;
    public int EhrTemplateCategoryScreenId { get; set; }
}

/// <summary>HmsDb EhrVisit. The chart shell for one check-in.</summary>
[Table("EhrVisit")]
public class EhrVisit : BaseEntity
{
    [MaxLength(64)]
    public string CheckInKey { get; set; } = string.Empty;
    [MaxLength(64)]
    public string? DentistId { get; set; }
    [MaxLength(8)]
    public string? ProviderSeenAt { get; set; }
    [MaxLength(120)]
    public string? NurseName { get; set; }
    [MaxLength(8)]
    public string? NurseSeenAt { get; set; }
    [MaxLength(40)]
    public string? Room { get; set; }
    public bool IsFirstAid { get; set; }
    public bool IsPublish { get; set; }
    public bool IsReadyToCheckout { get; set; }
    public bool IsMedication { get; set; }
    [MaxLength(64)]
    public string? BranchId { get; set; }
}

/// <summary>HmsDb EhrScreenProgress. A chart screen marked done for this visit.</summary>
[Table("EhrScreenProgress")]
public class EhrScreenProgress : BaseEntity
{
    public int EhrVisitId { get; set; }
    public int EhrScreenId { get; set; }
}

/// <summary>HmsDb AftercareInstruction. Catalog row selected on a visit.</summary>
[Table("AftercareInstruction")]
public class AftercareInstruction : BaseEntity
{
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(4000)]
    public string? Description { get; set; }
}

/// <summary>Dental area an aftercare instruction applies to. ClaudMD calls this a body part.</summary>
[Table("BodyPart")]
public class BodyPart : BaseEntity
{
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;
}

/// <summary>ClaudMD AftercareInstructionBodyPart. One body part linked to an aftercare instruction.</summary>
[Table("AftercareInstructionBodyPart")]
public class AftercareInstructionBodyPart : BaseEntity
{
    public int AftercareInstructionId { get; set; }
    public int BodyPartId { get; set; }
}

[Table("EhrAftercareInstruction")]
public class EhrAftercareInstruction : BaseEntity
{
    [MaxLength(64)]
    public string CheckInKey { get; set; } = string.Empty;
}

[Table("EhrAftercareInstructionDetail")]
public class EhrAftercareInstructionDetail : BaseEntity
{
    public int EhrAftercareInstructionId { get; set; }
    public int AftercareInstructionId { get; set; }
}

/// <summary>HmsDb SpecialInstruction. Catalog row selected on a visit.</summary>
[Table("SpecialInstruction")]
public class SpecialInstruction : BaseEntity
{
    [MaxLength(60)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(4000)]
    public string? Instruction { get; set; }
}

[Table("EhrSpecialInstruction")]
public class EhrSpecialInstruction : BaseEntity
{
    [MaxLength(64)]
    public string CheckInKey { get; set; } = string.Empty;
}

[Table("EhrSpecialInstructionDetail")]
public class EhrSpecialInstructionDetail : BaseEntity
{
    public int EhrSpecialInstructionId { get; set; }
    public int SpecialInstructionId { get; set; }
}
