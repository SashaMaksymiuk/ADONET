using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Lab_6.Models;

namespace Lab_6.Hubs;

public class TicketsHub : Hub
{
    private readonly AppDbContext _context;

    public TicketsHub(AppDbContext context)
    {
        _context = context;
    }

    public async Task LoadInitialData()
    {
        var tickets = await GetFullTicketsAsync();
        var passengers = await _context.Passengers.ToListAsync();
        var trains = await _context.Trains.Include(t => t.Destination).ToListAsync();
        var carriageTypes = await _context.CarriageTypes.ToListAsync();

        await Clients.Caller.SendAsync("ReceiveInitialData", new
        {
            tickets,
            passengers,
            trains,
            carriageTypes
        });
    }

    public async Task CreateTicket(Ticket ticket)
    {
        ticket.Id = 0;
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var tickets = await GetFullTicketsAsync();
        await Clients.All.SendAsync("TicketsUpdated", tickets);
    }

    public async Task UpdateTicket(Ticket ticket)
    {
        var existing = await _context.Tickets.FindAsync(ticket.Id);
        if (existing == null) return;

        existing.PassengerId = ticket.PassengerId;
        existing.TrainId = ticket.TrainId;
        existing.CarriageNumber = ticket.CarriageNumber;
        existing.CarriageTypeId = ticket.CarriageTypeId;
        existing.DepartureDate = ticket.DepartureDate;
        existing.UrgencySurcharge = ticket.UrgencySurcharge;

        await _context.SaveChangesAsync();

        var tickets = await GetFullTicketsAsync();
        await Clients.All.SendAsync("TicketsUpdated", tickets);
    }

    public async Task DeleteTicket(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return;

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        var tickets = await GetFullTicketsAsync();
        await Clients.All.SendAsync("TicketsUpdated", tickets);
    }

    private async Task<List<Ticket>> GetFullTicketsAsync()
    {
        return await _context.Tickets
            .Include(t => t.Passenger)
            .Include(t => t.CarriageType)
            .Include(t => t.Train)
                .ThenInclude(tr => tr!.Destination)
            .OrderBy(t => t.Id)
            .ToListAsync();
    }
}