using DR.Catalog.Application.Products;
using DR.Catalog.Application.Products.GetProducts;
using DR.Catalog.UnitTests.Fakes;
using Xunit;

namespace DR.Catalog.UnitTests.Application;

public sealed class GetProductsHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenMoreItemsExist_ReturnsNextCursor()
    {
        var queries = new FakeProductQueries
        {
            Products = CreateProducts(3)
        };

        var handler = new GetProductsHandler(queries);

        var result = await handler.HandleAsync(
            new GetProductsQuery(2, null),
            CancellationToken.None);

        Assert.Equal(3, queries.LastTake);
        Assert.Equal(queries.Products.Take(2), result.Items);

        var lastItem = result.Items[^1];

        Assert.Equal(
            new ProductCursor(lastItem.CreatedAtUtc, lastItem.Id),
            result.NextCursor);
    }

    [Fact]
    public async Task HandleAsync_WhenLastPage_ReturnsNullCursor()
    {
        var queries = new FakeProductQueries
        {
            Products = CreateProducts(1)
        };

        var handler = new GetProductsHandler(queries);

        var cursor = new ProductCursor(
            DateTimeOffset.UtcNow.AddDays(-1),
            Guid.NewGuid());

        var result = await handler.HandleAsync(
            new GetProductsQuery(20, cursor),
            CancellationToken.None);

        Assert.Single(result.Items);
        Assert.Null(result.NextCursor);
        Assert.Equal(cursor, queries.LastCursor);
    }

    [Fact]
    public async Task HandleAsync_WhenNoProducts_ReturnsEmptyPage()
    {
        var handler = new GetProductsHandler(
            new FakeProductQueries());

        var result = await handler.HandleAsync(
            new GetProductsQuery(20, null),
            CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Null(result.NextCursor);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public async Task HandleAsync_WithInvalidPageSize_Throws(
        int pageSize)
    {
        var queries = new FakeProductQueries();
        var handler = new GetProductsHandler(queries);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => handler.HandleAsync(
                new GetProductsQuery(pageSize, null),
                CancellationToken.None));

        Assert.Null(queries.LastTake);
    }

    private static List<ProductDetails> CreateProducts(int count)
    {
        return Enumerable.Range(1, count)
            .Select(i => new ProductDetails(
                Guid.CreateVersion7(),
                $"Product {i}",
                null,
                DateTimeOffset.UtcNow.AddSeconds(i)))
            .ToList();
    }
}