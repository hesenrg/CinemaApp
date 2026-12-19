using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemoryMovieRepository : IMovieRepository
{
    private static readonly List<Movie> _movies = new()
    {
        new Movie { Id = 1, Title = "Son qatar", Genre = "Triller", DurationMinutes = 118, AgeLimit = 16 },
        new Movie { Id = 2, Title = "Dəniz feneri", Genre = "Dram", DurationMinutes = 105, AgeLimit = 12 },
        new Movie { Id = 3, Title = "Kosmik səyahət", Genre = "Fantastika", DurationMinutes = 142, AgeLimit = 12 },
        new Movie { Id = 4, Title = "Meşə dostları", Genre = "Cizgi film", DurationMinutes = 85, AgeLimit = 0 }
    };

    public List<Movie> GetAll()
    {
        return _movies.Select(m => new Movie
        {
            Id = m.Id,
            Title = m.Title,
            Genre = m.Genre,
            DurationMinutes = m.DurationMinutes,
            AgeLimit = m.AgeLimit
        }).ToList();
    }

    public Movie? GetById(int id)
    {
        var m = _movies.FirstOrDefault(x => x.Id == id);
        if (m == null) return null;

        return new Movie
        {
            Id = m.Id,
            Title = m.Title,
            Genre = m.Genre,
            DurationMinutes = m.DurationMinutes,
            AgeLimit = m.AgeLimit
        };
    }

    public void Add(Movie movie)
    {
        movie.Id = _movies.Count == 0 ? 1 : _movies.Max(m => m.Id) + 1;
        _movies.Add(movie);
    }

    public void Update(Movie movie)
    {
        var existing = _movies.FirstOrDefault(m => m.Id == movie.Id);
        if (existing != null)
        {
            existing.Title = movie.Title;
            existing.Genre = movie.Genre;
            existing.DurationMinutes = movie.DurationMinutes;
            existing.AgeLimit = movie.AgeLimit;
        }
    }

    public void Delete(int id)
    {
        var existing = _movies.FirstOrDefault(m => m.Id == id);
        if (existing != null)
        {
            _movies.Remove(existing);
        }
    }
}
