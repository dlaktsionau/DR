FROM mcr.microsoft.com/dotnet/sdk:10.0.402 AS build

WORKDIR /src

COPY global.json ./
COPY src/ src/

RUN dotnet publish src/Services/Catalog/DR.Catalog.Migrations/DR.Catalog.Migrations.csproj \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "DR.Catalog.Migrations.dll"]