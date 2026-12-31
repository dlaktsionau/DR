using DR.Catalog.Application.Abstractions;
using DR.Catalog.Application.Products.CreateProduct;
using DR.Catalog.Domain.Entities;
using Xunit;

namespace DR.Catalog.UnitTests.Application;

public sealed class CreateProductHandlerTests
{
    [Fact]
    public async Task HandleAsync_SavesProductAndReturnsId()
    {
        var repository = new FakeProductRepository();
        var handler = new CreateProductHandler(repository);

        var command = new CreateProductCommand(
            "LEGO City",
            "Building toy");

        var id = await handler.HandleAsync(
            command,
            CancellationToken.None);

        var product = Assert.IsType<Product>(
            repository.SavedProduct);

        Assert.Equal(id, product.Id);
        Assert.Equal(command.Name, product.Name);
        Assert.Equal(command.Description, product.Description);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidName_DoesNotSave()
    {
        var repository = new FakeProductRepository();
        var handler = new CreateProductHandler(repository);

        var command = new CreateProductCommand("", null);

        await Assert.ThrowsAnyAsync<ArgumentException>(
            () => handler.HandleAsync(
                command,
                CancellationToken.None));

        Assert.Null(repository.SavedProduct);
    }

    private sealed class FakeProductRepository
        : IProductRepository
    {
        public Product? SavedProduct { get; private set; }

        public Task AddAsync(
            Product product,
            CancellationToken cancellationToken)
        {
            SavedProduct = product;

            return Task.CompletedTask;
        }
    }
}