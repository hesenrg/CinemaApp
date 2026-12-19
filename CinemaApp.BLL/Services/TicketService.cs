using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IMovieRepository _movieRepository;

    public TicketService(RepositoryFactory factory)
    {
        _ticketRepository = factory.CreateTicketRepository();
        _sessionRepository = factory.CreateSessionRepository();
        _movieRepository = factory.CreateMovieRepository();
    }

    public TicketDto? GetById(int id)
    {
        var ticket = _ticketRepository.GetById(id);
        if (ticket == null) return null;

        var session = _sessionRepository.GetById(ticket.SessionId);
        var movie = session != null ? _movieRepository.GetById(session.MovieId) : null;
        return MapToDto(ticket, session, movie);
    }

    public List<TicketDto> GetBySessionId(int sessionId)
    {
        var session = _sessionRepository.GetById(sessionId);
        if (session == null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");

        var movie = _movieRepository.GetById(session.MovieId);

        return _ticketRepository.GetAll()
            .Where(t => t.SessionId == sessionId)
            .OrderBy(t => t.Row)
            .ThenBy(t => t.Seat)
            .Select(t => MapToDto(t, session, movie))
            .ToList();
    }

    public HashSet<(int Row, int Seat)> GetSoldSeats(int sessionId)
    {
        var session = _sessionRepository.GetById(sessionId);
        if (session == null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");

        return _ticketRepository.GetAll()
            .Where(t => t.SessionId == sessionId)
            .Select(t => (t.Row, t.Seat))
            .ToHashSet();
    }

    public TicketDto SellTicket(int sessionId, int row, int seat, string customerName, int customerAge)
    {
        var session = _sessionRepository.GetById(sessionId);
        if (session == null)
            throw new BusinessException($"{sessionId} nömrəli seans tapılmadı");

        if (session.StartTime <= DateTime.Now)
            throw new BusinessException("Seans artıq başlayıb");

        if (row < 1 || row > 5 || seat < 1 || seat > 8)
            throw new BusinessException("Sıra 1–5, yer 1–8 arasında olmalıdır");

        bool isTaken = _ticketRepository.GetAll()
            .Any(t => t.SessionId == sessionId && t.Row == row && t.Seat == seat);
        if (isTaken)
            throw new BusinessException($"Sıra {row}, yer {seat} artıq satılıb");

        var movie = _movieRepository.GetById(session.MovieId);
        if (movie != null && customerAge < movie.AgeLimit)
            throw new BusinessException($"Bu film {movie.AgeLimit}+ yaş üçündür");

        if (string.IsNullOrWhiteSpace(customerName))
            throw new BusinessException("Müştərinin adı boş ola bilməz");

        var ticket = new Ticket
        {
            SessionId = sessionId,
            Row = row,
            Seat = seat,
            CustomerName = customerName.Trim(),
            Price = session.Price,
            SoldAt = DateTime.Now
        };

        _ticketRepository.Add(ticket);
        return MapToDto(ticket, session, movie);
    }

    public TicketDto RefundTicket(int ticketId)
    {
        var ticket = _ticketRepository.GetById(ticketId);
        if (ticket == null)
            throw new BusinessException($"{ticketId} nömrəli bilet tapılmadı");

        var session = _sessionRepository.GetById(ticket.SessionId);
        if (session == null)
            throw new BusinessException("Biletə aid seans tapılmadı");

        if (session.StartTime - DateTime.Now < TimeSpan.FromMinutes(60))
            throw new BusinessException("Seansa 60 dəqiqədən az qalıb, bilet qaytarıla bilməz");

        var movie = _movieRepository.GetById(session.MovieId);
        var dto = MapToDto(ticket, session, movie);

        _ticketRepository.Delete(ticketId);
        return dto;
    }

    private static TicketDto MapToDto(Ticket t, Session? session, Movie? movie) => new()
    {
        Id = t.Id,
        SessionId = t.SessionId,
        MovieTitle = movie?.Title ?? "Naməlum film",
        Hall = session?.Hall ?? 0,
        SessionStartTime = session?.StartTime ?? DateTime.MinValue,
        Row = t.Row,
        Seat = t.Seat,
        CustomerName = t.CustomerName,
        Price = t.Price,
        SoldAt = t.SoldAt
    };
}
