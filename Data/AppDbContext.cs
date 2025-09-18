using Microsoft.EntityFrameworkCore;
using CafeAPI.Models;

namespace CafeAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Table>()
                .HasIndex(t => t.TableNumber)
                .IsUnique();

            modelBuilder.Entity<Menu>()
                .Property(m => m.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Table>().HasData(
                new Table { Id = 1, TableNumber = 1, Capacity = 2 },
                new Table { Id = 2, TableNumber = 2, Capacity = 2 },
                new Table { Id = 3, TableNumber = 3, Capacity = 4 }
            );

            modelBuilder.Entity<Menu>().HasData(
                new Menu { Id = 1, Name = "Ice Matcha", Price = 55, Description = "Matcha med vaniljsirap, is och mjölk", IsPopular = true},
                new Menu { Id = 2, Name = "Kanelbulle", Price = 35, Description = "Bulle fylld med kanelfyllning ", IsPopular = true },
                new Menu { Id = 3, Name = "ChaiLatte",  Price = 55, Description = "Kryddigt sötat te med smak av kanel och kardemumma.", IsPopular = false}
            );

        }
    }
}
