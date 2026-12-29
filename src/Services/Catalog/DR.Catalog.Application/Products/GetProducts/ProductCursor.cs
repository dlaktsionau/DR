namespace DR.Catalog.Application.Products.GetProducts;

public sealed record ProductCursor(
    DateTimeOffset CreatedAtUtc,
    Guid Id);