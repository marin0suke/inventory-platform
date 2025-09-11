using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders.UseCases;

public class GetAllOrdersQuery
{
    private readonly IOrderRepository _orderRepository;

    public GetAllOrdersQuery(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<IReadOnlyList<Order>> ExecuteAsync(int skip = 0, int take = 50, CancellationToken ct = default)
    {
        // Get all orders regardless of status
        return await _orderRepository.GetAllAsync(skip, take, ct);
    }
}