using DR.Catalog.Application.Abstractions;
using DR.Catalog.Application.Products;
using DR.Catalog.Application.Products.GetProducts;

namespace DR.Catalog.UnitTests.Fakes;

internal sealed class FakeProductQueries : IProductQueries
{
    public ProductDetails? Product { get; set; }

    public List<ProductDetails> Products { get; set; } = [];

    public Guid? LastId { get; private set; }

    public int? LastTake { get; private set; }

    public ProductCursor? LastCursor { get; private set; }

    public Task<ProductDetails?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        LastId = id;

        return Task.FromResult(Product);
    }

    public Task<List<ProductDetails>> GetPageAsync(
        int take,
        ProductCursor? cursor,
        CancellationToken cancellationToken)
    {
        LastTake = take;
        LastCursor = cursor;

        return Task.FromResult(
            Products.Take(take).ToList());
    }
}