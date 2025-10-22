using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyTravel.Data;
using SkyTravel.Models;

namespace SkyTravel.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PassengersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PassengersController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Passengers.ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _db.Passengers.FindAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Passenger model)
        {
            if (await _db.Passengers.AnyAsync(x => x.DocumentNumber == model.DocumentNumber))
                return Conflict(new { message = "Documento ya registrado" });
            _db.Passengers.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Passenger model)
        {
            var p = await _db.Passengers.FindAsync(id);
            if (p == null) return NotFound();
            if (p.DocumentNumber != model.DocumentNumber && await _db.Passengers.AnyAsync(x => x.DocumentNumber == model.DocumentNumber))
                return Conflict(new { message = "Documento ya registrado" });

            p.FullName = model.FullName;
            p.DocumentNumber = model.DocumentNumber;
            p.Phone = model.Phone;
            p.Email = model.Email;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}