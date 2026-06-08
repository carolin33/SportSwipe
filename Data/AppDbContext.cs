using Microsoft.EntityFrameworkCore;
using SportSwipe.Models;

namespace SportSwipe.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SavedEvent> SavedEvents { get; set; }
        public DbSet<PageContent> PageContents { get; set; }
    }
}