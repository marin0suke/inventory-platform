using InventoryPlatform.Application.Products;
using InventoryPlatform.Infrastructure.Persistence;
using InventoryPlatform.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- CORS: allow sales web dev origin ---
const string DevCors = "DevCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(DevCors, policy =>
        policy.WithOrigins("http://localhost:5176")  // Sales web (TBD)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// repo registration
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Swagger + minimal API setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Use CORS in dev
app.UseCors(DevCors);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => "Sales BFF is running ✅");

app.Run();

// Make Program class accessible for testing
public partial class Program { }
