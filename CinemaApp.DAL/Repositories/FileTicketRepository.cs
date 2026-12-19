using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileTicketRepository : ITicketRepository
{
    private readonly string _filePath;
    private const string DateFormat = "yyyy-MM-dd HH:mm";

    public FileTicketRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "CinemaApp");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "tickets.txt");
    }

    public List<Ticket> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<Ticket>();

        var tickets = new List<Ticket>();
        foreach (var line in File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split('|');
            if (parts.Length < 7) continue;

            tickets.Add(new Ticket
            {
                Id = int.Parse(parts[0]),
                SessionId = int.Parse(parts[1]),
                Row = int.Parse(parts[2]),
                Seat = int.Parse(parts[3]),
                CustomerName = parts[4],
                Price = decimal.Parse(parts[5], CultureInfo.InvariantCulture),
                SoldAt = DateTime.ParseExact(parts[6], DateFormat, CultureInfo.InvariantCulture)
            });
        }
        return tickets;
    }

    public Ticket? GetById(int id) => GetAll().FirstOrDefault(t => t.Id == id);

    public void Add(Ticket ticket)
    {
        var tickets = GetAll();
        ticket.Id = tickets.Count == 0 ? 1 : tickets.Max(t => t.Id) + 1;
        tickets.Add(ticket);
        SaveAll(tickets);
    }

    public void Delete(int id)
    {
        var tickets = GetAll();
        var existing = tickets.FirstOrDefault(t => t.Id == id);
        if (existing != null)
        {
            tickets.Remove(existing);
            SaveAll(tickets);
        }
    }

    private void SaveAll(List<Ticket> tickets)
    {
        var lines = tickets.Select(t =>
            string.Format(CultureInfo.InvariantCulture,
                "{0}|{1}|{2}|{3}|{4}|{5:0.00}|{6}",
                t.Id,
                t.SessionId,
                t.Row,
                t.Seat,
                t.CustomerName,
                t.Price,
                t.SoldAt.ToString(DateFormat, CultureInfo.InvariantCulture)));
        File.WriteAllLines(_filePath, lines);
    }
}
