using Microsoft.EntityFrameworkCore;

namespace SendMailApi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Email> Emails { get; set; }
    }
}
