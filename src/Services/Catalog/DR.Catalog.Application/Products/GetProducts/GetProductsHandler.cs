using DR.Catalog.Application.Abstractions;

namespace DR.Catalog.Application.Products.GetProducts;

public sealed class GetProductsHandler(
    IProductQueries queries)
{
    public async Task<ProductPage> HandleAsync(
        GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        if (query.PageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(
                nameof(query.PageSize));

        var items = await queries.GetPageAsync(
            query.PageSize + 1,
            query.Cursor,
            cancellationToken);

        var hasMore = items.Count > query.PageSize;

        if (hasMore)
            items.RemoveAt(items.Count - 1);

        var nextCursor = hasMore
            ? new ProductCursor(
                items[^1].CreatedAtUtc,
                items[^1].Id)
            : null;

        return new ProductPage(items, nextCursor);
    }
}