using Application.Services;
using Adapters.Outbound.InMemory;
using FluentAssertions;

namespace Application.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_should_create_and_return_product()
    {
        var repo = new InMemoryProductRepository();
        var svc = new ProductService(repo);

        var p = await svc.CreateAsync("SKU-001", "Camisa Niño", "Ropa Niño", 399, 10);

        p.Sku.Should().Be("SKU-001");
        p.Name.Should().Be("Camisa Niño");
        p.Price.Should().Be(399);
        p.Stock.Should().Be(10);
        p.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public async Task GetAll_should_return_inserted_items()
    {
        var repo = new InMemoryProductRepository();
        var svc = new ProductService(repo);

        await svc.CreateAsync("A", "Item A", "Cat", 100, 5);
        var items = await svc.GetAllAsync();

        items.Should().HaveCount(1);
    }
}
