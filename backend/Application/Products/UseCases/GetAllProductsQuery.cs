namespace InventoryPlatform.Application.Products.UseCases;
public class GetAllProductsQuery
{
    private readonly IProductRepository _productRepository;

    public GetAllProductsQuery(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyCollection<ProductDto>> ExecuteAsync(CancellationToken ct)
    {
        var product = await _productRepository.GetAllAsync(ct);
        return product.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.Description,
            p.Price
         )).ToList();
    }
}
