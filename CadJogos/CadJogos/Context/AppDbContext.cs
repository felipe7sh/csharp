using CadJogos.Models;
using Microsoft.EntityFrameworkCore;

namespace CadJogos.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Jogo> Jogos { get; set; }
    }
}
