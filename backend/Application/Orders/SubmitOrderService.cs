using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders;

public class SubmitOrderService
{
    private readonly List<Order> _orders = new();

    public Order Submit(string customer, string product, int quantity)
    {
        var order = new Order();
        // For now, creating a simple order - this will need to be updated
        // to use the new DDD structure with proper product IDs and money values
        _orders.Add(order);
        return order;
    }

    public IEnumerable<Order> GetAll() => _orders;
}