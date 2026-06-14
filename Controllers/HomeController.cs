using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportSwipe.Data;
using SportSwipe.Models;
using SportSwipe.Services;
using System.Diagnostics;
using System.Security.Claims;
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
        if(User.Identity.IsAuthenticated)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.SavedEvents = await _eventService.GetLikedEventsAsync(userId);
        }
        else
        {
            ViewBag.SavedEvents = new List<Event>();
        }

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
    public IActionResult CreateUserEvent([Bind("Name,CategoryId,Category,Country,City,Date,DifficultyLevel,Price,Description,RegistrationLink,ImageUrl")] Event newUserEvent) {
        var lastSubmitTimeStr = HttpContext.Session.GetString("LastEventSubmitTime");

        if (!string.IsNullOrEmpty(lastSubmitTimeStr))
        {
            DateTime lastSubmitTime = DateTime.Parse(lastSubmitTimeStr);
            if ((DateTime.UtcNow - lastSubmitTime).TotalSeconds < 60)
            {
                TempData["ErrorMessage"] = "Możesz dodać tylko jedno wydarzenie na minutę. Spróbuj ponownie później.";
                return RedirectToAction("Index");
            }
        }

        ModelState.Remove("Category");
        ModelState.Remove("ImageUrl");

        if (ModelState.IsValid)
        {
            newUserEvent.Approved = false;

            var chosenCategory = _context.Categories.FirstOrDefault(c => c.Id == newUserEvent.CategoryId);
            if (chosenCategory != null)
            {
                newUserEvent.SportType = chosenCategory.Name;

                if (string.IsNullOrWhiteSpace(newUserEvent.ImageUrl))
                {
                    newUserEvent.ImageUrl = chosenCategory.Name.ToLower() switch
                    {
                        "kolarstwo" => "/images/events/cycling.jpg",
                        "bieganie" => "/images/events/running.jpg",
                        "hyrox" => "/images/events/hyrox.jpg",
                        "biegi górskie" => "/images/events/mountain-running.jpg",
                        "triathlon" => "/images/events/triathlon.jpg",
                        _ => "/images/events/event-running.jpg"

                    };
                
                }

            }
            try
            {
                _context.Events.Add(newUserEvent);
                _context.SaveChanges();
                HttpContext.Session.SetString("LastEventSubmitTime", DateTime.UtcNow.ToString());
                TempData["SuccessMessage"] = "Dziękujemy! Wydarzenie zostało przekazane do weryfikacji przez administratora.";
                return RedirectToAction("Index", "Home", fragment: "submitEventForm");
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Wystąpił nieoczekiwany błąd podczas zapisywania w bazie.");
            }
        }

        TempData["ErrorMessage"] = "Wystąpił błąd podczas walidacji formularza. Sprawdź wprowadzone dane.";

        return RedirectToAction("Index", "Home", fragment: "submitEventForm");
    }



}
