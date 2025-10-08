namespace InventoryPlatform.Domain.Orders;

public class Order
{
    private readonly List<OrderLine> _lines = new(); // every new Order obj start with empty list _lines.

    public Guid Id { get; private set; } = Guid.NewGuid();
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? ShippedAt { get; private set; } // phase 3
    public string? ShippedBy { get; private set; } // phase 3
    public string? SubmittedBy { get; private set; } // phase2 step7. adding business traceability.
    public string? ApprovedBy { get; private set; } // phase2 step7. adding business traceability.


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
        if (!CanBeSubmitted()) // phase 2 step 7.1. 
            throw new InvalidOperationException("Order cannot be submitted.");
        if (string.IsNullOrWhiteSpace(submittedBy)) // phase2 step 7.1. requires name of actor.
            throw new ArgumentException("SubmittedBy is required.", nameof(submittedBy));

        SubmittedBy = submittedBy; // phase2 step7.1.
        Status = OrderStatus.Submitted;
    }

    public void Approve(string approverId, decimal expectedTotal)
    {
        if (!CanBeApproved()) // phase2 step 7.1.
            throw new InvalidOperationException("Only submitted orders can be approved.");
        if (string.IsNullOrWhiteSpace(approverId)) // phase2 step 7.1.
            throw new ArgumentException("Approver ID is required", nameof(approverId));

        var actualTotal = GetTotal().Amount; // phase2 step 7.1.
        if (actualTotal != expectedTotal) // phase2 step 7.1.
            throw new InvalidOperationException($"Expected total {expectedTotal} does not match total {actualTotal}");

        ApprovedBy = approverId; // phase2 step 7.1.
        Status = OrderStatus.Approved;
    }

    public bool CanBeSubmitted() => // phase2 step 7.1.
        Status == OrderStatus.Pending && _lines.Any();

    public bool CanBeApproved() => // phase2 step 7.1.
        Status == OrderStatus.Submitted && _lines.Any();

    public Money GetTotal() // phase2 step 7.1.
    {
        if (!_lines.Any())
            return new Money(0, "NZD");

        var currency = _lines.First().UnitPrice.Currency;

        if (_lines.Any(line => line.UnitPrice.Currency != currency))
            throw new InvalidOperationException("All order lines must use the same currency.");

        var total = _lines.Sum(line => line.UnitPrice.Amount * line.Quantity);
        return new Money(total, currency);
    }

    public void MarkAsShipped(string shippedBy) // phase 3 warehouse bff use case.
    {
        if (Status != OrderStatus.Approved)
            throw new InvalidOperationException("Only approved orders can be shipped.");

        Status = OrderStatus.Shipped;
        ShippedAt = DateTime.UtcNow;
        ShippedBy = shippedBy;
    }
}
