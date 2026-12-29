using DR.Catalog.Application.Products.CreateProduct;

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

            return Results.Json(
                new { id },
                statusCode: StatusCodes.Status201Created);
        });
    }
}