# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0.402 AS build

WORKDIR /src

COPY global.json ./

COPY src/BuildingBlocks/DR.ServiceDefaults/*.csproj src/BuildingBlocks/DR.ServiceDefaults/
COPY src/Services/Catalog/DR.Catalog.Domain/*.csproj src/Services/Catalog/DR.Catalog.Domain/
COPY src/Services/Catalog/DR.Catalog.Application/*.csproj src/Services/Catalog/DR.Catalog.Application/
COPY src/Services/Catalog/DR.Catalog.Infrastructure/*.csproj src/Services/Catalog/DR.Catalog.Infrastructure/
COPY src/Services/Catalog/DR.Catalog.Api/*.csproj src/Services/Catalog/DR.Catalog.Api/

RUN dotnet restore src/Services/Catalog/DR.Catalog.Api/DR.Catalog.Api.csproj

COPY src/ src/

RUN dotnet publish src/Services/Catalog/DR.Catalog.Api/DR.Catalog.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "DR.Catalog.Api.dll"]