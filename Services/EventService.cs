using SportSwipe.Models;
using SportSwipe.Data;
using Microsoft.EntityFrameworkCore;

namespace SportSwipe.Services
{
    public class EventService : IEventService
    {
        private readonly AppDbContext contextTemp;

        public EventService(AppDbContext context)
        {
            contextTemp = context;
        }
        public async Task<Event?> GetEventByIdAsync(int id)
        {
            return await contextTemp.Events.FindAsync(id);
        }

        public async Task<List<Event>> getEventsAsync(string? city = null, string? sportType = null, string? difficulty = null)
        {
            var query = contextTemp.Events.AsQueryable();
            if (!string.IsNullOrEmpty(city))
                query = query.Where(e => e.City == city);
            if (!string.IsNullOrEmpty(sportType))
                query = query.Where(e => e.SportType == sportType);
            if (!string.IsNullOrEmpty(difficulty))
                query = query.Where(e => e.DifficultyLevel == difficulty);

            return await query.ToListAsync();
        }

        public async Task<List<Event>> GetLikedEventsAsync(int userId)
        {
            return await contextTemp.SavedEvents
                .Where(s => s.UserId == userId && s.Status == "Liked")
                .Select(s => s.Event)
                .ToListAsync();
        }

        public async Task SaveSwipeAsync(int userID, int eventId, string status)
        {
            var saved = new SavedEvent
            {
                UserId = userID,
                EventId=eventId,
                Status=status
            };
            contextTemp.SavedEvents.Add(saved);
            await contextTemp.SaveChangesAsync();

        }
    }
}
