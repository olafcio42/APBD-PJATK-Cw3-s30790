using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Data;
using TrainingCenter.Models;

namespace TrainingCenter.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrEmpty(status))
            reservations = reservations.Where(r =>
                r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Reservation reservation)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
            return NotFound($"Room with id {reservation.RoomId} does not exist.");

        if (!room.IsActive)
            return BadRequest("Cannot reserve an inactive room.");

        bool conflict = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date   == reservation.Date   &&
            r.Status != "cancelled"         &&
            r.StartTime < reservation.EndTime &&
            reservation.StartTime < r.EndTime);

        if (conflict)
            return Conflict("The reservation overlaps with an existing one.");

        reservation.Id = DataStore.NextReservationId();
        DataStore.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Reservation updated)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound();

        bool conflict = DataStore.Reservations.Any(r =>
            r.Id     != id                   &&
            r.RoomId == updated.RoomId       &&
            r.Date   == updated.Date         &&
            r.Status != "cancelled"          &&
            r.StartTime < updated.EndTime    &&
            updated.StartTime < r.EndTime);

        if (conflict)
            return Conflict("The updated reservation overlaps with an existing one.");

        reservation.RoomId        = updated.RoomId;
        reservation.OrganizerName = updated.OrganizerName;
        reservation.Topic         = updated.Topic;
        reservation.Date          = updated.Date;
        reservation.StartTime     = updated.StartTime;
        reservation.EndTime       = updated.EndTime;
        reservation.Status        = updated.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound();

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }
}
