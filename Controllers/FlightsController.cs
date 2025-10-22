using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SkyTravel.Data;
using SkyTravel.Models;

namespace SkyTravel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<FlightsController> _logger;

        public FlightsController(AppDbContext db, ILogger<FlightsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Flights.AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var flight = await _db.Flights.FindAsync(id);
            if (flight == null) return NotFound();
            return Ok(flight);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Flight model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                // ✅ Verifica duplicados usando Code (no FlightNumber)
                if (await _db.Flights.AnyAsync(f => f.Code == model.Code))
                    return Conflict(new { message = "Código de vuelo ya existe" });

                model.AvailableSeats = model.TotalSeats;
                _db.Flights.Add(model);
                await _db.SaveChangesAsync();

                return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creando vuelo");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Flight model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var flight = await _db.Flights.FindAsync(id);
            if (flight == null) return NotFound();

            // ✅ Verifica duplicados usando Code
            if (flight.Code != model.Code && await _db.Flights.AnyAsync(f => f.Code == model.Code))
                return Conflict(new { message = "Código de vuelo ya existe" });

            var reserved = flight.TotalSeats - flight.AvailableSeats;

            // ✅ Actualiza usando Code
            flight.Code = model.Code;
            flight.Origin = model.Origin;
            flight.Destination = model.Destination;
            flight.Departure = model.Departure;
            flight.Arrival = model.Arrival;
            flight.TotalSeats = model.TotalSeats;
            flight.AvailableSeats = Math.Max(0, model.TotalSeats - reserved);

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id:int}/availability")]
        public async Task<IActionResult> Availability(int id)
        {
            var flight = await _db.Flights.FindAsync(id);
            if (flight == null) return NotFound();
            return Ok(new { availableSeats = flight.AvailableSeats });
        }
    }
}
