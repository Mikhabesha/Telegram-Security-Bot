using Microsoft.EntityFrameworkCore;
using SecurityBot.Model;  

namespace SecurityBot.Data
{
    public class AppDbContext : DbContext
    {
     public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<SecurityIncident> SecurityIncidents => Set<SecurityIncident>();
    }
}
