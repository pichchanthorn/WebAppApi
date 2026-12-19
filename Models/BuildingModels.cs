using System.ComponentModel.DataAnnotations;
using AcademicAttendance.Shared.Constants;

namespace WebAppApi.Models;

public class BuildingDto
{
    public long Id { get; set; }
    public long CampusId { get; set; }
    public string CampusName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

public class BuildingRequest
{
    [Range(1, long.MaxValue)]
    public long CampusId { get; set; }

    [Required, MaxLength(FieldLengths.Short)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(FieldLengths.Medium)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(FieldLengths.Large)]
    public string Note { get; set; } = string.Empty;
}