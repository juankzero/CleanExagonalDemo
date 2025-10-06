using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using FluentAssertions;
using Adapters.Inbound.WebApi.DTOs;

namespace WebApi.Tests;

public class ProductsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_then_Get_should_work()
    {
        var client = _factory.CreateClient();
        var dto = new CreateProductRequest("SKU-123","Vestido Floral","Ropa Niña",499,20);

        var post = await client.PostAsJsonAsync("/api/products", dto);
        post.EnsureSuccessStatusCode();

        var created = await post.Content.ReadFromJsonAsync<ProductResponse>();
        created.Should().NotBeNull();
        created!.Sku.Should().Be("SKU-123");

        var get = await client.GetAsync($"/api/products/{created.Id}");
        get.EnsureSuccessStatusCode();

        var fetched = await get.Content.ReadFromJsonAsync<ProductResponse>();
        fetched!.Id.Should().Be(created.Id);
    }
}
