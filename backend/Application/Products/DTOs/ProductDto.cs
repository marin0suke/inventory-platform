namespace InventoryPlatform.Application.Products;

public record ProductDto(string Name, string Description, decimal Price); 
// could add inventory here too? if we are supporting for quick add - also this is a generic DTO so maybe everything bar auditing and tracking?