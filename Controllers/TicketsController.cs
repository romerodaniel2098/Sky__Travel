using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyTravel.Data;
using SkyTravel.Services;

namespace SkyTravel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TicketPdfGenerator _pdf;
        public TicketsController(AppDbContext db, TicketPdfGenerator pdf) { _db = db; _pdf = pdf; }

        [HttpGet("{reservationCode}")]
        public async Task<IActionResult> GetByCode(string reservationCode)
        {
            var res = await _db.Reservations.Include(r => r.Flight).Include(r => r.Passenger).FirstOrDefaultAsync(r => r.ReservationCode == reservationCode);
            if (res == null) return NotFound();
            try
            {
                var bytes = _pdf.Generate(res);
                // Save history
                _db.TicketHistories.Add(new Models.TicketHistory { ReservationId = res.Id, GeneratedAt = DateTime.UtcNow, Status = "Generado" });
                await _db.SaveChangesAsync();
                return File(bytes, "application/pdf", $"ticket_{reservationCode}.pdf");
            }
            catch (Exception ex)
            {
                _db.TicketHistories.Add(new Models.TicketHistory { ReservationId = res.Id, GeneratedAt = DateTime.UtcNow, Status = "Error", ErrorMessage = ex.Message });
                await _db.SaveChangesAsync();
                return Problem(ex.Message);
            }
        }
    }
}