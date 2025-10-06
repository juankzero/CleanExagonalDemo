namespace Application.Services;

using Domain.Entities;
using Domain.Ports;

public interface IProductService
{
    Task<Product> CreateAsync(string sku, string name, string category, decimal price, int stock, CancellationToken ct = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default);
}

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<Product> CreateAsync(string sku, string name, string category, decimal price, int stock, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU is required", nameof(sku));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price), "Price must be >= 0");
        if (stock < 0) throw new ArgumentOutOfRangeException(nameof(stock), "Stock must be >= 0");

        var product = new Product(Guid.NewGuid(), sku.Trim(), name.Trim(), category.Trim(), price, stock);
        return await _repo.AddAsync(product, ct);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default) => _repo.GetByIdAsync(id, ct);

    public Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default) => _repo.GetAllAsync(ct);
}
