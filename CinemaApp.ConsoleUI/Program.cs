using System.Globalization;
using System.Text;
using CinemaApp.BLL;
using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// A5 tələbi: Buradan StorageType.File və ya StorageType.InMemory seçə bilərsən
var factory = new RepositoryFactory(StorageType.File);

var movieService = new MovieService(factory);
var sessionService = new SessionService(factory);
var ticketService = new TicketService(factory);
var reportService = new ReportService(factory);

while (true)
{
    Console.WriteLine("\n=========== KİNOTEATR KASSASI ===========");
    Console.WriteLine("1. Filmlər");
    Console.WriteLine("2. Seanslar");
    Console.WriteLine("3. Bilet kassası");
    Console.WriteLine("4. Hesabatlar");
    Console.WriteLine("0. Çıxış");
    Console.Write("Seçim: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowMoviesMenu(movieService);
            break;
        case "2":
            ShowSessionsMenu(sessionService, movieService);
            break;
        case "3":
            ShowTicketsMenu(ticketService, sessionService, movieService);
            break;
        case "4":
            ShowReportsMenu(reportService, sessionService);
            break;
        case "0":
            Console.WriteLine("Proqramdan çıxılır...");
            return;
        default:
            Console.WriteLine("Yanlış seçim!");
            break;
    }
}

// ==================== FİLMLƏR MENYUSU ====================
static void ShowMoviesMenu(MovieService movieService)
{
    while (true)
    {
        Console.WriteLine("\n----- FİLMLƏR -----");
        Console.WriteLine("1. Siyahı      2. Əlavə et     3. Yenilə");
        Console.WriteLine("4. Sil         5. Axtar        0. Geri");
        Console.Write("Seçim: ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    PrintMovies(movieService.GetAll());
                    break;

                case "2":
                    Console.Write("Filmin adı: ");
                    string title = Console.ReadLine() ?? "";
                    Console.Write("Janr: ");
                    string genre = Console.ReadLine() ?? "";
                    int duration = ReadInt("Müddət (dəq): ");
                    int ageLimit = ReadInt("Yaş həddi (0, 6, 12, 16, 18): ");

                    movieService.Add(new MovieDto
                    {
                        Title = title,
                        Genre = genre,
                        DurationMinutes = duration,
                        AgeLimit = ageLimit
                    });

                    PrintSuccess("Film uğurla əlavə olundu!");
                    break;

                case "3":
                    PrintMovies(movieService.GetAll());
                    int updateId = ReadInt("Yenilənəcək filmin Id-si: ");
                    var existing = movieService.GetById(updateId);
                    if (existing == null)
                    {
                        Console.WriteLine("Belə film tapılmadı.");
                        break;
                    }

                    Console.Write($"Yeni ad ({existing.Title}): ");
                    string newTitle = Console.ReadLine() ?? "";
                    Console.Write($"Yeni janr ({existing.Genre}): ");
                    string newGenre = Console.ReadLine() ?? "";
                    int newDuration = ReadInt($"Yeni müddət ({existing.DurationMinutes}): ");
                    int newAge = ReadInt($"Yeni yaş həddi ({existing.AgeLimit}): ");

                    movieService.Update(new MovieDto
                    {
                        Id = updateId,
                        Title = newTitle,
                        Genre = newGenre,
                        DurationMinutes = newDuration,
                        AgeLimit = newAge
                    });

                    PrintSuccess("Film yeniləndi!");
                    break;

                case "4":
                    PrintMovies(movieService.GetAll());
                    int deleteId = ReadInt("Silinəcək filmin Id-si: ");
                    movieService.Delete(deleteId);

                    PrintSuccess("Film silindi!");
                    break;

                case "5":
                    Console.Write("Axtarış sözü: ");
                    string query = Console.ReadLine() ?? "";
                    PrintMovies(movieService.SearchByTitle(query));
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }
        }
        catch (BusinessException ex)
        {
            PrintError(ex.Message);
        }
    }
}

// ==================== SEANSLAR MENYUSU ====================
static void ShowSessionsMenu(SessionService sessionService, MovieService movieService)
{
    while (true)
    {
        Console.WriteLine("\n----- SEANSLAR -----");
        Console.WriteLine("1. Siyahı              2. Əlavə et");
        Console.WriteLine("3. Yenilə              4. Sil");
        Console.WriteLine("5. Bugünkü seanslar    0. Geri");
        Console.Write("Seçim: ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    PrintSessions(sessionService.GetAll());
                    break;

                case "2":
                    Console.WriteLine("\nMövcud filmlər:");
                    PrintMovies(movieService.GetAll());

                    int movieId = ReadInt("\nFilm Id: ");
                    int hall = ReadInt("Zal (1-3): ");
                    DateTime startTime = ReadDateTime("Başlama (gg.aa.iiii ss:dd): ");
                    decimal price = ReadDecimal("Qiymət: ");

                    sessionService.Add(new SessionDto
                    {
                        MovieId = movieId,
                        Hall = hall,
                        StartTime = startTime,
                        Price = price
                    });

                    PrintSuccess("Seans uğurla əlavə olundu!");
                    break;

                case "3":
                    PrintSessions(sessionService.GetAll());
                    int updateId = ReadInt("Yenilənəcək seansın Id-si: ");
                    var existing = sessionService.GetById(updateId);
                    if (existing == null)
                    {
                        Console.WriteLine("Belə seans tapılmadı.");
                        break;
                    }

                    PrintMovies(movieService.GetAll());
                    int newMovieId = ReadInt($"Yeni Film Id ({existing.MovieId}): ");
                    int newHall = ReadInt($"Yeni Zal ({existing.Hall}): ");
                    DateTime newStart = ReadDateTime($"Yeni Başlama ({existing.StartTime:dd.MM.yyyy HH:mm}): ");
                    decimal newPrice = ReadDecimal($"Yeni Qiymət ({existing.Price:0.00}): ");

                    sessionService.Update(new SessionDto
                    {
                        Id = updateId,
                        MovieId = newMovieId,
                        Hall = newHall,
                        StartTime = newStart,
                        Price = newPrice
                    });

                    PrintSuccess("Seans yeniləndi!");
                    break;

                case "4":
                    PrintSessions(sessionService.GetAll());
                    int deleteId = ReadInt("Silinəcək seansın Id-si: ");
                    sessionService.Delete(deleteId);

                    PrintSuccess("Seans silindi!");
                    break;

                case "5":
                    PrintSessions(sessionService.GetTodaySessions());
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }
        }
        catch (BusinessException ex)
        {
            PrintError(ex.Message);
        }
    }
}

// ==================== BİLET KASSASI MENYUSU ====================
static void ShowTicketsMenu(TicketService ticketService, SessionService sessionService, MovieService movieService)
{
    while (true)
    {
        Console.WriteLine("\n----- BİLET KASSASI -----");
        Console.WriteLine("1. Oturacaq xəritəsi   2. Bilet sat");
        Console.WriteLine("3. Bileti qaytar       4. Seansın biletləri");
        Console.WriteLine("0. Geri");
        Console.Write("Seçim: ");

        string? choice = Console.ReadLine();

        try
        {
            switch (choice)
            {
                case "1":
                    PrintSessions(sessionService.GetAll());
                    int mapSessionId = ReadInt("\nSeans Id: ");
                    var mapSession = sessionService.GetById(mapSessionId);
                    if (mapSession == null)
                    {
                        Console.WriteLine("Belə seans tapılmadı.");
                        break;
                    }
                    var mapMovie = movieService.GetById(mapSession.MovieId);
                    PrintSeatMap(mapSession, mapMovie, ticketService.GetSoldSeats(mapSessionId));
                    break;

                case "2":
                    Console.WriteLine("\n----- BİLET SAT -----");
                    PrintSessions(sessionService.GetAll());
                    int sessionId = ReadInt("\nSeans Id: ");
                    var session = sessionService.GetById(sessionId);
                    if (session == null)
                    {
                        Console.WriteLine("Belə seans tapılmadı.");
                        break;
                    }

                    var movie = movieService.GetById(session.MovieId);
                    PrintSeatMap(session, movie, ticketService.GetSoldSeats(sessionId));

                    int row = ReadInt("\nSıra (1-5): ");
                    int seat = ReadInt("Yer (1-8): ");
                    Console.Write("Müştərinin adı: ");
                    string customerName = Console.ReadLine() ?? "";
                    int customerAge = ReadInt("Müştərinin yaşı: ");

                    var soldTicket = ticketService.SellTicket(sessionId, row, seat, customerName, customerAge);

                    PrintSuccess($"\nBilet satıldı: #{soldTicket.Id} | {soldTicket.MovieTitle} | {soldTicket.SessionStartTime:dd.MM.yyyy HH:mm}\n" +
                                 $"Zal {soldTicket.Hall} | Sıra {soldTicket.Row}, Yer {soldTicket.Seat} | {soldTicket.Price:0.00} AZN");
                    break;

                case "3":
                    Console.WriteLine("\n----- BİLETİ QAYTAR -----");
                    int ticketId = ReadInt("Bilet Id: ");
                    var ticket = ticketService.GetById(ticketId);
                    if (ticket == null)
                    {
                        Console.WriteLine("Belə bilet tapılmadı.");
                        break;
                    }

                    Console.WriteLine($"#{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm} | Sıra {ticket.Row}, Yer {ticket.Seat} | {ticket.CustomerName}");
                    Console.Write("Qaytarılsın? (b/x): ");
                    string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

                    if (confirm == "b")
                    {
                        var refunded = ticketService.RefundTicket(ticketId);
                        PrintSuccess($"Bilet qaytarıldı. Sıra {refunded.Row}, yer {refunded.Seat} yenidən boşdur.");
                    }
                    else
                    {
                        Console.WriteLine("Əməliyyat ləğv edildi.");
                    }
                    break;

                case "4":
                    PrintSessions(sessionService.GetAll());
                    int listSessionId = ReadInt("\nSeans Id: ");
                    var tickets = ticketService.GetBySessionId(listSessionId);

                    if (tickets.Count == 0)
                    {
                        Console.WriteLine("Bu seansa hələ bilet satılmayıb.");
                        break;
                    }

                    Console.WriteLine($"\n {"Id",-4} {"Sıra",-5} {"Yer",-5} {"Müştəri",-18} {"Qiymət"}");
                    foreach (var t in tickets)
                    {
                        Console.WriteLine($" {t.Id,-4} {t.Row,-5} {t.Seat,-5} {t.CustomerName,-18} {t.Price:0.00} AZN");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }
        }
        catch (BusinessException ex)
        {
            PrintError(ex.Message);
        }
    }
}

// ==================== HESABATLAR MENYUSU ====================
static void ShowReportsMenu(ReportService reportService, SessionService sessionService)
{
    while (true)
    {
        Console.WriteLine("\n----- HESABATLAR -----");
        Console.WriteLine("1. Film üzrə gəlir");
        Console.WriteLine("2. Seans doluluğu");
        Console.WriteLine("0. Geri");
        Console.Write("Seçim: ");

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1": // F11: Film üzrə gəlir
                var revenues = reportService.GetRevenueByMovie();
                Console.WriteLine("\n----- FİLM ÜZRƏ GƏLİR -----");
                Console.WriteLine($" {"Film",-18} {"Bilet",6} {"Gəlir",12}");
                foreach (var r in revenues)
                {
                    Console.WriteLine($" {r.MovieTitle,-18} {r.TicketsSold,6} {r.TotalRevenue,9:0.00} AZN");
                }
                Console.WriteLine(" ---------------------------------------");
                int totalTickets = revenues.Sum(r => r.TicketsSold);
                decimal totalMoney = revenues.Sum(r => r.TotalRevenue);
                Console.WriteLine($" {"CƏMİ",-18} {totalTickets,6} {totalMoney,9:0.00} AZN");
                break;

            case "2": // F12: Seans doluluğu
                var sessions = sessionService.GetAll();
                Console.WriteLine("\n----- SEANS DOLULUĞU -----");
                if (sessions.Count == 0)
                {
                    Console.WriteLine("Seans tapılmadı.");
                    break;
                }

                foreach (var s in sessions)
                {
                    int percent = (int)Math.Round(s.SoldCount * 100.0 / 40);
                    Console.Write($" {s.MovieTitle,-18} {s.StartTime:dd.MM HH:mm}  Zal {s.Hall}  {s.SoldCount,2}/40  ");

                    if (percent >= 50) Console.ForegroundColor = ConsoleColor.Green;
                    else if (percent > 0) Console.ForegroundColor = ConsoleColor.Yellow;
                    else Console.ForegroundColor = ConsoleColor.Red;

                    Console.WriteLine($"{percent}%");
                    Console.ResetColor();
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Yanlış seçim!");
                break;
        }
    }
}

// ==================== OTURACAQ XƏRİTƏSİ (5x8) ====================
static void PrintSeatMap(SessionDto session, MovieDto? movie, HashSet<(int Row, int Seat)> soldSeats)
{
    int ageLimit = movie?.AgeLimit ?? 0;
    Console.WriteLine($"\n{session.MovieTitle} | Zal {session.Hall} | {session.StartTime:dd.MM.yyyy HH:mm} | {session.Price:0.00} AZN | {ageLimit}+");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n            ====== EKRAN ======");
    Console.ResetColor();
    Console.WriteLine("       1  2  3  4  5  6  7  8");

    for (int r = 1; r <= 5; r++)
    {
        Console.Write($"  {r}   ");
        for (int s = 1; s <= 8; s++)
        {
            if (soldSeats.Contains((r, s)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("[X]");
                Console.ResetColor();
            }
            else
            {
                Console.Write("[ ]");
            }
        }
        Console.WriteLine();
    }

    int freeSeats = 40 - soldSeats.Count;
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($"  [ ] boş   [X] satılıb   Boş yer: {freeSeats}");
    Console.ResetColor();
}

// ==================== ÇAP VƏ OXUMA KÖMƏKÇİLƏRİ ====================
static void PrintMovies(List<MovieDto> movies)
{
    if (movies.Count == 0)
    {
        Console.WriteLine("Film tapılmadı.");
        return;
    }

    Console.WriteLine($"\n {"Id",-3} {"Ad",-18} {"Janr",-14} {"Müddət",-8} {"Yaş"}");
    foreach (var m in movies)
    {
        Console.WriteLine($" {m.Id,-3} {m.Title,-18} {m.Genre,-14} {m.DurationMinutes + " dəq",-8} {m.AgeLimit}+");
    }
}

static void PrintSessions(List<SessionDto> sessions)
{
    if (sessions.Count == 0)
    {
        Console.WriteLine("Seans tapılmadı.");
        return;
    }

    Console.WriteLine($"\n {"Id",-3} {"Film",-18} {"Zal",-4} {"Vaxt",-18} {"Qiymət",-8} {"Yer"}");
    foreach (var s in sessions)
    {
        string timeRange = $"{s.StartTime:dd.MM HH:mm}–{s.EndTime:HH:mm}";
        Console.WriteLine($" {s.Id,-3} {s.MovieTitle,-18} {s.Hall,-4} {timeRange,-18} {s.Price,-8:0.00} {s.SoldCount}/40");
    }
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;

        Console.WriteLine("Tam rəqəm daxil edin");
    }
}

static decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Replace(',', '.');
        if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value))
            return value;

        Console.WriteLine("Düzgün məbləğ daxil edin (məs: 8.50)");
    }
}

static DateTime ReadDateTime(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = (Console.ReadLine() ?? "").Trim();
        if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            return dt;

        Console.WriteLine("Tarixi düzgün formatda daxil edin (məs: 20.12.2026 18:30)");
    }
}

static void PrintSuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(message);
    Console.ResetColor();
}

static void PrintError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Xəta: {message}");
    Console.ResetColor();
}
