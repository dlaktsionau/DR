using DR.Catalog.Application.Abstractions;

namespace DR.Catalog.Application.Products.GetProductById;

public sealed class GetProductByIdHandler(
    IProductQueries queries)
{
    public Task<ProductDetails?> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        return queries.GetByIdAsync(
            query.Id,
            cancellationToken);
    }
}