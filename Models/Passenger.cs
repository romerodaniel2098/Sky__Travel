using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkyTravel.Models
{
    public class Passenger
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        public string DocumentNumber { get; set; } = null!; // único

        public string? Phone { get; set; }
        public string? Email { get; set; }

        public List<Reservation> Reservations { get; set; } = new();
    }
}