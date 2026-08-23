using Microsoft.EntityFrameworkCore;
using NotificationSystem.Entities.Concrete;

namespace NotificationSystem.DataAccess.Concrete.Contexts{
    public class NotificationAppDbContext:DbContext
    {
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string baseDirectory = AppContext.BaseDirectory;
        string dbPath = Path.Combine(baseDirectory, "notifications.db");

        optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
       
    }
}