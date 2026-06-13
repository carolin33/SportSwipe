namespace SportSwipe.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SportType { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public DateTime Date { get; set; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string DifficultyLevel { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
        public string RegistrationLink { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Approved { get; set; } = false;

        public Category Category { get; set; } = null!;
    }
}
