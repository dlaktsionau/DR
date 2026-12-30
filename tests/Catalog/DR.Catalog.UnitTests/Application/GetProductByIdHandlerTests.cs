using DR.Catalog.Application.Products;
using DR.Catalog.Application.Products.GetProductById;
using DR.Catalog.UnitTests.Fakes;
using Xunit;

namespace DR.Catalog.UnitTests.Application;

public sealed class GetProductByIdHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenProductExists_ReturnsProduct()
    {
        var product = new ProductDetails(
            Guid.CreateVersion7(),
            "LEGO",
            null,
            DateTimeOffset.UtcNow);

        var queries = new FakeProductQueries
        {
            Product = product
        };

        var handler = new GetProductByIdHandler(queries);

        var result = await handler.HandleAsync(
            new GetProductByIdQuery(product.Id),
            CancellationToken.None);

        Assert.Equal(product, result);
        Assert.Equal(product.Id, queries.LastId);
    }

    [Fact]
    public async Task HandleAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        var queries = new FakeProductQueries();
        var handler = new GetProductByIdHandler(queries);

        var result = await handler.HandleAsync(
            new GetProductByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.Null(result);
    }
}