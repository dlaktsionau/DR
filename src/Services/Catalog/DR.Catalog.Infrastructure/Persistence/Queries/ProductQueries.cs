using DR.Catalog.Application.Abstractions;
using DR.Catalog.Application.Products;
using DR.Catalog.Application.Products.GetProducts;
using Microsoft.EntityFrameworkCore;

namespace DR.Catalog.Infrastructure.Persistence.Queries;

public sealed class ProductQueries(
    CatalogDbContext context) : IProductQueries
{
    public Task<ProductDetails?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return context.Products
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ProductDetails(
                x.Id,
                x.Name,
                x.Description,
                x.CreatedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<List<ProductDetails>> GetPageAsync(
        int take,
        ProductCursor? cursor,
        CancellationToken cancellationToken)
    {
        var query = context.Products.AsNoTracking();

        if (cursor is not null)
        {
            var date = cursor.CreatedAtUtc;
            var id = cursor.Id;

            query = query.Where(x =>
                EF.Functions.GreaterThan(
                    ValueTuple.Create(x.CreatedAtUtc, x.Id),
                    ValueTuple.Create(date, id)));
        }

        return query
            .OrderBy(x => x.CreatedAtUtc)
            .ThenBy(x => x.Id)
            .Take(take)
            .Select(x => new ProductDetails(
                x.Id,
                x.Name,
                x.Description,
                x.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}