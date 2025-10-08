using InventoryPlatform.Application.Orders.UseCases;
using InventoryPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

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
    await handler.Handle(new MarkOrderAsShippedCommand(id, body.ShippedBy), ct);
    return Results.NoContent();
});

app.Run();

public record ShipRequest(string ShippedBy);

