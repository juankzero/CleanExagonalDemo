namespace Adapters.Outbound.InMemory;

using Domain.Entities;
using Domain.Ports;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly Dictionary<Guid, Product> _storage = new();

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _storage.TryGetValue(id, out var p);
        return Task.FromResult(p);
    }

    public Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult(_storage.Values.AsEnumerable());

    public Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        _storage[product.Id] = product;
        return Task.FromResult(product);
    }
}
