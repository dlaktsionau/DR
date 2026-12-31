using DR.Catalog.Application.Abstractions;
using DR.Catalog.Domain.Entities;

namespace DR.Catalog.Application.Products.CreateProduct;

public sealed class CreateProductHandler(
    IProductRepository repository)
{
    public async Task<Guid> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = new Product(
            command.Name,
            command.Description);

        await repository.AddAsync(product, cancellationToken);

        return product.Id;
    }
}