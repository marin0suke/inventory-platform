namespace InventoryPlatform.Domain.Orders;

public class Money
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!; // EF will populate. null-forgiving initialiser.

    public Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be null or empty", nameof(currency));
        
        Amount = amount;
        Currency = currency;
    }

    private Money() { }

    public override bool Equals(object? obj)
    {
        if (obj is Money other)
            return Amount == other.Amount && Currency == other.Currency;
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Amount, Currency);
    }
}