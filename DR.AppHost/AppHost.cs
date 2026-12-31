var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var catalogDb = postgres.AddDatabase("catalogdb");

builder.AddDotnetProject(
    "catalog",
    "../src/Services/Catalog/DR.Catalog.Api/DR.Catalog.Api.csproj")
    .WithReference(catalogDb)
    .WaitFor(catalogDb)
    .WithHttpHealthCheck("/health");

builder.Build().Run();