using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab_8.Models;

namespace Lab_8.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TicketsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Tickets/lookups
    [HttpGet("lookups")]
    public async Task<IActionResult> GetLookups()
    {
        var passengers = await _context.Passengers.ToListAsync();
        var trains = await _context.Trains.Include(t => t.Destination).ToListAsync();
        var carriageTypes = await _context.CarriageTypes.ToListAsync();

        return Ok(new { passengers, trains, carriageTypes });
    }

    // GET: api/Tickets
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ticket>>> GetTickets()
    {
        return await _context.Tickets
            .Include(t => t.Passenger)
            .Include(t => t.CarriageType)
            .Include(t => t.Train)
                .ThenInclude(tr => tr!.Destination)
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    // POST: api/Tickets
    [HttpPost]
    public async Task<ActionResult<Ticket>> CreateTicket([FromBody] Ticket ticket)
    {
        ticket.Id = 0;
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();
        return Ok(ticket);
    }

    // PUT: api/Tickets/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTicket(int id, [FromBody] Ticket ticket)
    {
        var existing = await _context.Tickets.FindAsync(id);
        if (existing == null) return NotFound();

        existing.PassengerId = ticket.PassengerId;
        existing.TrainId = ticket.TrainId;
        existing.CarriageNumber = ticket.CarriageNumber;
        existing.CarriageTypeId = ticket.CarriageTypeId;
        existing.DepartureDate = ticket.DepartureDate;
        existing.UrgencySurcharge = ticket.UrgencySurcharge;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Tickets/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}