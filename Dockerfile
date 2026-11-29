# EnterprisePlatform API — independent image (.NET 10, multi-stage).
#
# Self-consistent: Dockerfile lives at the monorepo root so the default
# build context (same directory as this file) contains EnterprisePlatform.slnx
# and src/. Platforms that set context = Dockerfile directory will work.
#
#   docker build -t enterpriseplatform-api .
#   docker run --rm -p 8080:8080 -e ENTERPRISEPLATFORM_CONNECTION_STRING enterpriseplatform-api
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
