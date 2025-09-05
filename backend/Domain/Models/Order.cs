namespace InventoryPlatform.Domain.Models;

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Customer { get; private set; }
    public string Product { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Order(string customer, string product, int quantity)
    {
        Customer = customer;
        Product = product;
        Quantity = quantity;
    }
}
