using Bogus;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportSwipe.Models;
namespace SportSwipe.Data
{
    public class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Users.Any(u => u.Role == "Admin"))
            {
                var hasher = new PasswordHasher<User>();
                var adminUser = new User
                {
                    UserName = "Admin",
                    Email = "admin@sportswipe.pl",
                    Role = "Admin",
                    PasswordHash = hasher.HashPassword(null, "bardzoCiezkieHaslo")
                };

                context.Users.Add(adminUser);
                context.SaveChanges();
            }

            if (context.Events.Any()) return;
            var categories = new List<Category>
            {
                new Category {Name="Bieganie"},
                new Category {Name="Kolarstwo"},
                new Category {Name="Triathlon"},
                new Category {Name="HYROX"},
                new Category {Name="Biegi górskie"}
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();
            var locations = new[]
            {
                new { City = "Kraków", Country= "Polska"},
                new { City = "Warszawa", Country= "Polska"},
                new { City = "Berlin", Country= "Niemcy"},
                new { City = "Paryż", Country= "Francja"},
                new { City = "Londyn", Country= "Wielka Brytania"},
                new { City = "Nowy Jork", Country= "USA"},
                new { City = "Tokio", Country= "Japonia"},
                new { City = "Sydney", Country= "Australia"},
                new { City = "Madryt", Country= "Hiszpania"},
                new { City = "Rzym", Country= "Włochy"},
                new { City = "Wiedeń", Country= "Austria"},
                new { City = "Amsterdam", Country= "Holadnia"},
                new { City = "Barcelona", Country= "Hiszpania"},
                new { City = "Praga", Country= "Czechy"},
                new { City = "Sztokholm", Country= "Szwecja"},
            };
            var difficulties = new[] { "Łatwy", "Średni", "Trudny", "Ekstremalny" };
            var sportTypes = new[] { "Półmaraton", "Maraton", "Triathlon", "HYROX", "Bieg górski", "Wyścig kolarski" };
            var eventFaker = new Faker<Event>("pl")
                .RuleFor(e => e.Name, f => f.Lorem.Sentence(3))
                .RuleFor(e => e.Description, f => f.Lorem.Paragraph())
                .RuleFor(e => e.SportType, f => f.PickRandom(sportTypes))
                .RuleFor(e => e.CategoryId, f => f.PickRandom(categories).Id)
                .RuleFor(e => e.Date, f => f.Date.Future(1))
                .RuleFor(e => e.City, f => f.PickRandom(locations).City)
                .RuleFor(e => e.Country, (f, e) => locations.First(l => l.City == e.City).Country)
                .RuleFor(e => e.Price, f => f.Random.Decimal(0, 500))
                .RuleFor(e => e.DifficultyLevel, f => f.PickRandom(difficulties))
                .RuleFor(e => e.ImageUrl, f => f.Image.PicsumUrl())
                .RuleFor(e => e.RegistrationLink, f => f.Internet.Url())
                .RuleFor(e => e.Approved, true);
            var events = eventFaker.Generate(50);
            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}
