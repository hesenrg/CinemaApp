using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemoryTicketRepository : ITicketRepository
{
    private static readonly List<Ticket> _tickets = new()
    {
        new Ticket { Id = 1, SessionId = 2, Row = 1, Seat = 3, CustomerName = "Rəşad", Price = 9.00m, SoldAt = DateTime.Now.AddHours(-2) },
        new Ticket { Id = 2, SessionId = 2, Row = 1, Seat = 4, CustomerName = "Aynur", Price = 9.00m, SoldAt = DateTime.Now.AddHours(-2) },
        new Ticket { Id = 3, SessionId = 2, Row = 2, Seat = 5, CustomerName = "Kənan", Price = 9.00m, SoldAt = DateTime.Now.AddHours(-1) },
        new Ticket { Id = 4, SessionId = 1, Row = 3, Seat = 4, CustomerName = "Leyla", Price = 10.00m, SoldAt = DateTime.Now.AddHours(-1) }
    };

    public List<Ticket> GetAll()
    {
        return _tickets.Select(t => new Ticket
        {
            Id = t.Id,
            SessionId = t.SessionId,
            Row = t.Row,
            Seat = t.Seat,
            CustomerName = t.CustomerName,
            Price = t.Price,
            SoldAt = t.SoldAt
        }).ToList();
    }

    public Ticket? GetById(int id)
    {
        var t = _tickets.FirstOrDefault(x => x.Id == id);
        if (t == null) return null;

        return new Ticket
        {
            Id = t.Id,
            SessionId = t.SessionId,
            Row = t.Row,
            Seat = t.Seat,
            CustomerName = t.CustomerName,
            Price = t.Price,
            SoldAt = t.SoldAt
        };
    }

    public void Add(Ticket ticket)
    {
        ticket.Id = _tickets.Count == 0 ? 1 : _tickets.Max(t => t.Id) + 1;
        _tickets.Add(ticket);
    }

    public void Delete(int id)
    {
        var existing = _tickets.FirstOrDefault(t => t.Id == id);
        if (existing != null)
        {
            _tickets.Remove(existing);
        }
    }
}
