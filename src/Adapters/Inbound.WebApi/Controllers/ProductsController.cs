using Microsoft.AspNetCore.Mvc;
using Application.Services;
using Adapters.Inbound.WebApi.DTOs;

namespace Adapters.Inbound.WebApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _svc;

    public ProductsController(IProductService svc)
    {
        _svc = svc;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(CancellationToken ct)
    {
        var items = await _svc.GetAllAsync(ct);
        return Ok(items.Select(ProductResponse.FromDomain));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken ct)
    {
        var p = await _svc.GetByIdAsync(id, ct);
        if (p is null) return NotFound();
        return Ok(ProductResponse.FromDomain(p));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest request, CancellationToken ct)
    {
        var p = await _svc.CreateAsync(request.Sku, request.Name, request.Category, request.Price, request.Stock, ct);
        var resp = ProductResponse.FromDomain(p);
        return CreatedAtAction(nameof(GetById), new { id = resp.Id }, resp);
    }
}
