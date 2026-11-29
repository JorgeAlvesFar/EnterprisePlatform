using EnterprisePlatform.Application.Abstractions;
using EnterprisePlatform.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Repository.ADO.DependencyInjection;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra ORM (somente nesta camada) e adaptadores de persistência.
    /// Connection string: apenas <see cref="EnvConnectionStringProvider.EnvironmentVariableName"/>.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IConnectionStringProvider, EnvConnectionStringProvider>();
        services.AddRepositoryAdo("Npgsql");

        services.AddScoped<IOrganizationReadStore, OrganizationReadStore>();

        return services;
    }
}
