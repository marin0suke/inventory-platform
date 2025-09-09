using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id); // define primary key.

        builder.Property(o => o.Status) 
            .HasConversion<string>()   // store enum as text
            .IsRequired();

        builder.OwnsMany(o => o.Lines, line =>
        {
            line.WithOwner().HasForeignKey("OrderId");
            line.Property(l => l.ProductId).IsRequired();
            line.Property(l => l.Quantity).IsRequired();
            line.OwnsOne(l => l.UnitPrice, money =>
            {
                money.Property(m => m.Amount).HasColumnType("decimal(18,2)");
                money.Property(m => m.Currency).HasMaxLength(3);
            });
        });

        builder.Property<long>("Version").IsConcurrencyToken();
    }
}