using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppApi.Data;
using WebAppApi.Models;

namespace WebAppApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(AppDbContext db) : ControllerBase
{
    // room -> floor -> building និង room -> room type
    private IQueryable<RoomDto> RoomQuery() =>
        from r in db.Rooms
        join f in db.Floors on r.FloorId equals f.Id
        join b in db.Buildings on f.BuildingId equals b.Id
        join t in db.RoomTypes on r.RoomTypeId equals t.Id
        select new RoomDto
        {
            Id = r.Id,
            FloorId = r.FloorId,
            FloorName = f.Name,
            BuildingId = b.Id,
            BuildingName = b.Name,
            RoomTypeId = r.RoomTypeId,
            RoomTypeName = t.Name,
            Code = r.Code,
            Name = r.Name,
            Capacity = r.Capacity,
            Note = r.Note
        };

    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetAll()
    {
        return await RoomQuery().OrderBy(x => x.Id).ToListAsync();
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RoomDto>> GetById(long id)
    {
        var dto = await RoomQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (dto is null) return NotFound();
        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(RoomRequest request)
    {
        var error = await ValidateAsync(request);
        if (error is not null) return error;

        var room = new Room
        {
            FloorId = request.FloorId,
            RoomTypeId = request.RoomTypeId,
            Code = request.Code.Trim(),
            Name = request.Name.Trim(),
            Capacity = request.Capacity,
            Note = request.Note,
            Active = true
        };
        db.Rooms.Add(room);
        await db.SaveChangesAsync();

        var dto = await RoomQuery().FirstAsync(x => x.Id == room.Id);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, dto);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<RoomDto>> Update(long id, RoomRequest request)
    {
        var room = await db.Rooms.FindAsync(id);
        if (room is null) return NotFound();

        var error = await ValidateAsync(request, id);
        if (error is not null) return error;

        room.FloorId = request.FloorId;
        room.RoomTypeId = request.RoomTypeId;
        room.Code = request.Code.Trim();
        room.Name = request.Name.Trim();
        room.Capacity = request.Capacity;
        room.Note = request.Note;
        room.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await RoomQuery().FirstAsync(x => x.Id == id);
    }

    // room លុបបានដោយមិនចាំបាច់ពិនិត្យអ្វីបន្ថែម
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var room = await db.Rooms.FindAsync(id);
        if (room is null) return NotFound();

        db.Rooms.Remove(room);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<ActionResult?> ValidateAsync(RoomRequest request, long currentId = 0)
    {
        var floorExists = await db.Floors.AnyAsync(f => f.Id == request.FloorId);
        if (!floorExists)
        {
            return Problem(
                title: "Floor not found",
                detail: $"Floor {request.FloorId} does not exist.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var roomTypeExists = await db.RoomTypes.AnyAsync(t => t.Id == request.RoomTypeId);
        if (!roomTypeExists)
        {
            return Problem(
                title: "Room type not found",
                detail: $"Room type {request.RoomTypeId} does not exist.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        // code មិនអាចស្ទួនលើ floor តែមួយ
        var code = request.Code.Trim();
        var duplicate = await db.Rooms.AnyAsync(r =>
            r.FloorId == request.FloorId && r.Code == code && r.Id != currentId);
        if (duplicate)
        {
            return Problem(
                title: "Duplicate code",
                detail: $"Room code '{code}' already exists on this floor.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return null;
    }
}