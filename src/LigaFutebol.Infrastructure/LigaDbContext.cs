using LigaFutebol.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace LigaFutebol.Infrastructure
{
    public class LigaDbContext : DbContext
    {
        public LigaDbContext(DbContextOptions<LigaDbContext> options) : base(options) { }
        public DbSet<Team> Teams { get; set; } = null!;
        public DbSet<Match> Matches { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Team>().HasIndex(t => t.Name).IsUnique();
        }
    }
}
