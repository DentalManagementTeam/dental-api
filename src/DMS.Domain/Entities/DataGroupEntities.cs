using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>ClaudMD DataGroupType. A named list, such as visit type or finding.</summary>
[Table("DataGroupType")]
public class DataGroupType : BaseEntity
{
    [MaxLength(50)]
    public string Description { get; set; } = string.Empty;
    public bool IsAllowDelete { get; set; }
}

/// <summary>ClaudMD DataGroup. One value inside a group type.</summary>
[Table("DataGroup")]
public class DataGroup : BaseEntity
{
    public int DataGroupTypeId { get; set; }
    [MaxLength(150)]
    public string Description { get; set; } = string.Empty;
    public int? SequenceNumber { get; set; }
}
