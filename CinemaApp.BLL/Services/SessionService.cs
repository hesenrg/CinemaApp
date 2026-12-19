using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IMovieRepository _movieRepository;
    private readonly ITicketRepository _ticketRepository;

    public SessionService(RepositoryFactory factory)
    {
        _sessionRepository = factory.CreateSessionRepository();
        _movieRepository = factory.CreateMovieRepository();
        _ticketRepository = factory.CreateTicketRepository();
    }

    public List<SessionDto> GetAll()
    {
        var movies = _movieRepository.GetAll().ToDictionary(m => m.Id);
        var tickets = _ticketRepository.GetAll();

        return _sessionRepository.GetAll()
            .OrderBy(s => s.StartTime)
            .Select(s => MapToDto(s, movies, tickets))
            .ToList();
    }

    public List<SessionDto> GetTodaySessions()
    {
        return GetAll()
            .Where(s => s.StartTime.Date == DateTime.Today)
            .ToList();
    }

    public SessionDto? GetById(int id)
    {
        var session = _sessionRepository.GetById(id);
        if (session == null) return null;

        var movies = _movieRepository.GetAll().ToDictionary(m => m.Id);
        var tickets = _ticketRepository.GetAll();
        return MapToDto(session, movies, tickets);
    }

    public void Add(SessionDto dto)
    {
        ValidateSession(dto, isUpdate: false);

        var session = new Session
        {
            MovieId = dto.MovieId,
            Hall = dto.Hall,
            StartTime = dto.StartTime,
            Price = dto.Price
        };

        _sessionRepository.Add(session);
    }

    public void Update(SessionDto dto)
    {
        var existing = _sessionRepository.GetById(dto.Id);
        if (existing == null)
            throw new BusinessException($"{dto.Id} nömrəli seans tapılmadı");

        int soldCount = _ticketRepository.GetAll().Count(t => t.SessionId == dto.Id);
        if (soldCount > 0 && (existing.MovieId != dto.MovieId || existing.Hall != dto.Hall))
            throw new BusinessException($"Bu seansa {soldCount} bilet satılıb, filmi və ya zalı dəyişdirilə bilməz");

        ValidateSession(dto, isUpdate: true);

        existing.MovieId = dto.MovieId;
        existing.Hall = dto.Hall;
        existing.StartTime = dto.StartTime;
        existing.Price = dto.Price;

        _sessionRepository.Update(existing);
    }

    public void Delete(int id)
    {
        var existing = _sessionRepository.GetById(id);
        if (existing == null)
            throw new BusinessException($"{id} nömrəli seans tapılmadı");

        int soldCount = _ticketRepository.GetAll().Count(t => t.SessionId == id);
        if (soldCount > 0)
            throw new BusinessException($"Bu seansa {soldCount} bilet satılıb");

        _sessionRepository.Delete(id);
    }

    private void ValidateSession(SessionDto dto, bool isUpdate)
    {
        var movie = _movieRepository.GetById(dto.MovieId);
        if (movie == null)
            throw new BusinessException($"{dto.MovieId} nömrəli film tapılmadı");

        if (dto.Hall < 1 || dto.Hall > 3)
            throw new BusinessException("Belə zal yoxdur");

        if (dto.Price <= 0)
            throw new BusinessException("Qiymət 0-dan böyük olmalıdır");

        if (dto.StartTime < DateTime.Now)
            throw new BusinessException("Seans keçmiş vaxtda ola bilməz");

        DateTime newStart = dto.StartTime;
        DateTime newEnd = newStart.AddMinutes(movie.DurationMinutes + 15);

        var allMovies = _movieRepository.GetAll().ToDictionary(m => m.Id);
        var hallSessions = _sessionRepository.GetAll()
            .Where(s => s.Hall == dto.Hall && (!isUpdate || s.Id != dto.Id));

        foreach (var other in hallSessions)
        {
            int otherDuration = allMovies.TryGetValue(other.MovieId, out var om) ? om.DurationMinutes : 0;
            string otherTitle = om?.Title ?? "Naməlum film";

            DateTime otherStart = other.StartTime;
            DateTime otherEnd = otherStart.AddMinutes(otherDuration + 15);

            if (newStart < otherEnd && otherStart < newEnd)
            {
                throw new BusinessException(
                    $"Zal {dto.Hall} bu vaxtda məşğuldur: {otherStart:HH:mm}–{otherEnd:HH:mm} '{otherTitle}'");
            }
        }
    }

    private static SessionDto MapToDto(Session s, Dictionary<int, Movie> movies, List<Ticket> tickets)
    {
        movies.TryGetValue(s.MovieId, out var movie);
        int duration = movie?.DurationMinutes ?? 0;

        return new SessionDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            MovieTitle = movie?.Title ?? "Naməlum film",
            Hall = s.Hall,
            StartTime = s.StartTime,
            EndTime = s.StartTime.AddMinutes(duration + 15),
            Price = s.Price,
            SoldCount = tickets.Count(t => t.SessionId == s.Id)
        };
    }
}
