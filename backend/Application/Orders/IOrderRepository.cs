using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetPendingAsync(int skip, int take, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetAllAsync(int skip, int take, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetApprovedAsync(CancellationToken ct); // phase 3 step 2 warehouse use cases.
}