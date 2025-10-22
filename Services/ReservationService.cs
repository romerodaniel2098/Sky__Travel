using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SkyTravel.Data;
using SkyTravel.Models;

namespace SkyTravel.Services
{
    public class ReservationService
    {
        private readonly AppDbContext _db;

        public ReservationService(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Crea una reserva para un pasajero en un vuelo dado.
        /// </summary>
        public async Task<Reservation> CreateReservationAsync(int flightId, int passengerId)
        {
            // 🔹 Validaciones de entrada
            if (flightId <= 0)
                throw new ArgumentException("El ID del vuelo debe ser positivo.", nameof(flightId));
            if (passengerId <= 0)
                throw new ArgumentException("El ID del pasajero debe ser positivo.", nameof(passengerId));

            // 🔹 Usar transacción para garantizar atomicidad
            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                // 🔹 Cargar vuelo y sus reservas
                var flight = await _db.Flights
                    .Include(f => f.Reservations)
                    .FirstOrDefaultAsync(f => f.Id == flightId)
                    ?? throw new ArgumentException("Vuelo no encontrado.", nameof(flightId));

                // 🔹 Buscar pasajero
                var passenger = await _db.Passengers
                    .FirstOrDefaultAsync(p => p.Id == passengerId)
                    ?? throw new ArgumentException("Pasajero no encontrado.", nameof(passengerId));

                // 🔹 Validaciones de fechas del vuelo
                if (flight.Arrival <= flight.Departure)
                    throw new InvalidOperationException("La fecha de llegada debe ser posterior a la de salida.");

                // 🔹 Validaciones de fechas de reserva
                var utcNow = DateTime.UtcNow;
                if (flight.Departure < utcNow)
                    throw new InvalidOperationException("No se puede reservar un vuelo ya pasado.");

                if (flight.Departure > utcNow.AddDays(30))
                    throw new InvalidOperationException("No se pueden hacer reservas con más de 30 días de antelación.");

                // 🔹 Validar disponibilidad
                if (flight.AvailableSeats <= 0)
                    throw new InvalidOperationException("No hay asientos disponibles.");

                // 🔹 Validar duplicado (con transacción esto es más seguro)
                bool existing = await _db.Reservations
                    .AnyAsync(r =>
                        r.FlightId == flightId &&
                        r.PassengerId == passengerId &&
                        r.Status == ReservationStatus.Activa);

                if (existing)
                    throw new InvalidOperationException("El pasajero ya tiene una reserva activa para este vuelo.");

                // 🔹 Crear nueva reserva
                var reservation = new Reservation
                {
                    ReservationCode = GenerateCode(),
                    FlightId = flightId,
                    PassengerId = passengerId,
                    SeatNumber = AssignSeat(flight),
                    Status = ReservationStatus.Activa,
                    CreatedAt = utcNow
                };

                // 🔹 Actualizar asientos disponibles
                flight.AvailableSeats--;

                // 🔹 Guardar en base de datos
                _db.Reservations.Add(reservation);
                await _db.SaveChangesAsync();

                // 🔹 Confirmar transacción
                await transaction.CommitAsync();

                // 🔹 Cargar relaciones
                await _db.Entry(reservation).Reference(r => r.Flight).LoadAsync();
                await _db.Entry(reservation).Reference(r => r.Passenger).LoadAsync();

                return reservation;
            }
            catch
            {
                // 🔹 Rollback automático si hay error
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// Cancela una reserva activa.
        /// </summary>
        public async Task CancelReservationAsync(int reservationId)
        {
            var reservation = await _db.Reservations
                .Include(r => r.Flight)
                .FirstOrDefaultAsync(r => r.Id == reservationId)
                ?? throw new Exception("Reserva no encontrada.");

            if (reservation.Status != ReservationStatus.Activa)
                throw new InvalidOperationException("Solo se pueden cancelar reservas activas.");

            reservation.Status = ReservationStatus.Cancelada;

            // 🔹 Devolver asiento al vuelo
            if (reservation.Flight != null)
                reservation.Flight.AvailableSeats++;

            await _db.SaveChangesAsync();
        }

        /// <summary>
        /// Genera un código único de reserva.
        /// </summary>
        private string GenerateCode()
        {
            return Guid.NewGuid().ToString("N")[..8].ToUpper();
        }

        /// <summary>
        /// Asigna automáticamente el primer asiento libre.
        /// </summary>
        private string AssignSeat(Flight flight)
        {
            // ✅ Asegurar que la lista de reservas no sea nula
            var assignedSeats = (flight.Reservations ?? new List<Reservation>())
                .Where(r => r.Status == ReservationStatus.Activa)
                .Select(r => r.SeatNumber)
                .ToHashSet();

            // 🔹 Calcular capacidad máxima basada en asientos disponibles
            var maxRows = Math.Min(60, (flight.TotalSeats + 5) / 6); // 6 asientos por fila
            
            for (int row = 1; row <= maxRows; row++)
            {
                foreach (var col in new[] { "A", "B", "C", "D", "E", "F" })
                {
                    var seat = $"{row}{col}";
                    if (!assignedSeats.Contains(seat))
                    {
                        // 🔹 Validar que no excedamos la capacidad total
                        var seatNumber = (row - 1) * 6 + Array.IndexOf(new[] { "A", "B", "C", "D", "E", "F" }, col) + 1;
                        if (seatNumber <= flight.TotalSeats)
                            return seat;
                    }
                }
            }

            throw new InvalidOperationException("No hay asiento disponible.");
        }
    }
}
