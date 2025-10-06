namespace Adapters.Inbound.WebApi.DTOs;

using Domain.Entities;

public record CreateProductRequest(string Sku, string Name, string Category, decimal Price, int Stock);

public record ProductResponse(Guid Id, string Sku, string Name, string Category, decimal Price, int Stock)
{
    public static ProductResponse FromDomain(Product p) => new(p.Id, p.Sku, p.Name, p.Category, p.Price, p.Stock);
}
