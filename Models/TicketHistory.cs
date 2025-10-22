using System;

namespace SkyTravel.Models
{
    public class TicketHistory
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public Reservation? Reservation { get; set; }
        public DateTime GeneratedAt { get; set; }
        public string Status { get; set; } = null!; // "Generado" / "Error"
        public string? ErrorMessage { get; set; }
    }
}