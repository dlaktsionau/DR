using DR.Catalog.Domain.Entities;

namespace DR.Catalog.Application.Abstractions;

public interface IProductRepository
{
    Task AddAsync(
        Product product,
        CancellationToken cancellationToken);
}