using DR.Catalog.Application.Products;
using DR.Catalog.Application.Products.GetProducts;

namespace DR.Catalog.Application.Abstractions;

public interface IProductQueries
{
    Task<ProductDetails?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<List<ProductDetails>> GetPageAsync(
        int take,
        ProductCursor? cursor,
        CancellationToken cancellationToken);
}