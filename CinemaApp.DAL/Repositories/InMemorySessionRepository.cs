using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemorySessionRepository : ISessionRepository
{
    private static readonly List<Session> _sessions = new()
    {
        new Session { Id = 1, MovieId = 1, Hall = 1, StartTime = DateTime.Today.AddHours(19), Price = 10.00m },
        new Session { Id = 2, MovieId = 3, Hall = 2, StartTime = DateTime.Today.AddHours(18).AddMinutes(30), Price = 9.00m },
        new Session { Id = 3, MovieId = 4, Hall = 3, StartTime = DateTime.Today.AddHours(12), Price = 5.00m },
        new Session { Id = 4, MovieId = 2, Hall = 1, StartTime = DateTime.Today.AddHours(21).AddMinutes(30), Price = 8.00m }
    };

    public List<Session> GetAll()
    {
        return _sessions.Select(s => new Session
        {
            Id = s.Id,
            MovieId = s.MovieId,
            Hall = s.Hall,
            StartTime = s.StartTime,
            Price = s.Price
        }).ToList();
    }

    public Session? GetById(int id)
    {
        var s = _sessions.FirstOrDefault(x => x.Id == id);
        if (s == null) return null;

        return new Session
        {
            Id = s.Id,
            MovieId = s.MovieId,
            Hall = s.Hall,
            StartTime = s.StartTime,
            Price = s.Price
        };
    }

    public void Add(Session session)
    {
        session.Id = _sessions.Count == 0 ? 1 : _sessions.Max(s => s.Id) + 1;
        _sessions.Add(session);
    }

    public void Update(Session session)
    {
        var existing = _sessions.FirstOrDefault(s => s.Id == session.Id);
        if (existing != null)
        {
            existing.MovieId = session.MovieId;
            existing.Hall = session.Hall;
            existing.StartTime = session.StartTime;
            existing.Price = session.Price;
        }
    }

    public void Delete(int id)
    {
        var existing = _sessions.FirstOrDefault(s => s.Id == id);
        if (existing != null)
        {
            _sessions.Remove(existing);
        }
    }
}
