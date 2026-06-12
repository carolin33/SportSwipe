using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SportSwipe.Data;
using SportSwipe.Models;
using SportSwipe.Services;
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


        // Content Control 
        var homeHeroDescription = _context.PageContents.FirstOrDefault(p => p.SectionName == "Hero - Opis");
        ViewData["homeHeroDescription"] = homeHeroDescription?.Content ?? "Przegl¹daj maratony, triathlony, HYROX, biegi górskie, zawody rowerowe i inne wydarzenia sportowe w jednym miejscu.";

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




}
