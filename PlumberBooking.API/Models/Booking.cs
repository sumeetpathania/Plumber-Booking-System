namespace PlumberBooking.API.Models;

public class Booking
{
    public int Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public DateOnly ServiceDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
