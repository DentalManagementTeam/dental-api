using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

[Table("ClinicDepartment")]
public class ClinicDepartment : BaseEntity
{
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(6)]
    public string Abbreviation { get; set; } = string.Empty;
}

/// <summary>Kind 1 is a practice visit. Kind 2 is an appointment visit.</summary>
[Table("DentalVisitType")]
public class DentalVisitType : BaseEntity
{
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Description { get; set; } = string.Empty;
    public int Kind { get; set; }
}

[Table("ClinicDepartmentVisit")]
public class ClinicDepartmentVisit : BaseEntity
{
    public int ClinicDepartmentId { get; set; }
    public int DentalVisitTypeId { get; set; }
    public int Kind { get; set; }
}
