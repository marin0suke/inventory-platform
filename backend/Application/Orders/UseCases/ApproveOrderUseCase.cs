using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders.UseCases;

public class ApproveOrderUseCase : IApproveOrderUseCase
{
    private readonly IOrderRepository _orderRepository;

    public ApproveOrderUseCase(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Order> ExecuteAsync(Guid orderId, string approverId, decimal expectedTotal, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, ct);

        if (order is null)
            throw new InvalidOperationException($"Order with ID {orderId} not found");

        order.Approve(approverId, expectedTotal);

        await _orderRepository.SaveChangesAsync(ct);

        return order;
    }
}

//phase 2 step 7.3.