using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders.UseCases;

public class GetOrderForReviewQuery
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderForReviewQuery(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Order?> ExecuteAsync(Guid orderId, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, ct);

        if (order is null)
            return null;

        return order.Status == OrderStatus.Submitted ? order : null; // reviewer only sees orders that are in reviewable state.
    }
}

//phase 2 step 7.4.