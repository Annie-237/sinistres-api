
using appli_de_sinistre.Models;
using Microsoft.EntityFrameworkCore;

namespace appli_de_sinistre.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<Client> Clients { get; set; }
        public DbSet<Sinistre> Sinistres { get; set; }
        public DbSet<Courtier> Courtiers { get; set; }
        
    }
}
