using Microsoft.EntityFrameworkCore;
using ModernCRUDAPI1.Models;

namespace ModernCRUDAPI1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
        public DbSet<User> users => Set<User>();
    }
}
