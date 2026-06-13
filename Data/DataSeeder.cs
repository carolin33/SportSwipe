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
            //if (!context.Users.Any(u => u.Role == "Admin"))
            //{
            //    var hasher = new PasswordHasher<User>();
            //    var adminUser = new User
            //    {
            //        UserName = "Admin",
            //        Email = "admin@sportswipe.pl",
            //        Role = "Admin",
            //        PasswordHash = hasher.HashPassword(null, "bardzoCiezkieHaslo")
            //    };

            //    context.Users.Add(adminUser);
            //    context.SaveChanges();
            //}

            if (!context.PageContents.Any())
            {
                var defaultContents = new List<PageContent>
                {
                    new PageContent
                    {
                        SectionName = "user_add_form",
                        Title = "Opis do zgłoszenia wydarzenia",
                        Content = "<h2>Dodaj swoje wydarzenie sportowe</h2><p>Znasz ciekawy bieg, triathlon, zawody rowerowe albo wydarzenie fitness?<br>Wypełnij formularz, a zgłoszenie trafi do administratora do weryfikacji.</p>",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new PageContent
                    {
                        SectionName = "hero_opis",
                        Title = "Opis Hero",
                        Content = "<p>Przeglądaj maratony, triathlony, HYROX, biegi górskie, zawody rowerowe i inne wydarzenia sportowe w jednym miejscu.<br>&nbsp;</p>",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new PageContent
                    {
                        SectionName = "about_us",
                        Title = "O nas opis",
                        Content = "<p>Jesteśmy studentami kierunku Informatyka i Ekonometria, którzy interesują się nowymi technologiami, analizą danych oraz aktywnym stylem życia. Podczas szukania wydarzeń sportowych zauważyliśmy, że informacje o biegach, triathlonach, zawodach rowerowych czy wydarzeniach fitness są często rozproszone po wielu różnych stronach.</p><p>SportSwipe powstał jako odpowiedź na ten problem. Chcieliśmy stworzyć aplikację, która pozwala szybko i intuicyjnie przeglądać wydarzenia sportowe jednym miejscu - w formie kart inspirowanych mechanizmem swipe.</p><p>Projekt tworzą Kuba, Filip, Karolina i Weronika. Każda osoba odpowiada za inną część aplikacji, między innymi frontend, backend, panel administracyjny, bazę danych oraz dokumentację.</p>",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new PageContent
                    {
                        SectionName = "privacy_policy_section",
                        Title = "Sekcja odpowiedzialna za politykę prywatnosci",
                        Content = "<h2>Polityka prywatności</h2><p>Ta sekcja stanowi miejsce na finalną treść polityki prywatności aplikacji SportSwipe.<br>Aktualnie ma charakter informacyjny i projektowy.</p>",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new PageContent
                    {
                        SectionName = "privacy_policy_data_form",
                        Title = "Polityka Prywatności dane",
                        Content = "<h3>Dane z formularza</h3><p>Informacje podane w formularzu zgłoszenia wydarzenia są wykorzystywane wyłącznie w celu obsługi przesłanego zgłoszenia.</p>",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new PageContent
                    {
                        SectionName = "privacy_policy_info",
                        Title = "Polityka prywatności informacje",
                        Content = "<h3>Wersja projektowa</h3><p>Aktualna treść ma charakter demonstracyjny i może zostać zastąpiona finalną wersją polityki prywatności przygotowaną dla gotowej aplikacji.</p>",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new PageContent
                    {
                        SectionName = "privacy_policy_data",
                        Title = "Polityka prywatności Zakres danych",
                        Content = "<h3>Zakres danych</h3><p>Formularz może obejmować podstawowe informacje o wydarzeniu, takie jak nazwa, miasto, data, opis, cena oraz link do zapisów.</p><p>&nbsp;</p>",
                        UpdatedAt = DateTime.UtcNow
                    },
                    new PageContent
                    {
                        SectionName = "contact_section",
                        Title = "Sekcja końcowa do kontaktu",
                        Content = "<h2>SportSwipe</h2><p>Aplikacja webowa do wyszukiwania wydarzeń sportowych.&nbsp;</p>",
                        UpdatedAt = DateTime.UtcNow
                    }
                };
                context.PageContents.AddRange(defaultContents);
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
