using DR.Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var connectionString =
    Environment.GetEnvironmentVariable(
        "ConnectionStrings__catalogdb");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Catalog database connection string is missing.");
}

var options = new DbContextOptionsBuilder<CatalogDbContext>()
    .UseNpgsql(connectionString)
    .Options;

await using var context = new CatalogDbContext(options);

Console.WriteLine("Applying catalog database migrations...");

await context.Database.MigrateAsync();

Console.WriteLine("Database migrations completed successfully.");