using InventoryPlatform.Application.Products;
using InventoryPlatform.Application.Products.UseCases;
using InventoryPlatform.Domain.Products;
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
        policy.WithOrigins("http://localhost:5177")  // Sales web
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// repo registration
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// use case registration
builder.Services.AddScoped<GetAllProductsQuery>();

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

// --- GET all products ---
app.MapGet("/api/products", async (GetAllProductsQuery query, CancellationToken ct) =>
{
    var products = await query.ExecuteAsync(ct);
    return Results.Ok(products);
});

// --- Seed endpoint: populate Products table with demo data ---
// This endpoint should be called ONCE after the database is created
// After calling it, you can comment it out or delete it
// app.MapPost("/api/seed-products", async (IProductRepository repo, CancellationToken ct) =>
// {
//     // Check if we already have products to avoid duplicates
//     var existingProducts = await repo.GetAllAsync(ct);
//     if (existingProducts.Any())
//     {
//         return Results.BadRequest(new { error = "Products already seeded. Database has existing products." });
//     }

//     // Create products that match the ProductIds already referenced in OrderLines
//     // These ProductIds exist in your office-bff/warehouse-bff OrderLines data
//     var products = new List<Product>
//     {
//         // Product 1: Matches existing ProductId in OrderLines
//         CreateProductWithId(
//             Guid.Parse("063EC274-4F01-4EDD-B882-A5083E48D5EC"),
//             "Laptop Pro 15\"",
//             "High-performance laptop with 16GB RAM and 512GB SSD",
//             999.99m
//         ),

//         // Product 2: Matches existing ProductId in OrderLines
//         CreateProductWithId(
//             Guid.Parse("16324AA9-BDDB-422C-99C2-BAE29AA978D5"),
//             "Wireless Mouse",
//             "Ergonomic wireless mouse with precision tracking",
//             49.99m
//         ),

//         // Product 3: Matches existing ProductId in OrderLines
//         CreateProductWithId(
//             Guid.Parse("02D5AEB9-02CD-48AB-B1F2-797A7EA62AC8"),
//             "USB-C Hub",
//             "7-port USB-C hub with power delivery",
//             79.99m
//         ),

//         // Product 4: Matches existing ProductId in OrderLines
//         CreateProductWithId(
//             Guid.Parse("9581B128-9A05-465D-BECE-92C2C423DCE7"),
//             "Monitor Stand",
//             "Adjustable height monitor stand with cable management",
//             129.99m
//         ),

//         // Product 5: Matches existing ProductId in OrderLines
//         CreateProductWithId(
//             Guid.Parse("6CAA119E-6880-421D-8822-1846B271C4DF"),
//             "Mechanical Keyboard",
//             "RGB mechanical keyboard with blue switches",
//             149.99m
//         ),

//         // Additional products for the sales catalog (new products, not in orders yet)
//         new Product("Webcam HD", "1080p webcam with built-in microphone", 89.99m),
//         new Product("Desk Lamp LED", "Adjustable LED desk lamp with USB charging", 39.99m),
//         new Product("External SSD 1TB", "Portable external SSD with USB-C", 159.99m),
//         new Product("Bluetooth Headset", "Noise-cancelling wireless headset", 199.99m),
//         new Product("Laptop Sleeve", "Protective laptop sleeve for 15\" laptops", 29.99m)
//     };

//     // Add all products to the repository
//     foreach (var product in products)
//     {
//         await repo.AddAsync(product, ct);
//     }

//     // Persist all changes to the database in one transaction
//     await repo.SaveChangesAsync(ct);

//     return Results.Ok(new
//     {
//         message = "Products seeded successfully",
//         count = products.Count,
//         products = products.Select(p => new { p.Id, p.Name, p.Price })
//     });
// });

app.Run();

// Helper method to create a Product with a specific Id
// Normally Product generates its own Id in the constructor, but for seeding
// we need to match existing ProductIds in OrderLines
// Product CreateProductWithId(Guid id, string name, string description, decimal price)
// {
//     // Use reflection to create Product and set the Id
//     // This is a workaround since Product.Id has a private setter
//     var product = new Product(name, description, price);

//     // Use reflection to set the Id property that has a private setter
//     typeof(Product)
//         .GetProperty(nameof(Product.Id))!
//         .SetValue(product, id);

//     return product;
// }

// Make Program class accessible for testing
public partial class Program { }
