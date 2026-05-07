using APBD_PJATK_Cw3_s27565.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_PJATK_Cw3_s27565.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private static int roomsCounter = 5;
    public static List<Room> _rooms=new ()
    {
        new Room
        {
            Id = 1,
            Name = "Sala 101",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 18,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 2,
            Name = "Lab 204",
            BuildingCode = "B",
            Floor = 2,
            Capacity = 24,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 3,
            Name = "Sala 305",
            BuildingCode = "A",
            Floor = 3,
            Capacity = 35,
            HasProjector = false,
            IsActive = true
        },
        new Room
        {
            Id = 4,
            Name = "Audytorium 1",
            BuildingCode = "C",
            Floor = 0,
            Capacity = 80,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 5,
            Name = "Sala 012",
            BuildingCode = "B",
            Floor = 0,
            Capacity = 12,
            HasProjector = false,
            IsActive = false
        }
    };

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly,
        [FromQuery] string? buildingCode)
    {
        var query = _rooms.AsQueryable();

        if (minCapacity.HasValue)
        {
            query = query.Where(room => room.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            query = query.Where(room => room.HasProjector == hasProjector.Value);
        }

        if (activeOnly == true)
        {
            query = query.Where(room => room.IsActive);
        }

        if (buildingCode != null)
        {
            query = query.Where(room => room.BuildingCode == buildingCode);
        }

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById([FromRoute] int id)
    {
        Room? roomInMemory = _rooms.FirstOrDefault(room => room.Id == id);
        if(roomInMemory is null)
            return NotFound($"Room with {id} not found");
        return Ok(roomInMemory);
    }
    [HttpGet("buildings/{buildingCode}")]
    public IActionResult GetByBuildingCode([FromRoute] string buildingCode)
    {
        var rooms=_rooms.Where(room => room.BuildingCode == buildingCode);
        if (rooms.Count() == 0)
        {
            return NotFound();
        }

        return Ok(rooms.ToList());
    }

    [HttpPost]
    public IActionResult Create([FromBody] Room room)
    {
        room.Id = roomsCounter++;
        _rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult Update([FromRoute] int id, [FromBody] Room room)
    {
        int  roomInMemoryIndex = _rooms.FindIndex(roomInList => roomInList.Id == id);
        if (roomInMemoryIndex == -1)
        {
            return NotFound($"Room with {id} not found");
        }
        _rooms[roomInMemoryIndex] = room;
        return Ok(room);
    }
    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        int roomInMemoryIndex = _rooms.FindIndex(room => room.Id == id);
        if (roomInMemoryIndex == -1)
        {
            return NotFound($"Room with {id} not found");
        }
        if(ReservationsController._reservations.Any(reservation 
               => reservation.RoomId == id && reservation.Date>=DateOnly.FromDateTime(DateTime.Now)
               && reservation.EndTime >= TimeOnly.FromDateTime(DateTime.Now))){
            return Conflict("Cannot remove room that reservated");
    }
        _rooms.RemoveAt(roomInMemoryIndex);
        return NoContent();
    }



}