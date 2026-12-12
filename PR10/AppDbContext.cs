using System.IO;
using Microsoft.EntityFrameworkCore;
using Cinema.Models;

namespace Cinema
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cinema.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}