using Microsoft.EntityFrameworkCore;
using TurboMartPOS.Models;

namespace TurboMartPOS
{
    public class TurboMartContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SalesReport> SalesReports { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(@"Server=.\SQLEXPRESS;Database=TurboMartDB;Trusted_Connection=True;TrustServerCertificate=True;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed a test user
            modelBuilder.Entity<User>().HasData(
             new User { UserId = 1, Username = "admin", Password = "admin123", Role = "admin" },
                new User { UserId = 2, Username = "cashier", Password = "cashier123", Role = "cashier" }
            );

           
        }
    }
}
