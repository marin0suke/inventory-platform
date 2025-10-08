using System.Net.Http.Json;
using InventoryPlatform.Application.Orders;
using InventoryPlatform.Domain.Orders;
using InventoryPlatform.Infrastructure.Persistence;
using InventoryPlatform.Tests.IntegrationTests.TestFixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace InventoryPlatform.Tests.IntegrationTests.WarehouseBff;

public class GetApprovedOrdersTests : IClassFixture<WarehouseBffWebApplicationFactory>
{
    private readonly WarehouseBffWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public GetApprovedOrdersTests(WarehouseBffWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetApprovedOrders_WhenNoApprovedOrders_ReturnsEmptyList()
    {
        // Arrange
        await _factory.SeedTestDataAsync();

        // Act
        var response = await _client.GetAsync("/approved-orders");

        // Assert
        response.EnsureSuccessStatusCode();
        var orders = await response.Content.ReadFromJsonAsync<List<WarehouseOrderDto>>();
        Assert.NotNull(orders);
        Assert.Empty(orders);
    }

    [Fact]
    public async Task GetApprovedOrders_WhenApprovedOrdersExist_ReturnsApprovedOrders()
    {
        // Arrange
        await SeedApprovedOrdersAsync();

        // Act
        var response = await _client.GetAsync("/approved-orders");

        // Assert
        response.EnsureSuccessStatusCode();
        var orders = await response.Content.ReadFromJsonAsync<List<WarehouseOrderDto>>();

        Assert.NotNull(orders);
        Assert.Single(orders);

        var order = orders.First();
        Assert.Equal(OrderStatus.Approved, order.Status);
        Assert.Equal("test-approver", order.ApprovedBy);
        Assert.NotEmpty(order.Lines);
    }

    [Fact]
    public async Task GetApprovedOrders_OnlyReturnsApprovedOrders_NotPendingOrSubmitted()
    {
        // Arrange
        await SeedMixedOrderStatusesAsync();

        // Act
        var response = await _client.GetAsync("/approved-orders");

        // Assert
        response.EnsureSuccessStatusCode();
        var orders = await response.Content.ReadFromJsonAsync<List<WarehouseOrderDto>>();

        Assert.NotNull(orders);
        Assert.Single(orders); // Only the approved order
        Assert.All(orders, order => Assert.Equal(OrderStatus.Approved, order.Status));
    }

    private async Task SeedApprovedOrdersAsync()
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
    }

    private async Task SeedMixedOrderStatusesAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();
        context.Orders.RemoveRange(context.Orders);

        // Pending order
        var pendingOrder = new Order();
        pendingOrder.AddLine(Guid.NewGuid(), 2, new Money(15.00m, "NZD"));

        // Submitted order
        var submittedOrder = new Order();
        submittedOrder.AddLine(Guid.NewGuid(), 3, new Money(20.00m, "NZD"));
        submittedOrder.Submit("test-submitter");

        // Approved order
        var approvedOrder = new Order();
        approvedOrder.AddLine(Guid.NewGuid(), 4, new Money(25.00m, "NZD"));
        approvedOrder.Submit("test-submitter");
        approvedOrder.Approve("test-approver", 100.00m);

        context.Orders.AddRange(pendingOrder, submittedOrder, approvedOrder);
        await context.SaveChangesAsync();
    }
}