using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);
        
        builder.Property(o => o.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.Property(o => o.SubmittedBy)
            .HasMaxLength(100);

        builder.Property(o => o.ApprovedBy)
            .HasMaxLength(100);

        // Add index on Status for common queries
        builder.HasIndex(o => o.Status);

        // Configure OrderLines as owned entities
        builder.OwnsMany(o => o.Lines, line =>
        {
            line.ToTable("OrderLines");
            line.WithOwner().HasForeignKey("OrderId");
            line.HasKey("OrderId", "ProductId"); // Composite key
            
            line.Property(l => l.ProductId).IsRequired();
            line.Property(l => l.Quantity).IsRequired();
            
            // Configure Money as owned type within OrderLine
            line.OwnsOne(l => l.UnitPrice, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();
                money.Property(m => m.Currency)
                    .HasMaxLength(3)
                    .IsRequired();
            });
        });

        // Optimistic concurrency
        builder.Property<long>("Version").IsConcurrencyToken();
    }
}