using Microsoft.EntityFrameworkCore;
using InventoryPlatform.Domain.Orders;
using InventoryPlatform.Domain.Products;

namespace InventoryPlatform.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Order> Orders => Set<Order>(); // expose aggregate root only. this instead of get set, uses readonly expression-bodied property. 
    public DbSet<Product> Products => Set<Product>(); // concise, readonly so consumers can't accidentally assign to the property. guarantees DbSet always comes from current context, never cached or stale field. 

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly); // clean way to register entity configs. Keeps AppDbContext slim. 
    }
}

