using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyTravel.Data;
using SkyTravel.Models;
using SkyTravel.Services;

namespace SkyTravel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly ReservationService _svc;
        private readonly AppDbContext _db;
        public ReservationsController(ReservationService svc, AppDbContext db) { _svc = svc; _db = db; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReservationDto dto)
        {
            try
            {
                var res = await _svc.CreateReservationAsync(dto.FlightId, dto.PassengerId);
                return CreatedAtAction(nameof(Get), new { id = res.Id }, res);
            }
            catch (InvalidOperationException inv)
            {
                return BadRequest(new { message = inv.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var r = await _db.Reservations.Include(x => x.Flight).Include(x => x.Passenger).FirstOrDefaultAsync(x => x.Id == id);
            if (r == null) return NotFound();
            return Ok(r);
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _svc.CancelReservationAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> List() => Ok(await _db.Reservations.Include(x => x.Flight).Include(x => x.Passenger).ToListAsync());

        public record CreateReservationDto(int FlightId, int PassengerId);
    }
}
