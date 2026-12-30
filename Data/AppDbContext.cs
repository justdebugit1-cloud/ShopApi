using Microsoft.EntityFrameworkCore;
using ShopApi.Models;
namespace ShopApi.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
public DbSet<Product> Products => Set<Product>();
public DbSet<Order> Orders => Set<Order>();
public DbSet<OrderItem> OrderItems => Set<OrderItem>();
protected override void OnModelCreating(ModelBuilder b)
{
    // The database forgets that CreatedAt is UTC. Mark it again when reading.
    b.Entity<Order>().Property(o => o.CreatedAt)
    .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    b.Entity<Product>().HasData(
    new Product { Id = 1, Name = "Wireless Headphones",
    Description = "Noise cancelling, 30h battery",
    Price = 129m, Category = "Electronics", Stock = 12,
    ImageUrl =
    "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400" },

    new Product { Id = 2, Name = "Denim Jacket",
    Description = "Classic fit, all seasons",
    Price = 59m, Category = "Fashion", Stock = 3,
    ImageUrl =
    "https://images.unsplash.com/photo-1543076447-215ad9ba6923?w=400" },

    new Product { Id = 3, Name = "Coffee Mug",
    Description = "Holds exactly one debugging session",
    Price = 12m, Category = "Home", Stock = 40,
    ImageUrl =
    "https://images.unsplash.com/photo-1616241673111-508b4662c707?w=400" },
    
    new Product { Id = 4, Name = "Mechanical Keyboard",
    Description = "Loud enough to annoy your whole team",
    Price = 89m, Category = "Electronics", Stock = 0,
    ImageUrl =
    "https://images.unsplash.com/photo-1595044426077-d36d9236d54a?w=400" }
    );
  }
}