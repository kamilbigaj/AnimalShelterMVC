using AnimalShelterMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AnimalShelterMVC.Controllers
{
    public class AnimalsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnimalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Animals
        public async Task<IActionResult> Index(
            string? searchString,
            int? speciesId,
            int? shelterId,
            bool onlyAvailable = false)
        {
            var query = _context.Animals
                .Include(a => a.Species)
                .Include(a => a.Shelter)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim();
                query = query.Where(a =>
                    a.Name.Contains(term) ||
                    a.Description.Contains(term));
            }

            if (speciesId.HasValue)
            {
                query = query.Where(a => a.SpeciesId == speciesId.Value);
            }

            if (shelterId.HasValue)
            {
                query = query.Where(a => a.ShelterId == shelterId.Value);
            }

            if (onlyAvailable)
            {
                query = query.Where(a => a.IsAvailable);
            }

            var animals = await query
                .OrderByDescending(a => a.IsAvailable)
                .ThenBy(a => a.Name)
                .ToListAsync();

            ViewData["SearchString"] = searchString;
            ViewData["OnlyAvailable"] = onlyAvailable;
            ViewBag.SpeciesList = new SelectList(
                await _context.Species.OrderBy(s => s.Name).ToListAsync(),
                "Id",
                "Name",
                speciesId);
            ViewBag.ShelterList = new SelectList(
                await _context.Shelters.OrderBy(s => s.Name).ToListAsync(),
                "Id",
                "Name",
                shelterId);

            return View(animals);
        }

        // GET: /Animals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animal = await _context.Animals
                .Include(a => a.Species)
                .Include(a => a.Shelter)
                .FirstOrDefaultAsync(a => a.Id == id.Value);

            if (animal == null)
            {
                return NotFound();
            }

            return View(animal);
        }
    }
}