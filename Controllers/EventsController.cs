using Microsoft.AspNetCore.Mvc;
using SportSwipe.Services;
namespace SportSwipe.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventService _eventService;
        public EventsController(IEventService eventService)
        {
           _eventService = eventService;
        }
        public async Task<IActionResult> Index(string? city=null,string? sportType=null,string? difficulty=null)
        {
            var events = await _eventService.getEventsAsync(city, sportType, difficulty);
            return View(events);
        }
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _eventService.GetEventByIdAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }
        [HttpPost]
        public async Task<IActionResult> Swipe(int eventId,string status)
        {
            int userId = 1;
            await _eventService.SaveSwipeAsync(userId, eventId, status);
            return Ok();
        }
        public async Task<IActionResult> Liked()
        {
            int userId = 1;
            var events = await _eventService.GetLikedEventsAsync(userId);
            return View(events);
        }

    }
}
