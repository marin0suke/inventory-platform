using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders.UseCases;

public interface IApproveOrderUseCase
{
    Task<Order> ExecuteAsync(Guid orderId, string approverId, decimal expectedTotal, CancellationToken ct = default);
}

// phase2 7.6. happy path.