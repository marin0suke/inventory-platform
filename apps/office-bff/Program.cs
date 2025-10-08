using InventoryPlatform.Application.ServerInfo;
using InventoryPlatform.Application.Orders;
using InventoryPlatform.Application.Orders.UseCases;
using Microsoft.EntityFrameworkCore;
using InventoryPlatform.Infrastructure.Persistence;
using InventoryPlatform.Infrastructure.Persistence.Repositories;
using Office.Bff.Contracts;
using Microsoft.AspNetCore.Mvc;



var builder = WebApplication.CreateBuilder(args);

// --- Swagger for easy local discovery ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- CORS: allow only the Office web dev origin (tight, explicit) ---
const string DevCors = "DevCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(DevCors, policy =>
        policy.WithOrigins("http://localhost:5173")  // Office web
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddScoped<ServerInfoService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IApproveOrderUseCase, ApproveOrderUseCase>(); // phase 2 7.6 happy path.

// Clean Architecture Use Cases
builder.Services.AddScoped<SubmitOrderUseCase>();
builder.Services.AddScoped<GetAllOrdersQuery>();
builder.Services.AddScoped<GetOrderForReviewQuery>();


// Old service - keeping for now during transition
builder.Services.AddSingleton<SubmitOrderService>(); // phase2. - will be replaced with use cases

var app = builder.Build();

// Use CORS in dev. In prod, you'd scope by env and be stricter.
app.UseCors(DevCors);

// Swagger UI is great while iterating locally
app.UseSwagger();
app.UseSwaggerUI();

// --- Health endpoint: probes + quick sanity check ---
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// --- Tiny ping for phase 1 wiring from the frontend ---
app.MapGet("/api/ping", (ServerInfoService svc) => Results.Ok(new { message = svc.GetMessage() }));

// Clean Architecture endpoints
app.MapPost("/api/orders", async (SubmitOrderUseCase useCase, OfficeOrderDto dto) => 
{
    var order = await useCase.ExecuteAsync(dto.Customer, dto.Product, dto.Quantity);
    return Results.Ok(order);
});

app.MapGet("/api/orders", async (GetAllOrdersQuery query) => 
{
    var orders = await query.ExecuteAsync();
    return Results.Ok(orders);
});

// Legacy endpoints - keeping for comparison during transition
app.MapPost("/api/orders/legacy", (SubmitOrderService svc, OfficeOrderDto dto) => // phase2. POST command submit an order.
{
    var order = svc.Submit(dto.Customer, dto.Product, dto.Quantity);
    return Results.Ok(order);
});

app.MapGet("/api/orders/legacy", (SubmitOrderService svc) => // phase2. GET query fetch all orders.
{
    return Results.Ok(svc.GetAll());
});

app.MapGet("/api/orders/{orderId:guid}/review", async (
    GetOrderForReviewQuery query,
    Guid orderId,
    CancellationToken ct
) =>
{
    var order = await query.ExecuteAsync(orderId, ct);

    return order is null
        ? Results.NotFound(new { error = $"Order {orderId} not found or not submitted" })
        : Results.Ok(order);
});


app.MapPost("/api/orders/approve", async (
    [FromBody] ApproveOrderRequestDto dto,
    IApproveOrderUseCase useCase) =>
{
    await useCase.ExecuteAsync(dto.OrderId, dto.ApprovedBy, dto.expectedTotal);
    return Results.NoContent();
});



app.Run();
