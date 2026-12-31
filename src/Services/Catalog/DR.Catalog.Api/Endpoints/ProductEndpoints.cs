using DR.Catalog.Application.Products.CreateProduct;
using DR.Catalog.Application.Products.GetProductById;
using DR.Catalog.Application.Products.GetProducts;

namespace DR.Catalog.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapPost("/", async (
            CreateProductCommand command,
            CreateProductHandler handler,
            CancellationToken cancellationToken) =>
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(command.Name))
                errors["name"] = ["Product name is required."];
            else if (command.Name.Trim().Length > 200)
                errors["name"] = ["Product name is too long."];

            if (command.Description?.Length > 4000)
                errors["description"] = ["Description is too long."];

            if (errors.Count > 0)
                return Results.ValidationProblem(errors);

            var id = await handler.HandleAsync(
                command,
                cancellationToken);
            
            return Results.CreatedAtRoute(
                routeName: "GetProductById",
                routeValues: new { id },
                value: new { id });
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            GetProductByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            var product = await handler.HandleAsync(
                new GetProductByIdQuery(id),
                cancellationToken);

            return product is null
                ? Results.NotFound()
                : Results.Ok(product);
        })
        .WithName("GetProductById");

        group.MapGet("/", async (
            int? pageSize,
            DateTimeOffset? afterCreatedAtUtc,
            Guid? afterId,
            GetProductsHandler handler,
            CancellationToken cancellationToken) =>
        {
            var size = pageSize ?? 20;

            if (size is < 1 or > 100)
                return Results.BadRequest(
                    "Page size must be between 1 and 100.");

            if (afterCreatedAtUtc.HasValue != afterId.HasValue)
                return Results.BadRequest(
                    "Both cursor parameters are required.");

            var cursor = afterCreatedAtUtc.HasValue
                ? new ProductCursor(
                    afterCreatedAtUtc.Value.ToUniversalTime(),
                    afterId!.Value)
                : null;

            var result = await handler.HandleAsync(
                new GetProductsQuery(size, cursor),
                cancellationToken);

            return Results.Ok(result);
        });
    }
}