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
        var order = new Order();
        
        // Add order line with product details
        var productId = Guid.NewGuid(); // In real system, this would come from a product catalog
        var unitPrice = new Money(999.99m, "NZD"); // Hardcoded for testing
        order.AddLine(productId, quantity, unitPrice);
        
        // Submit the order
        order.Submit(customer);
        
        await _orderRepository.AddAsync(order, ct);
        await _orderRepository.SaveChangesAsync(ct);
        
        return order;
    }
}