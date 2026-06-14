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
            var events = _context.Events.Where(e => e.Approved == true).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                events = events.Where(e => e.Name.Contains(searchString) || e.Id.ToString() == searchString);
            }
            return View(events.ToList());
        }

        public IActionResult PendingEvents(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var events = _context.Events.Where(e => e.Approved == false).AsQueryable();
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
            ViewBag.IsPendingApproval = !wydarzenie.Approved;
            return View(wydarzenie);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Edit(Event modifEvent, IFormFile? ImageFile, string? ImageUrl)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");
            long rozmiarMaksymalny = 5 * 1024 * 1024;
            var dozwoloneRozszerzenia = new[] { ".jpg", ".jpeg", ".png" };

            if (ImageFile != null && ImageFile.Length > 0 && !string.IsNullOrEmpty(ImageUrl))
            {
                ModelState.AddModelError(string.Empty, "Błąd: Wybierz tylko jedną metodę dodania zdjęcia (plik z dysku albo link).");
                ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", modifEvent.CategoryId);
                return View(modifEvent);
            }
            if (ImageFile != null && ImageFile.Length > 0)
            {
                if (ImageFile.Length > rozmiarMaksymalny)
                {
                    ModelState.AddModelError(string.Empty, "Plik jest za duży. Maksymalny rozmiar to 5MB");
                    ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", modifEvent.CategoryId);
                    return View(modifEvent);
                }
                var rozszerzeniePliku = Path.GetExtension(ImageFile.FileName).ToLower();
                if (!dozwoloneRozszerzenia.Contains(rozszerzeniePliku))
                {
                    ModelState.AddModelError(string.Empty, "Niedozwolony format pliku. Dodaj zdjęcie .jpg, .jpeg lub .png.");
                    ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", modifEvent.CategoryId);
                    return View(modifEvent);

                }
            }

            var staryEvent = _context.Events.AsNoTracking().FirstOrDefault(e => e.Id == modifEvent.Id);
            if (ImageFile != null && ImageFile.Length > 0)
            {

                string imageFolder = Path.Combine(_env.WebRootPath, "images");
                if (!Directory.Exists(imageFolder)) Directory.CreateDirectory(imageFolder);
                if (staryEvent != null && !string.IsNullOrEmpty(staryEvent.ImageUrl) && staryEvent.ImageUrl.StartsWith("/images/"))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, staryEvent.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                string nameRandom = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(imageFolder, nameRandom);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                modifEvent.ImageUrl = "/images/" + nameRandom;
            }
            else if (!string.IsNullOrEmpty(ImageUrl))
            {
                if (staryEvent != null && !string.IsNullOrEmpty(staryEvent.ImageUrl) && staryEvent.ImageUrl.StartsWith("/images/"))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, staryEvent.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }
                modifEvent.ImageUrl = ImageUrl;
            }
            else
            {
                if (staryEvent != null)
                {
                    modifEvent.ImageUrl = staryEvent.ImageUrl;
                }
            }
            bool wasApproved = modifEvent.Approved;
            modifEvent.Approved = true;
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Events.Update(modifEvent);
                    _context.SaveChanges();
                    if (wasApproved == true) return RedirectToAction(nameof(Index));
                    else return RedirectToAction("PendingEvents");
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania w bazie.");
                }
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", modifEvent.CategoryId);
            return View(modifEvent);
        }

        [HttpGet]
        public IActionResult Delete(int id) {
            var wydarzenie = _context.Events.FirstOrDefault(e => e.Id == id);
            if (wydarzenie == null) return NotFound();
            ViewBag.IsPendingApproval = !wydarzenie.Approved;
            return View(wydarzenie);
        }
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id) {
            var eventToDelete = _context.Events.FirstOrDefault(e => e.Id == id);
            if (eventToDelete != null)
            {
                if (!string.IsNullOrEmpty(eventToDelete.ImageUrl) && eventToDelete.ImageUrl.StartsWith("/images/"))
                {
                    string filePath = Path.Combine(_env.WebRootPath, eventToDelete.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                try
                {
                    _context.Events.Remove(eventToDelete);
                    _context.SaveChanges();
                    if (eventToDelete.Approved == true) return RedirectToAction(nameof(Index));
                    else return RedirectToAction("PendingEvents");
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania w bazie.");
                }
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Create(){
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Create(Event newEvent, IFormFile? ImageFile, string? ImageUrl)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");
            long rozmiarMaksymalny = 5 * 1024 * 1024;
            var dozwoloneRozszerzenia = new[] { ".jpg", ".jpeg", ".png" };

            if (ImageFile != null && ImageFile.Length > 0 && !string.IsNullOrEmpty(ImageUrl))
            {
                ModelState.AddModelError(string.Empty, "Błąd: Wybierz tylko jedną metodę dodania zdjęcia (plik z dysku albo link).");
                ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", newEvent.CategoryId);
                return View(newEvent);
            }



            if (ImageFile != null && ImageFile.Length > 0)
            {
                if (ImageFile.Length > rozmiarMaksymalny)
                {
                    ModelState.AddModelError(string.Empty, "Plik jest za duży. Maksymalny rozmiar to 5MB");
                    ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", newEvent.CategoryId);
                    return View(newEvent);
                }
                var rozszerzeniePliku = Path.GetExtension(ImageFile.FileName).ToLower();
                if (!dozwoloneRozszerzenia.Contains(rozszerzeniePliku))
                {
                    ModelState.AddModelError(string.Empty, "Niedozwolony format pliku. Dodaj zdjęcie .jpg, .jpeg lub .png.");
                    ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", newEvent.CategoryId);
                    return View(newEvent);

                }
                string imageFolder = Path.Combine(_env.WebRootPath, "images");
                if (!Directory.Exists(imageFolder)) Directory.CreateDirectory(imageFolder);

                string nameRandom = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(imageFolder, nameRandom);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                newEvent.ImageUrl = "/images/" + nameRandom;
            }
            else if (!string.IsNullOrEmpty(ImageUrl))
            {
                newEvent.ImageUrl = ImageUrl;
            }
            newEvent.Approved = true;
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Events.Add(newEvent);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania w bazie.");
                }
            }

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", newEvent.CategoryId);
            return View(newEvent);
        }





    }
}
