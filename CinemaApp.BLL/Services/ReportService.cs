using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class ReportService
{
    private readonly IMovieRepository _movieRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly ITicketRepository _ticketRepository;

    public ReportService(RepositoryFactory factory)
    {
        _movieRepository = factory.CreateMovieRepository();
        _sessionRepository = factory.CreateSessionRepository();
        _ticketRepository = factory.CreateTicketRepository();
    }

    // F11: Film üzrə gəlir (ən çox qazanan yuxarıda)
    public List<MovieRevenueDto> GetRevenueByMovie()
    {
        var movies = _movieRepository.GetAll();
        var sessions = _sessionRepository.GetAll().ToDictionary(s => s.Id);
        var tickets = _ticketRepository.GetAll();

        // Hər bileti öz seansı vasitəsilə filmin Id-sinə bağlayırıq
        var ticketsByMovie = tickets
            .Where(t => sessions.ContainsKey(t.SessionId))
            .GroupBy(t => sessions[t.SessionId].MovieId)
            .ToDictionary(
                g => g.Key,
                g => new { Count = g.Count(), Revenue = g.Sum(t => t.Price) }
            );

        return movies
            .Select(m => new MovieRevenueDto
            {
                MovieId = m.Id,
                MovieTitle = m.Title,
                TicketsSold = ticketsByMovie.TryGetValue(m.Id, out var stats) ? stats.Count : 0,
                TotalRevenue = ticketsByMovie.TryGetValue(m.Id, out var rev) ? rev.Revenue : 0m
            })
            .OrderByDescending(r => r.TotalRevenue)
            .ThenBy(r => r.MovieTitle)
            .ToList();
    }
}
