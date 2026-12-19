using System.ComponentModel.DataAnnotations;
using AcademicAttendance.Shared.Constants;

namespace WebAppApi.Models;

public class FloorDto
{
    public long Id { get; set; }
    public long BuildingId { get; set; }
    public string BuildingName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

public class FloorRequest
{
    [Range(1, long.MaxValue)]
    public long BuildingId { get; set; }

    [Required, MaxLength(FieldLengths.Short)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(FieldLengths.Medium)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(FieldLengths.Large)]
    public string Note { get; set; } = string.Empty;
}