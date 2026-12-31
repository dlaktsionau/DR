namespace DR.Catalog.Application.Products.GetProducts;

public sealed record ProductPage(
    IReadOnlyList<ProductDetails> Items,
    ProductCursor? NextCursor);