namespace InventoryPlatform.Application.Orders.UseCases;

using InventoryPlatform.Domain.Orders;

public record MarkOrderAsShippedCommand(Guid OrderId, string ShippedBy);

public class MarkOrderAsShippedHandler // orchestrator - pure application logic.
{
    private readonly IOrderRepository _orders;

    public MarkOrderAsShippedHandler(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task Handle(MarkOrderAsShippedCommand cmd, CancellationToken ct)
    {
        // Retrieve the aggregate root
        var order = await _orders.GetByIdAsync(cmd.OrderId, ct)
            ?? throw new InvalidOperationException("Order not found");

        // Invoke domain logic (enforces business rules)
        order.MarkAsShipped(cmd.ShippedBy);

        // Persist changes
        await _orders.SaveChangesAsync(ct);
    }
}