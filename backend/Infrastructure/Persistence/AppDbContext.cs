using Microsoft.EntityFrameworkCore;
using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Order> Orders => Set<Order>(); // expose aggregate root only.

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly); // clean way to register entity configs. Keeps AppDbContext slim. 
    }
}

