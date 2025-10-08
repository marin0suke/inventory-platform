using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using InventoryPlatform.Infrastructure.Persistence;

namespace InventoryPlatform.Tests.IntegrationTests.TestFixtures;

public class WarehouseBffWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Override the connection string to use a temporary SQLite file
        var tempDbPath = Path.Combine(Path.GetTempPath(), $"test_db_{Guid.NewGuid()}.db");
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new[]
            {
                new KeyValuePair<string, string>("ConnectionStrings:DefaultConnection", $"Data Source={tempDbPath}")
            });
        });

        builder.UseEnvironment("Testing");
    }

    public async Task SeedTestDataAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Ensure database is created first
        await context.Database.EnsureCreatedAsync();

        // Clear existing data (only if tables exist)
        if (context.Database.CanConnect())
        {
            // Clear Orders table if it has data
            if (await context.Orders.AnyAsync())
            {
                context.Orders.RemoveRange(await context.Orders.ToListAsync());
                await context.SaveChangesAsync();
            }
        }

        // Add test data - you can customize this based on your needs
        // This would typically include creating approved orders for testing
    }
}