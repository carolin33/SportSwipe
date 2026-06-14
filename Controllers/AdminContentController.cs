using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportSwipe.Data;
using SportSwipe.Models;
namespace SportSwipe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminContentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public AdminContentController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var pagecontents = _context.PageContents.ToList();
            return View(pagecontents);
        }

        [HttpGet]
        public IActionResult Create() {
            if (!_env.IsDevelopment())
            {
                return NotFound();
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PageContent newContent)
        {
            if (!_env.IsDevelopment())
            {
                return NotFound();
            }
            if (ModelState.IsValid) {
                try
                {
                    _context.PageContents.Update(newContent);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania w bazie.");
                }
            }
            return View(newContent);
        }



        [HttpGet]
        public IActionResult Edit(int id) {
            var editContent = _context.PageContents.FirstOrDefault(p => p.Id == id);
            if (editContent is null) {
                NotFound();
            }
            return View(editContent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PageContent updatedContent)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.PageContents.Update(updatedContent);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania w bazie.");
                }
            }
            return View(updatedContent);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var contentToDelete = _context.PageContents.FirstOrDefault(e => e.Id == id);
            if (contentToDelete == null) return NotFound();
            return View(contentToDelete);
        }
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            var contentToDelete = _context.PageContents.FirstOrDefault(e => e.Id == id);
            if (contentToDelete != null)
            {
                try
                {
                    _context.PageContents.Remove(contentToDelete);
                    _context.SaveChanges();
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania w bazie.");
                }
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
