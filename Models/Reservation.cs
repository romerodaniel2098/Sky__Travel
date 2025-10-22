using System;
using System.ComponentModel.DataAnnotations;

namespace SkyTravel.Models
{
    public enum ReservationStatus { Activa = 0, Cancelada = 1, Completada = 2 }

    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public string ReservationCode { get; set; } = null!; // único

        public int FlightId { get; set; }
        public Flight? Flight { get; set; }

        public int PassengerId { get; set; }
        public Passenger? Passenger { get; set; }

        [Required]
        public string SeatNumber { get; set; } = null!;

        public ReservationStatus Status { get; set; } = ReservationStatus.Activa;

        public DateTime CreatedAt { get; set; }
    }
}