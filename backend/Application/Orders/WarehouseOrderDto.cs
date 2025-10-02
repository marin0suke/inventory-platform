using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Application.Orders;

public record WarehouseOrderDto(
    Guid Id,
    OrderStatus Status,
    DateTime CreatedAt,
    string? ApprovedBy,
    DateTime? ShippedAt,
    string? ShippedBy,
    IReadOnlyCollection<OrderLineDto> Lines)
{
    public static WarehouseOrderDto FromOrder(Order order)
    {
        return new WarehouseOrderDto(
            order.Id,
            order.Status,
            order.CreatedAt,
            order.ApprovedBy,
            order.ShippedAt,
            order.ShippedBy,
            order.Lines.Select(OrderLineDto.FromOrderLine).ToList());
    }
}

public record OrderLineDto(
    Guid ProductId,
    int Quantity,
    decimal UnitPriceAmount,
    string UnitPriceCurrency)
{
    public static OrderLineDto FromOrderLine(OrderLine orderLine)
    {
        return new OrderLineDto(
            orderLine.ProductId,
            orderLine.Quantity,
            orderLine.UnitPrice.Amount,
            orderLine.UnitPrice.Currency);
    }
}