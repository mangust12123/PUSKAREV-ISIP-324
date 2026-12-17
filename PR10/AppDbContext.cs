using Microsoft.EntityFrameworkCore;
using PCBuilder.Models;
using System.IO;

namespace PCBuilder
{
    public class AppDbContext : DbContext
    {
        private static readonly string DbPath = Path.Combine(
            System.AppDomain.CurrentDomain.BaseDirectory, "PCBuilder.db");

        public DbSet<Component> Components { get; set; }
        public DbSet<ComponentType> ComponentTypes { get; set; }
        public DbSet<SavedBuild> SavedBuilds { get; set; }
        public DbSet<SavedBuildComponent> SavedBuildComponents { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite($"Data Source={DbPath}");

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<SavedBuildComponent>()
              .HasOne(x => x.Component).WithMany();
            mb.Entity<SavedBuildComponent>()
              .HasOne(x => x.SavedBuild).WithMany(b => b.BuildComponents)
              .HasForeignKey(x => x.SavedBuildId);
        }
    }
}