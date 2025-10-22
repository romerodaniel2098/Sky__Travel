using Microsoft.AspNetCore.Mvc;
using SkyTravel.Data;
using SkyTravel.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace SkyTravel.Controllers
{
    public class FlightsMvcController : Controller
    {
        private readonly AppDbContext _db;

        public FlightsMvcController(AppDbContext db)
        {
            _db = db;
        }

        // ✅ GET: /FlightsMvc
        public async Task<IActionResult> Index()
        {
            var flights = await _db.Flights.AsNoTracking().ToListAsync();
            return View(flights);
        }

        // ✅ GET: /FlightsMvc/Create
        public IActionResult Create()
        {
            return View(new Flight());
        }

        // ✅ POST: /FlightsMvc/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Flight model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                // Verifica si el código de vuelo ya existe
                if (await _db.Flights.AnyAsync(f => f.Code == model.Code))
                {
                    ModelState.AddModelError("Code", "El código de vuelo ya existe.");
                    return View(model);
                }

                model.AvailableSeats = model.TotalSeats;
                _db.Add(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Vuelo creado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear vuelo: {ex.Message}");
                return View(model);
            }
        }

        // ✅ GET: /FlightsMvc/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var flight = await _db.Flights.FindAsync(id);
            if (flight == null)
                return NotFound();

            return View(flight);
        }

        // ✅ POST: /FlightsMvc/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Flight model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                // Verifica duplicados en el código
                if (await _db.Flights.AnyAsync(f => f.Code == model.Code && f.Id != id))
                {
                    ModelState.AddModelError("Code", "Ya existe otro vuelo con ese código.");
                    return View(model);
                }

                _db.Update(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Vuelo actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Flights.AnyAsync(f => f.Id == id))
                    return NotFound();
                throw;
            }
        }

        // ✅ GET: /FlightsMvc/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var flight = await _db.Flights.FindAsync(id);
            if (flight == null)
                return NotFound();

            return View(flight);
        }

        // ✅ POST: /FlightsMvc/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var flight = await _db.Flights.FindAsync(id);
                if (flight == null)
                    return NotFound();

                _db.Flights.Remove(flight);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Vuelo eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar vuelo: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
