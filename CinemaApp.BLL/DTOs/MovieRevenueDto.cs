namespace CinemaApp.BLL.DTOs;

public class MovieRevenueDto
{
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public int TicketsSold { get; set; }
    public decimal TotalRevenue { get; set; }
}
