using InventoryPlatform.Domain.Products;

namespace InventoryPlatform.Application.Products;

public interface IProductRepository
{
    // get by id, get all, addasync, savechangesasync.
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Product?>> GetAllAsync(CancellationToken ct);

    Task AddAsync(Product product, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

