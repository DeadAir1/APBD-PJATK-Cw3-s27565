using APBD_PJATK_Cw3_s27565.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_PJATK_Cw3_s27565.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private static int reservationsCounter = 5;
    public static List<Reservation> _reservations=new(){
        new Reservation
        {
            Id = 1,
            RoomId = 1,
            OrganizerName = "Jan Nowak",
            Topic = "Wprowadzenie do C#",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(10, 30),
            Status = "planned"
        },
        new Reservation
        {
            Id = 2,
            RoomId = 2,
            OrganizerName = "Anna Kowalska",
            Topic = "Warsztaty z HTTP i REST",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(12, 30),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 3,
            RoomId = 3,
            OrganizerName = "Piotr Zielinski",
            Topic = "Podstawy baz danych",
            Date = new DateOnly(2026, 5, 11),
            StartTime = new TimeOnly(13, 0),
            EndTime = new TimeOnly(15, 0),
            Status = "planned"
        },
        new Reservation
        {
            Id = 4,
            RoomId = 4,
            OrganizerName = "Maria Wisniewska",
            Topic = "Prezentacja projektow koncowych",
            Date = new DateOnly(2026, 5, 12),
            StartTime = new TimeOnly(11, 0),
            EndTime = new TimeOnly(14, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 5,
            RoomId = 2,
            OrganizerName = "Tomasz Lewandowski",
            Topic = "Konsultacje z ASP.NET Core",
            Date = new DateOnly(2026, 5, 10),
            StartTime = new TimeOnly(13, 0),
            EndTime = new TimeOnly(14, 30),
            Status = "planned"
        }
    };
    
    [HttpGet]
    public IActionResult Get(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> query =_reservations;
        if (date.HasValue)
        {
            query= query.Where(r => r.Date == date.Value);
        }

        if (status is not null )
        {
            if (!Reservation.AllowedStatuses.Contains(status))
                return BadRequest($"Status {status} is not allowed");

            query = query.Where(r => r.Status == status);
        }

        if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult Get([FromRoute] int id)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if(reservation is null)
            return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Reservation reservation)
    {
        if (reservation.StartTime > reservation.EndTime)
        {
            return BadRequest($"Start time must be before end time");
        }

        if (RoomsController._rooms.FirstOrDefault(r => r.Id == reservation.RoomId) is null)
        {
            return BadRequest($"Room with {reservation.RoomId} not found");
        }

        if (!RoomsController._rooms.First(r => r.Id == reservation.RoomId).IsActive)
        {
            return BadRequest($"Room with {reservation.RoomId} is not active");
        }

        if (_reservations.Any(r => r.Date == reservation.Date && r.RoomId == reservation.RoomId))
        {
            var reservInMemory=_reservations.FirstOrDefault(r => r.Date == reservation.Date && r.RoomId == reservation.RoomId);
            if (!(reservation.StartTime >= reservInMemory.EndTime || reservInMemory.StartTime >= reservation.EndTime))
            {
                return Conflict($"Reservation slot is already occupied");
            }
        }

        reservation.Id = reservationsCounter++;
        _reservations.Add(reservation);
        return CreatedAtAction(nameof(Get), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult Put([FromRoute] int id, [FromBody] Reservation reservation)
    {
       int reservationInMemoryIndex =
            _reservations.FindIndex(reservationInList => reservationInList.Id == id);
        if(reservationInMemoryIndex== -1)
            return NotFound($"Reservation with {id} not found");
        _reservations[reservationInMemoryIndex] = reservation;
        return Ok(reservation);
    }
    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        int reservationInMemoryIndex =
            _reservations.FindIndex(reservationInList => reservationInList.Id == id);
        if(reservationInMemoryIndex== -1)
            return NotFound($"Reservation with {id} not found");
        _reservations.RemoveAt(reservationInMemoryIndex);
        return Ok();
    }


}