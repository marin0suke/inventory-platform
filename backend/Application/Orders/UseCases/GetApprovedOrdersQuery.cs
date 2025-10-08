using System.Runtime.CompilerServices;
using InventoryPlatform.Application.Orders;
using InventoryPlatform.Domain.Orders;

public record GetApprovedOrdersQuery();

public class GetApprovedOrdersHandler
{
    private readonly IOrderRepository _orders;

    public GetApprovedOrdersHandler(IOrderRepository orders) => _orders = orders;

    public async Task<IReadOnlyList<WarehouseOrderDto>> Handle(GetApprovedOrdersQuery query, CancellationToken ct)
    {
        var approved = await _orders.GetApprovedAsync(ct);
        return approved.Select(WarehouseOrderDto.FromOrder).ToList();
    }
}

// phase 3 step 2. warehouse usecases.