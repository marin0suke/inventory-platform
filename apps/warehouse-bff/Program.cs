using InventoryPlatform.Application.Orders.UseCases;
using InventoryPlatform.Application.Orders;
using InventoryPlatform.Infrastructure.Persistence;
using InventoryPlatform.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repository and handlers
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<GetApprovedOrdersHandler>();
builder.Services.AddScoped<MarkOrderAsShippedHandler>();

// Swagger + minimal API setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => "Warehouse BFF is running ✅");

app.MapGet("/approved-orders", async (
    GetApprovedOrdersHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(new GetApprovedOrdersQuery(), ct);
    return Results.Ok(result);
});

app.MapPost("/orders/{id}/ship", async (
    Guid id,
    ShipRequest body,
    MarkOrderAsShippedHandler handler,
    CancellationToken ct) =>
{
    // Validate input
    if (string.IsNullOrWhiteSpace(body.ShippedBy))
        return Results.BadRequest("ShippedBy is required");

    try
    {
        await handler.Handle(new MarkOrderAsShippedCommand(id, body.ShippedBy), ct);
        return Results.NoContent();
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("Order not found"))
    {
        return Results.NotFound();
    }
    catch (InvalidOperationException)
    {
        return Results.BadRequest();
    }
});

app.Run();

public record ShipRequest(string ShippedBy);

// Make Program class accessible for testing
public partial class Program { }

