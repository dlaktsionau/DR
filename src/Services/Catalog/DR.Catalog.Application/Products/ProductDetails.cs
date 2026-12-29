namespace DR.Catalog.Application.Products;

public sealed record ProductDetails(
    Guid Id,
    string Name,
    string? Description,
    DateTimeOffset CreatedAtUtc);