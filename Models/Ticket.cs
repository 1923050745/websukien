namespace Websukien.Models;

public class Ticket
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int TicketTypeId { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public bool IsCheckedIn { get; set; }
    public DateTime? CheckInTime { get; set; }
}
