namespace DR.Catalog.Application.Products.GetProducts;

public sealed record GetProductsQuery(
    int PageSize,
    ProductCursor? Cursor);