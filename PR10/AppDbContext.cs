#nullable disable
using Microsoft.EntityFrameworkCore;
using PR10.Models;
using System.IO;

namespace PR10
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(Directory.GetCurrentDirectory(), "PR10Store.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}