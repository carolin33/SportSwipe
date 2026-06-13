using System.Text.Json.Serialization;

namespace SportSwipe.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        [JsonIgnore]
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
