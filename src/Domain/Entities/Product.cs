namespace Domain.Entities;

public record Product(
    Guid Id,
    string Sku,
    string Name,
    string Category,
    decimal Price,
    int Stock
);
