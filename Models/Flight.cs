using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkyTravel.Models
{
    public class Flight
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Origin { get; set; } = string.Empty;

        [Required]
        public string Destination { get; set; } = string.Empty;

        [Required]
        public DateTime Departure { get; set; }

        [Required]
        public DateTime Arrival { get; set; }

        [Range(0, int.MaxValue)]
        public int AvailableSeats { get; set; }

        [Range(1, int.MaxValue)]
        public int TotalSeats { get; set; }

        // Asegúrate de que Reservation exista en el mismo namespace
        public ICollection<Reservation>? Reservations { get; set; }
    }
}
