using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileSessionRepository : ISessionRepository
{
    private readonly string _filePath;
    private const string DateFormat = "yyyy-MM-dd HH:mm";

    public FileSessionRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "sessions.txt");
    }

    public List<Session> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<Session>();

        var sessions = new List<Session>();
        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split('|');
            if (parts.Length < 5) continue;

            sessions.Add(new Session
            {
                Id = int.Parse(parts[0]),
                MovieId = int.Parse(parts[1]),
                Hall = int.Parse(parts[2]),
                StartTime = DateTime.ParseExact(parts[3], DateFormat, CultureInfo.InvariantCulture),
                Price = decimal.Parse(parts[4], CultureInfo.InvariantCulture)
            });
        }
        return sessions;
    }

    public Session? GetById(int id) => GetAll().FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        var sessions = GetAll();
        session.Id = sessions.Count == 0 ? 1 : sessions.Max(s => s.Id) + 1;
        sessions.Add(session);
        SaveAll(sessions);
    }

    public void Update(Session session)
    {
        var sessions = GetAll();
        var existing = sessions.FirstOrDefault(s => s.Id == session.Id);
        if (existing != null)
        {
            existing.MovieId = session.MovieId;
            existing.Hall = session.Hall;
            existing.StartTime = session.StartTime;
            existing.Price = session.Price;
            SaveAll(sessions);
        }
    }

    public void Delete(int id)
    {
        var sessions = GetAll();
        var existing = sessions.FirstOrDefault(s => s.Id == id);
        if (existing != null)
        {
            sessions.Remove(existing);
            SaveAll(sessions);
        }
    }

    private void SaveAll(List<Session> sessions)
    {
        var lines = sessions.Select(s =>
            string.Format(CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4:0.00}",
                s.Id,
                s.MovieId,
                s.Hall,
                s.StartTime.ToString(DateFormat, CultureInfo.InvariantCulture),
                s.Price));
        File.WriteAllLines(_filePath, lines);
    }
}
