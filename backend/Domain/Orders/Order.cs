namespace InventoryPlatform.Domain.Orders;

public class Order
{
    private readonly List<OrderLine> _lines = new();
    
    public Guid Id { get; private set; } = Guid.NewGuid();
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Order() { }

    public void AddLine(Guid productId, int quantity, Money unitPrice)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot add lines to a non-pending order");
        
        var line = new OrderLine(productId, quantity, unitPrice);
        _lines.Add(line);
    }

    public void Submit(string submittedBy)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be submitted");
        if (!_lines.Any())
            throw new InvalidOperationException("Cannot submit an order without lines");
        
        Status = OrderStatus.Submitted;
    }

    public void Approve(string approverId, decimal expectedTotal)
    {
        if (Status != OrderStatus.Submitted)
            throw new InvalidOperationException("Only submitted orders can be approved");
        
        Status = OrderStatus.Approved;
    }
}
