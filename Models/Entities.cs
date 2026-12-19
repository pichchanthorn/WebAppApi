using System.ComponentModel.DataAnnotations;
using AcademicAttendance.Shared.Constants;
using AcademicAttendance.Shared.Entities;

namespace WebAppApi.Models;

public class Campus : BaseEntity
{
    [MaxLength(FieldLengths.Short)]  public string Code { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Medium)] public string Name { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Large)]  public string Address { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Large)]  public string Note { get; set; } = string.Empty;
}

public class Building : BaseEntity
{
    public long CampusId { get; set; }
    [MaxLength(FieldLengths.Short)]  public string Code { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Medium)] public string Name { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Large)]  public string Note { get; set; } = string.Empty;
}

public class Floor : BaseEntity
{
    public long BuildingId { get; set; }
    [MaxLength(FieldLengths.Short)]  public string Code { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Medium)] public string Name { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Large)]  public string Note { get; set; } = string.Empty;
}

public class RoomType : BaseEntity
{
    [MaxLength(FieldLengths.Short)]  public string Code { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Medium)] public string Name { get; set; } = string.Empty;
}

public class Room : BaseEntity
{
    public long FloorId { get; set; }
    [MaxLength(FieldLengths.Short)]  public string Code { get; set; } = string.Empty;
    [MaxLength(FieldLengths.Medium)] public string Name { get; set; } = string.Empty;
    public long RoomTypeId { get; set; }
    public int Capacity { get; set; }
    [MaxLength(FieldLengths.Large)]  public string Note { get; set; } = string.Empty;
}