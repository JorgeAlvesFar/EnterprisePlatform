# EnterprisePlatform API — independent image (.NET 10, multi-stage).
# Same layout idea as frontend/Dockerfile: lives next to the app project.
#
# Build context MUST be the monorepo root (ProjectReferences need Domain/…/orm):
#   docker build -f src/Api/EnterprisePlatform.Api/Dockerfile -t enterpriseplatform-api .
#
# Platforms (Railway/Render/etc.): set Root Directory / context to the repo root,
# Dockerfile path to src/Api/EnterprisePlatform.Api/Dockerfile — not the Api folder alone.
#
# Runtime only (never bake into the image):
#   ENTERPRISEPLATFORM_CONNECTION_STRING  # Npgsql format, Pooling=true

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Project graph first (restore layer cache)
COPY EnterprisePlatform.slnx ./
COPY src/Domain/EnterprisePlatform.Domain/EnterprisePlatform.Domain.csproj src/Domain/EnterprisePlatform.Domain/
COPY src/Application/EnterprisePlatform.Application/EnterprisePlatform.Application.csproj src/Application/EnterprisePlatform.Application/
COPY src/Infrastructure/EnterprisePlatform.Infrastructure/EnterprisePlatform.Infrastructure.csproj src/Infrastructure/EnterprisePlatform.Infrastructure/
COPY src/SourceGenerator/EnterprisePlatform.SourceGenerator/EnterprisePlatform.SourceGenerator.csproj src/SourceGenerator/EnterprisePlatform.SourceGenerator/
COPY src/Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj src/Api/EnterprisePlatform.Api/
COPY src/orm/NPGSQL.Repository.ADO/Repository.ADO/Repository.ADO.csproj src/orm/NPGSQL.Repository.ADO/Repository.ADO/
COPY src/orm/NPGSQL.Repository.ADO/Repository.ADO.Abstractions/Repository.ADO.Abstractions.csproj src/orm/NPGSQL.Repository.ADO/Repository.ADO.Abstractions/

RUN dotnet restore src/Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj

COPY src/ ./src/

RUN dotnet publish src/Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj \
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
