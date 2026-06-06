namespace SportSwipe.Models
{
    public class User
    {
        public int id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SavedEvent> SavedEvents { get; set; } = new List<SavedEvent>();
    }
}
