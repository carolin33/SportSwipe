using Microsoft.AspNetCore.Identity;
namespace SportSwipe.Models
{
    public class User : IdentityUser
    {
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SavedEvent> SavedEvents { get; set; } = new List<SavedEvent>();
    }
}
