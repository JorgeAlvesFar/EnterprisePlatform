# EnterprisePlatform API — independent image (.NET 10, multi-stage).
# Lives next to the Api project (same idea as frontend/Dockerfile).
#
# Build context = src/ (so Domain/Application/Infrastructure/orm are reachable):
#   docker build -f src/Api/EnterprisePlatform.Api/Dockerfile -t enterpriseplatform-api src
#
# Platforms: Root Directory / context = src
#            Dockerfile path = Api/EnterprisePlatform.Api/Dockerfile
#
# Runtime only (never bake into the image):
#   ENTERPRISEPLATFORM_CONNECTION_STRING  # Npgsql format, Pooling=true

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Project graph first (restore layer cache) — paths relative to context = src/
COPY Domain/EnterprisePlatform.Domain/EnterprisePlatform.Domain.csproj Domain/EnterprisePlatform.Domain/
COPY Application/EnterprisePlatform.Application/EnterprisePlatform.Application.csproj Application/EnterprisePlatform.Application/
COPY Infrastructure/EnterprisePlatform.Infrastructure/EnterprisePlatform.Infrastructure.csproj Infrastructure/EnterprisePlatform.Infrastructure/
COPY SourceGenerator/EnterprisePlatform.SourceGenerator/EnterprisePlatform.SourceGenerator.csproj SourceGenerator/EnterprisePlatform.SourceGenerator/
COPY Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj Api/EnterprisePlatform.Api/
COPY orm/NPGSQL.Repository.ADO/Repository.ADO/Repository.ADO.csproj orm/NPGSQL.Repository.ADO/Repository.ADO/
COPY orm/NPGSQL.Repository.ADO/Repository.ADO.Abstractions/Repository.ADO.Abstractions.csproj orm/NPGSQL.Repository.ADO/Repository.ADO.Abstractions/

RUN dotnet restore Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj

COPY . .

RUN dotnet publish Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Container HTTP on 8080; TLS at the edge / reverse proxy.
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production

# Do not set ENTERPRISEPLATFORM_CONNECTION_STRING here — inject at runtime only.

EXPOSE 8080

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "EnterprisePlatform.Api.dll"]
