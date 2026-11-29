using EnterprisePlatform.Application.Abstractions.AccessControl;
using EnterprisePlatform.Application.Abstractions.Audit;
using EnterprisePlatform.Application.Abstractions.Cryptography;
using EnterprisePlatform.Application.Abstractions.Identity;
using EnterprisePlatform.Application.Abstractions.Media;
using EnterprisePlatform.Application.Abstractions.Messaging;
using EnterprisePlatform.Application.Abstractions.Organization;
using EnterprisePlatform.Application.Abstractions.Realtime;
using EnterprisePlatform.Infrastructure.Persistence;
using EnterprisePlatform.Infrastructure.Persistence.AccessControl;
using EnterprisePlatform.Infrastructure.Persistence.Audit;
using EnterprisePlatform.Infrastructure.Persistence.Cryptography;
using EnterprisePlatform.Infrastructure.Persistence.Identity;
using EnterprisePlatform.Infrastructure.Persistence.Media;
using EnterprisePlatform.Infrastructure.Persistence.Messaging;
using EnterprisePlatform.Infrastructure.Persistence.Organization;
using EnterprisePlatform.Infrastructure.Persistence.Realtime;
using Microsoft.Extensions.DependencyInjection;
using Repository.ADO.DependencyInjection;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra ORM (somente nesta camada) e adaptadores de persistência dos módulos.
    /// Connection string: apenas <see cref="EnvConnectionStringProvider.EnvironmentVariableName"/>.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IConnectionStringProvider, EnvConnectionStringProvider>();
        services.AddRepositoryAdo("Npgsql");

        services.AddScoped<IUserReadStore, UserReadStore>();
        services.AddScoped<IOrganizationReadStore, OrganizationReadStore>();
        services.AddScoped<IDepartmentReadStore, DepartmentReadStore>();
        services.AddScoped<ITeamReadStore, TeamReadStore>();
        services.AddScoped<IRoleReadStore, RoleReadStore>();
        services.AddScoped<IAccessPolicyReadStore, AccessPolicyReadStore>();
        services.AddScoped<IConversationReadStore, ConversationReadStore>();
        services.AddScoped<IMessageReadStore, MessageReadStore>();
        services.AddScoped<IPresenceReadStore, PresenceReadStore>();
        services.AddScoped<IMediaAssetReadStore, MediaAssetReadStore>();
        services.AddScoped<IKeyMaterialReadStore, KeyMaterialReadStore>();
        services.AddScoped<IAuditEventReadStore, AuditEventReadStore>();

        return services;
    }
}
