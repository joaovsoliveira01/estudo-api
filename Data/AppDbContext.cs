using Microsoft.EntityFrameworkCore;
using ProjetoApi.Models;

namespace ProjetoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Personagem> Personagens { get; set; }
    }
}
