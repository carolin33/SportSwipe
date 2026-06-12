using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportSwipe.Data;
using SportSwipe.Models;


namespace SportSwipe.Controllers
{
    [Authorize]
    public class AdminEventController : Controller
    {
        private readonly AppDbContext _context;
        public AdminEventController(AppDbContext context) {
            _context = context;
        }
        public IActionResult Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var events = _context.Events.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                events = events.Where(e => e.Name.Contains(searchString) || e.Id.ToString() == searchString);
            }
            return View(events.ToList());
        }

        [HttpGet]
        public IActionResult Edit(int id) {
            var wydarzenie = _context.Events.FirstOrDefault(e => e.Id == id);
            if (wydarzenie == null) return NotFound();
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View(wydarzenie);
        }
        [HttpPost]

        public IActionResult Edit(Event modifEvent) {
            ModelState.Remove("Category");
            if (ModelState.IsValid) {
                _context.Events.Update(modifEvent);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", modifEvent.CategoryId);
            return View(modifEvent);
        }

        [HttpGet]
        public IActionResult Delete(int id) {
            var wydarzenie = _context.Events.FirstOrDefault(e => e.Id == id);
            if (wydarzenie == null) return NotFound();
            return View(wydarzenie);
        }
        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int? id) {
            var eventToDelete = _context.Events.FirstOrDefault(e => e.Id == id);
            _context.Events.Remove(eventToDelete);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Create(){
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]

        public IActionResult Create(Event newEvent)
        {
            ModelState.Remove("Category");
            if (ModelState.IsValid)
            {
                _context.Events.Add(newEvent);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", newEvent.CategoryId);
            return View(newEvent);
        }





    }
}
