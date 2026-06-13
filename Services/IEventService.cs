using SportSwipe.Models;
namespace SportSwipe.Services
{
    public interface IEventService
    {
        Task<List<Event>> getEventsAsync(string? city = null, string? sportType = null, string? difficulty = null);
        Task<Event?> GetEventByIdAsync(int id);
        Task SaveSwipeAsync(string userID, int eventId, string status);
        Task<List<Event>> GetLikedEventsAsync(string userId);
        Task RemoveSwipeAsync(string userId, int eventId);
    }
}
