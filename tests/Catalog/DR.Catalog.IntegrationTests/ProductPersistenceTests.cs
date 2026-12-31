using DR.Catalog.Application.Products.CreateProduct;
using DR.Catalog.Application.Products.GetProductById;
using DR.Catalog.Application.Products.GetProducts;
using DR.Catalog.Infrastructure.Persistence;
using DR.Catalog.Infrastructure.Persistence.Queries;
using DR.Catalog.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace DR.Catalog.IntegrationTests;

public sealed class ProductPersistenceTests
{
    [Fact]
    public async Task Products_CanBeCreatedReadAndPaginated()
    {
        await using var postgres =
            new PostgreSqlBuilder("postgres:18.6")
                .Build();

        await postgres.StartAsync();

        var options =
            new DbContextOptionsBuilder<CatalogDbContext>()
                .UseNpgsql(postgres.GetConnectionString())
                .Options;

        var ids = new List<Guid>();

        // Arrange: apply migrations and create products.
        await using (var context = new CatalogDbContext(options))
        {
            await context.Database.MigrateAsync();

            Assert.Empty(
                await context.Database.GetPendingMigrationsAsync());

            var repository = new ProductRepository(context);
            var handler = new CreateProductHandler(repository);

            for (var i = 1; i <= 3; i++)
            {
                var id = await handler.HandleAsync(
                    new CreateProductCommand($"Product {i}", null),
                    CancellationToken.None);

                ids.Add(id);
            }
        }

        // Act: read products using a separate DbContext.
        await using var readContext =
            new CatalogDbContext(options);

        var queries = new ProductQueries(readContext);

        var getHandler = new GetProductByIdHandler(queries);

        var product = await getHandler.HandleAsync(
            new GetProductByIdQuery(ids[0]),
            CancellationToken.None);

        Assert.NotNull(product);
        Assert.Equal("Product 1", product.Name);

        // Verify pagination.
        var pageHandler = new GetProductsHandler(queries);

        var firstPage = await pageHandler.HandleAsync(
            new GetProductsQuery(2, null),
            CancellationToken.None);

        Assert.Equal(2, firstPage.Items.Count);
        Assert.NotNull(firstPage.NextCursor);

        var secondPage = await pageHandler.HandleAsync(
            new GetProductsQuery(2, firstPage.NextCursor),
            CancellationToken.None);

        Assert.Single(secondPage.Items);
        Assert.Null(secondPage.NextCursor);

        // Verify that no products are skipped or duplicated.
        var returnedIds = firstPage.Items
            .Concat(secondPage.Items)
            .Select(x => x.Id)
            .ToList();

        Assert.Equal(3, returnedIds.Distinct().Count());
        Assert.True(ids.ToHashSet().SetEquals(returnedIds));
    }
}