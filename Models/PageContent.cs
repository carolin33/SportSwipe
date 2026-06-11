namespace SportSwipe.Models
{
    public class PageContent
    {
        public int Id { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
