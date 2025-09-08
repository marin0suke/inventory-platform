namespace InventoryPlatform.Domain.Orders;

public enum OrderStatus
{
    Pending,
    Submitted,
    Approved,
    Shipped,
    Delivered,
    Cancelled
}