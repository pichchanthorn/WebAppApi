using System.ComponentModel.DataAnnotations;
using AcademicAttendance.Shared.Constants;

namespace WebAppApi.Models;

public class RoomDto
{
    public long Id { get; set; }
    public long FloorId { get; set; }
    public string FloorName { get; set; } = string.Empty;
    public long BuildingId { get; set; }
    public string BuildingName { get; set; } = string.Empty;
    public long RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Note { get; set; } = string.Empty;
}

public class RoomRequest
{
    [Range(1, long.MaxValue)]
    public long FloorId { get; set; }

    [Range(1, long.MaxValue)]
    public long RoomTypeId { get; set; }

    [Required, MaxLength(FieldLengths.Short)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(FieldLengths.Medium)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0.")]
    public int Capacity { get; set; }

    [MaxLength(FieldLengths.Large)]
    public string Note { get; set; } = string.Empty;
}