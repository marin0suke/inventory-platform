using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders.UseCases;

public class SubmitOrderUseCase
{
    private readonly IOrderRepository _orderRepository;

    public SubmitOrderUseCase(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Order> ExecuteAsync(string customer, string product, int quantity, CancellationToken ct = default)
    {
        // Create new order (using current simple structure)
        var order = new Order();
        
        // TODO: Once we enhance Order domain model:
        // - Add customer information to Order
        // - Create OrderLine with ProductId, Quantity, UnitPrice
        // - Call order.AddLine(productId, quantity, unitPrice)
        // - Call order.Submit(submittedBy)
        
        await _orderRepository.AddAsync(order, ct);
        await _orderRepository.SaveChangesAsync(ct);
        
        return order;
    }
}