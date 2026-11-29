using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Repository.ADO.Connections;
using Repository.ADO.DataAccess;
using Repository.ADO.Interfaces;
using Repository.ADO.Query;
using Repository.ADO.Transactions;
using System.Data.Common;

namespace Repository.ADO.DependencyInjection
{
    public static class RepositoryAdoServiceCollectionExtensions
    {
        /// <summary>
        /// Registra pool, UoW e repositório. Exige <see cref="IConnectionStringProvider"/> já registrado
        /// e o nome do provider ADO informado pela composição da aplicação.
        /// </summary>
        public static IServiceCollection AddRepositoryAdo(this IServiceCollection services, string providerInvariantName)
        {
            ArgumentNullException.ThrowIfNull(services);
            if (string.IsNullOrWhiteSpace(providerInvariantName))
                throw new ArgumentException("ProviderInvariantName nao pode ser nulo ou vazio.", nameof(providerInvariantName));

            RegisterAdoProviderFactoryIfNeeded(providerInvariantName);

            services.AddSingleton<IConnectionKeyResolver, ConnectionKeyResolver>();
            services.AddSingleton<IDatabaseConnectionPool>(sp =>
                new DbProviderConnectionPool(
                    sp.GetRequiredService<IConnectionStringProvider>(),
                    providerInvariantName)
                );

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IGenericRepository, GenericRepository>();
            services.AddScoped<IRepositoryQuery, RepositoryQuery>();
            services.AddSingleton<IEntityMapper, EntityMapper>();
            return services;
        }

        public static IServiceCollection AddRepositoryAdo(this IServiceCollection services, string providerInvariantName, IReadOnlyDictionary<string, string> connectionStrings)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(connectionStrings);

            var connectionStringProvider = new ConnectionStringProvider(connectionStrings);
            return services.AddRepositoryAdo(providerInvariantName, connectionStringProvider);
        }

        public static IServiceCollection AddRepositoryAdo(this IServiceCollection services, string providerInvariantName, IConnectionStringProvider connectionStringProvider)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(connectionStringProvider);

            services.AddSingleton<IConnectionStringProvider>(_ => connectionStringProvider);
            return services.AddRepositoryAdo(providerInvariantName);
        }

        private static void RegisterAdoProviderFactoryIfNeeded(string providerInvariantName)
        {
            if (!string.Equals(providerInvariantName, "Npgsql", StringComparison.OrdinalIgnoreCase))
                return;

            try
            {
                DbProviderFactories.GetFactory("Npgsql");
            }
            catch
            {
                DbProviderFactories.RegisterFactory("Npgsql", NpgsqlFactory.Instance);
            }
        }
    }
}
