using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppApi.Data;
using WebAppApi.Models;

namespace WebAppApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BuildingsController(AppDbContext db) : ControllerBase
{
    // join Buildings + Campuses រួចបំប្លែងជា DTO
    private IQueryable<BuildingDto> BuildingQuery() =>
        from b in db.Buildings
        join c in db.Campuses on b.CampusId equals c.Id
        select new BuildingDto
        {
            Id = b.Id,
            CampusId = b.CampusId,
            CampusName = c.Name,
            Code = b.Code,
            Name = b.Name,
            Note = b.Note
        };

    [HttpGet]
    public async Task<ActionResult<List<BuildingDto>>> GetAll()
    {
        return await BuildingQuery().OrderBy(x => x.Id).ToListAsync();
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<BuildingDto>> GetById(long id)
    {
        var dto = await BuildingQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (dto is null) return NotFound();
        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<BuildingDto>> Create(BuildingRequest request)
    {
        var error = await ValidateAsync(request);
        if (error is not null) return error;

        var building = new Building
        {
            CampusId = request.CampusId,
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Note = request.Note,
            Active = true
        };
        db.Buildings.Add(building);
        await db.SaveChangesAsync();

        var dto = await BuildingQuery().FirstAsync(x => x.Id == building.Id);
        return CreatedAtAction(nameof(GetById), new { id = building.Id }, dto);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<BuildingDto>> Update(long id, BuildingRequest request)
    {
        var building = await db.Buildings.FindAsync(id);
        if (building is null) return NotFound();

        var error = await ValidateAsync(request, id);
        if (error is not null) return error;

        building.CampusId = request.CampusId;
        building.Code = request.Code.Trim();
        building.Name = request.Name.Trim();
        building.Note = request.Note;
        building.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await BuildingQuery().FirstAsync(x => x.Id == id);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var building = await db.Buildings.FindAsync(id);
        if (building is null) return NotFound();

        var hasFloors = await db.Floors.AnyAsync(f => f.BuildingId == id);
        if (hasFloors)
        {
            return Problem(
                title: "Cannot delete building",
                detail: "This building still has floors. Delete the floors first.",
                statusCode: StatusCodes.Status409Conflict);
        }

        db.Buildings.Remove(building);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ប្រើទាំង Create (currentId = 0) និង Update (currentId = Id របស់ខ្លួន)
    private async Task<ActionResult?> ValidateAsync(BuildingRequest request, long currentId = 0)
    {
        var campusExists = await db.Campuses.AnyAsync(c => c.Id == request.CampusId);
        if (!campusExists)
        {
            return Problem(
                title: "Campus not found",
                detail: $"Campus {request.CampusId} does not exist.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var code = request.Code.Trim();
        var duplicate = await db.Buildings.AnyAsync(b =>
            b.CampusId == request.CampusId && b.Code == code && b.Id != currentId);
        if (duplicate)
        {
            return Problem(
                title: "Duplicate code",
                detail: $"Building code '{code}' already exists in this campus.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return null;
    }
}