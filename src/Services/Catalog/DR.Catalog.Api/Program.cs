using DR.Catalog.Application.Abstractions;
using DR.Catalog.Application.Products.CreateProduct;
using DR.Catalog.Infrastructure.Persistence;
using DR.Catalog.Infrastructure.Persistence.Repositories;
using DR.Catalog.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<CatalogDbContext>("catalogdb");
builder.Services.AddOpenApi();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<CreateProductHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    Service = "DR.Catalog",
    Status = "Running"
}));

app.MapProductEndpoints();

app.Run();