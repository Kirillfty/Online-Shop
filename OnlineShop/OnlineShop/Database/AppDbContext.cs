using Microsoft.EntityFrameworkCore;
using OnlineShop.Database.Entity;

namespace OnlineShop.Database;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    
    
    protected override void OnModelCreating(ModelBuilder m)
    {
       m.Entity<Order>()
           .HasOne(o=>o.Customer)
           .WithMany(c=>c.Orders)
           .HasForeignKey(o=>o.CustomerId);

       m.Entity<Order>()
           .HasMany(o => o.Products)
           .WithMany(p => p.Orders);
    }
}