using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportSwipe.Data;
using SportSwipe.Models;
using SportSwipe.Services;
using System.Diagnostics;
namespace SportSwipe.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IEventService _eventService;
    private readonly AppDbContext _context;

    public HomeController(ILogger<HomeController> logger, IEventService eventService, AppDbContext context)
    {
        _logger = logger;
        _eventService = eventService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var events = await _eventService.getEventsAsync(null, null, null);

        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");

        return View(events);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }


    [HttpGet]
    public IActionResult GetPageContents()
    {
        var contents = _context.PageContents.ToDictionary(p => p.SectionName, p => p.Content);
        return Json(contents);

    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateUserEvent(Event newUserEvent) {
        var lastSubmitTimeStr = HttpContext.Session.GetString("LastEventSubmitTime");

        if (!string.IsNullOrEmpty(lastSubmitTimeStr))
        {
            DateTime lastSubmitTime = DateTime.Parse(lastSubmitTimeStr);
            if ((DateTime.UtcNow - lastSubmitTime).TotalSeconds < 60)
            {
                TempData["ErrorMessage"] = "Mo¿esz dodaæ tylko jedno wydarzenie na minutê. Spróbuj ponownie póŸniej.";
                return RedirectToAction("Index");
            }
        }

        ModelState.Remove("Category");

        if (ModelState.IsValid)
        {
            newUserEvent.Approved = false;

            var chosenCategory = _context.Categories.FirstOrDefault(c => c.Id == newUserEvent.CategoryId);
            if (chosenCategory != null)
            {
                newUserEvent.SportType = chosenCategory.Name;
            }

            _context.Events.Add(newUserEvent);
            _context.SaveChanges();
            HttpContext.Session.SetString("LastEventSubmitTime", DateTime.UtcNow.ToString());



            TempData["SuccessMessage"] = "Dziêkujemy! Wydarzenie zosta³o przekazane do weryfikacji przez administratora.";
            return RedirectToAction("Index","Home",fragment: "submitEventForm");
        }

        TempData["ErrorMessage"] = "Wyst¹pi³ b³¹d podczas walidacji formularza. SprawdŸ wprowadzone dane.";

        return RedirectToAction("Index", "Home", fragment: "submitEventForm");
    }



}
