using DR.Catalog.Application.Abstractions;
using DR.Catalog.Domain.Entities;

namespace DR.Catalog.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(
    CatalogDbContext context) : IProductRepository
{
    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        context.Products.Add(product);

        await context.SaveChangesAsync(cancellationToken);
    }
}