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
        // For now, get pending orders. Later this could be enhanced to:
        // - Get orders by different criteria
        // - Support different sorting options  
        // - Return DTOs instead of domain objects
        
        return await _orderRepository.GetPendingAsync(skip, take, ct);
    }
}