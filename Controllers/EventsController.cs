using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportSwipe.Services;
using System.Security.Claims;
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
        [Authorize]
        public async Task<IActionResult> Swipe(int eventId,string status)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _eventService.SaveSwipeAsync(userId, eventId, status);
            return Ok();
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> RemoveSwipe(int eventId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _eventService.RemoveSwipeAsync(userId, eventId);

            return Ok();
        }
        [Authorize]
        public async Task<IActionResult> Liked()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var events = await _eventService.GetLikedEventsAsync(userId);
            return View(events);
        }

    }
}
