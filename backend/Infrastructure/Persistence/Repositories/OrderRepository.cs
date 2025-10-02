using Microsoft.EntityFrameworkCore;
using InventoryPlatform.Application.Orders;
using InventoryPlatform.Domain.Orders;

namespace InventoryPlatform.Infrastructure.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Orders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public async Task<IReadOnlyList<Order>> GetPendingAsync(int skip, int take, CancellationToken ct = default)
    {
        return await _context.Orders
            .Where(o => o.Status == OrderStatus.Pending)
            .Skip(skip)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(int skip, int take, CancellationToken ct = default)
    {
        return await _context.Orders
            .Include(o => o.Lines)
            .Skip(skip)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        await _context.Orders.AddAsync(order, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> GetApprovedAsync(CancellationToken ct)
    {
        return await _context.Orders
            .Include(o => o.Lines)
            .Where(o => o.Status == OrderStatus.Approved)
            .ToListAsync(ct);
    }
}