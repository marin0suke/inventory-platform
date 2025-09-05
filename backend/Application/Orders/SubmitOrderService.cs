using InventoryPlatform.Domain.Models;

namespace InventoryPlatform.Application.Orders;

public class SubmitOrderService
{
    private readonly List<Order> _orders = new();

    public Order Submit(string customer, string product, int quantity)
    {
        var order = new Order(customer, product, quantity);
        _orders.Add(order);
        return order;
    }

    public IEnumerable<Order> GetAll() => _orders;
}