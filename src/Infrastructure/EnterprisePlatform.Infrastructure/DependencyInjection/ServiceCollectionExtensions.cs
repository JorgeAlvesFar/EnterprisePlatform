using EnterprisePlatform.Infrastructure.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repository.ADO.DependencyInjection;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra provider de connection string (env) + ORM.
    /// Repositories/Services/Validators entram via source generator.
    /// </summary>
    public static IServiceCollection AddEnterprisePlatformRepositoryAdo(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<IConnectionStringProvider, EnvConnectionStringProvider>();
        services.AddRepositoryAdo("Npgsql");
        return services;
    }

    /// <summary>
    /// Somente Development sem env: permite subir API/Swagger. Não usar em Production.
    /// </summary>
    public static IServiceCollection AddEnterprisePlatformRepositoryAdoDevelopmentStub(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<IConnectionStringProvider, DevelopmentStubConnectionStringProvider>();
        services.AddRepositoryAdo("Npgsql");
        return services;
    }
}
