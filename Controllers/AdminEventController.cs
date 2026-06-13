using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SportSwipe.Data;
using SportSwipe.Models;


namespace SportSwipe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminEventController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public AdminEventController(AppDbContext context,IWebHostEnvironment env) {
            _env = env;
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

        public IActionResult Edit(Event modifEvent, IFormFile? ImageFile) {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");
            string imageFolder = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(imageFolder))
            {
                Directory.CreateDirectory(imageFolder);
            }
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var oldImage = _context.Events.AsNoTracking().FirstOrDefault(e => e.Id == modifEvent.Id);

                if (oldImage != null && !string.IsNullOrEmpty(oldImage.ImageUrl))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, oldImage.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string nameRandom = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(_env.WebRootPath, "images", nameRandom);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                modifEvent.ImageUrl = "/images/" + nameRandom;
            }
            else
            {
                var stareWydarzenie = _context.Events.AsNoTracking().FirstOrDefault(e => e.Id == modifEvent.Id);
                if (stareWydarzenie != null)
                {
                    modifEvent.ImageUrl = stareWydarzenie.ImageUrl;
                }
            }

            if (ModelState.IsValid)
            {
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
            if (eventToDelete != null)
            {
                if (!string.IsNullOrEmpty(eventToDelete.ImageUrl))
                {
                    string filePath = Path.Combine(_env.WebRootPath, eventToDelete.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Events.Remove(eventToDelete);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Create(){
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]

        public IActionResult Create(Event newEvent, IFormFile? ImageFile)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");
            string imageFolder = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(imageFolder))
            {
                Directory.CreateDirectory(imageFolder);
            }
            if (ImageFile != null && ImageFile.Length > 0)

            {
                string nameRandom = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(_env.WebRootPath, "images", nameRandom);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                newEvent.ImageUrl = "/images/" + nameRandom;
            }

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
