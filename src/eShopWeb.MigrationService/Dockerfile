# Run from the repo root:
# docker build -f src/eShopWeb.MigrationService/Dockerfile -t eshopmigrations .
# Connection strings are supplied as environment variables:
#   ConnectionStrings__CatalogConnection, ConnectionStrings__IdentityConnection
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /app
COPY . .
WORKDIR /app/src/eShopWeb.MigrationService
RUN dotnet restore
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/src/eShopWeb.MigrationService/out ./
ENTRYPOINT ["dotnet", "eShopWeb.MigrationService.dll"]
