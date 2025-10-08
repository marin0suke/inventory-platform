using System.Net;
using System.Net.Http.Json;
using InventoryPlatform.Domain.Orders;
using InventoryPlatform.Infrastructure.Persistence;
using InventoryPlatform.Tests.IntegrationTests.TestFixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace InventoryPlatform.Tests.IntegrationTests.WarehouseBff;

public class MarkOrderAsShippedTests : IClassFixture<WarehouseBffWebApplicationFactory>
{
    private readonly WarehouseBffWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public MarkOrderAsShippedTests(WarehouseBffWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task MarkOrderAsShipped_WhenOrderIsApproved_UpdatesOrderToShipped()
    {
        // Arrange
        var orderId = await SeedApprovedOrderAsync();
        var shipRequest = new { ShippedBy = "warehouse-user" };

        // Act
        var response = await _client.PostAsJsonAsync($"/orders/{orderId}/ship", shipRequest);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify order was updated in database
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var order = await context.Orders.FindAsync(orderId);

        Assert.NotNull(order);
        Assert.Equal(OrderStatus.Shipped, order.Status);
        Assert.Equal("warehouse-user", order.ShippedBy);
        Assert.NotNull(order.ShippedAt);
        Assert.True(order.ShippedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task MarkOrderAsShipped_WhenOrderDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var nonExistentOrderId = Guid.NewGuid();
        var shipRequest = new { ShippedBy = "warehouse-user" };

        // Act
        var response = await _client.PostAsJsonAsync($"/orders/{nonExistentOrderId}/ship", shipRequest);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MarkOrderAsShipped_WhenOrderIsNotApproved_ReturnsBadRequest()
    {
        // Arrange
        var orderId = await SeedPendingOrderAsync();
        var shipRequest = new { ShippedBy = "warehouse-user" };

        // Act
        var response = await _client.PostAsJsonAsync($"/orders/{orderId}/ship", shipRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MarkOrderAsShipped_WhenOrderAlreadyShipped_ReturnsBadRequest()
    {
        // Arrange
        var orderId = await SeedShippedOrderAsync();
        var shipRequest = new { ShippedBy = "another-user" };

        // Act
        var response = await _client.PostAsJsonAsync($"/orders/{orderId}/ship", shipRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MarkOrderAsShipped_WithEmptyShippedBy_ReturnsBadRequest()
    {
        // Arrange
        var orderId = await SeedApprovedOrderAsync();
        var shipRequest = new { ShippedBy = "" };

        // Act
        var response = await _client.PostAsJsonAsync($"/orders/{orderId}/ship", shipRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<Guid> SeedApprovedOrderAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();
        context.Orders.RemoveRange(context.Orders);

        var order = new Order();
        order.AddLine(Guid.NewGuid(), 5, new Money(10.00m, "NZD"));
        order.Submit("test-submitter");
        order.Approve("test-approver", 50.00m);

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return order.Id;
    }

    private async Task<Guid> SeedPendingOrderAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();
        context.Orders.RemoveRange(context.Orders);

        var order = new Order();
        order.AddLine(Guid.NewGuid(), 3, new Money(15.00m, "NZD"));

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return order.Id;
    }

    private async Task<Guid> SeedShippedOrderAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();
        context.Orders.RemoveRange(context.Orders);

        var order = new Order();
        order.AddLine(Guid.NewGuid(), 2, new Money(20.00m, "NZD"));
        order.Submit("test-submitter");
        order.Approve("test-approver", 40.00m);
        order.MarkAsShipped("previous-user");

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return order.Id;
    }
}