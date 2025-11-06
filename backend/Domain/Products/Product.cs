namespace InventoryPlatform.Domain.Products;
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }

    public Product(string name, string description, decimal price) // business ctor
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Price = price;
    }

    protected Product() { } // EF ctor
}