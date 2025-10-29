
using Microsoft.EntityFrameworkCore;
using InventoryPlatform.Domain.Products;
using InventoryPlatform.Application.Products;

namespace InventoryPlatform.Infrastructure.Persistence.Repositories;
public class ProductRepository : IProductRepository
{
    // use the database - dependency injection pattern to add db.
    private readonly AppDbContext _db;

    public ProductRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _db.Products
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<IReadOnlyList<Product?>> GetAllAsync(CancellationToken ct)
    {
        return await _db.Products
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AddAsync(Product product, CancellationToken ct)
    {
        await _db.Products.AddAsync(product, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await _db.SaveChangesAsync(ct);
    }
}