using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppApi.Data;
using WebAppApi.Models;

namespace WebAppApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FloorsController(AppDbContext db) : ControllerBase
{
    private IQueryable<FloorDto> FloorQuery() =>
        from f in db.Floors
        join b in db.Buildings on f.BuildingId equals b.Id
        select new FloorDto
        {
            Id = f.Id,
            BuildingId = f.BuildingId,
            BuildingName = b.Name,
            Code = f.Code,
            Name = f.Name,
            Note = f.Note
        };

    // GET /api/floors  ឬ  /api/floors?buildingId=1
    [HttpGet]
    public async Task<ActionResult<List<FloorDto>>> GetAll([FromQuery] long? buildingId)
    {
        var query = FloorQuery();
        if (buildingId.HasValue)
        {
            query = query.Where(x => x.BuildingId == buildingId.Value);
        }

        return await query.OrderBy(x => x.Id).ToListAsync();
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<FloorDto>> GetById(long id)
    {
        var dto = await FloorQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (dto is null) return NotFound();
        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<FloorDto>> Create(FloorRequest request)
    {
        var error = await ValidateAsync(request);
        if (error is not null) return error;

        var floor = new Floor
        {
            BuildingId = request.BuildingId,
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Note = request.Note,
            Active = true
        };
        db.Floors.Add(floor);
        await db.SaveChangesAsync();

        var dto = await FloorQuery().FirstAsync(x => x.Id == floor.Id);
        return CreatedAtAction(nameof(GetById), new { id = floor.Id }, dto);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<FloorDto>> Update(long id, FloorRequest request)
    {
        var floor = await db.Floors.FindAsync(id);
        if (floor is null) return NotFound();

        var error = await ValidateAsync(request, id);
        if (error is not null) return error;

        floor.BuildingId = request.BuildingId;
        floor.Code = request.Code.Trim();
        floor.Name = request.Name.Trim();
        floor.Note = request.Note;
        floor.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await FloorQuery().FirstAsync(x => x.Id == id);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var floor = await db.Floors.FindAsync(id);
        if (floor is null) return NotFound();

        var hasRooms = await db.Rooms.AnyAsync(r => r.FloorId == id);
        if (hasRooms)
        {
            return Problem(
                title: "Cannot delete floor",
                detail: "This floor still has rooms. Delete the rooms first.",
                statusCode: StatusCodes.Status409Conflict);
        }

        db.Floors.Remove(floor);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<ActionResult?> ValidateAsync(FloorRequest request, long currentId = 0)
    {
        var buildingExists = await db.Buildings.AnyAsync(b => b.Id == request.BuildingId);
        if (!buildingExists)
        {
            return Problem(
                title: "Building not found",
                detail: $"Building {request.BuildingId} does not exist.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        // code ត្រូវមិនស្ទួនតែក្នុង building តែមួយប៉ុណ្ណោះ
        var code = request.Code.Trim();
        var duplicate = await db.Floors.AnyAsync(f =>
            f.BuildingId == request.BuildingId && f.Code == code && f.Id != currentId);
        if (duplicate)
        {
            return Problem(
                title: "Duplicate code",
                detail: $"Floor code '{code}' already exists in this building.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return null;
    }
}