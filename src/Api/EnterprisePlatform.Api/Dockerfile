# API image. Build context = src/
#   docker build -f src/Api/EnterprisePlatform.Api/Dockerfile -t enterpriseplatform-api src
#
# Runtime: ENTERPRISEPLATFORM_CONNECTION_STRING (Npgsql, Pooling=true) — never bake secrets.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Domain/EnterprisePlatform.Domain/EnterprisePlatform.Domain.csproj Domain/EnterprisePlatform.Domain/
COPY Application/EnterprisePlatform.Application/EnterprisePlatform.Application.csproj Application/EnterprisePlatform.Application/
COPY Infrastructure/EnterprisePlatform.Infrastructure/EnterprisePlatform.Infrastructure.csproj Infrastructure/EnterprisePlatform.Infrastructure/
COPY SourceGenerator/EnterprisePlatform.DI.Generator/EnterprisePlatform.DI.Generator.csproj SourceGenerator/EnterprisePlatform.DI.Generator/
COPY Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj Api/EnterprisePlatform.Api/
COPY orm/NPGSQL.Repository.ADO/Repository.ADO/Repository.ADO.csproj orm/NPGSQL.Repository.ADO/Repository.ADO/
COPY orm/NPGSQL.Repository.ADO/Repository.ADO.Abstractions/Repository.ADO.Abstractions.csproj orm/NPGSQL.Repository.ADO/Repository.ADO.Abstractions/
RUN dotnet restore Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj
COPY . .
RUN dotnet publish Api/EnterprisePlatform.Api/EnterprisePlatform.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "EnterprisePlatform.Api.dll"]
