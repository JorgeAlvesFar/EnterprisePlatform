using Repository.ADO.Interfaces;
using System.Data;
using System.Data.Common;

namespace Repository.ADO.Connections
{
    internal sealed class DbProviderConnectionPool : IDatabaseConnectionPool
    {
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly string _providerInvariantName;

        public DbProviderConnectionPool(IConnectionStringProvider connectionStringProvider, string providerInvariantName)
        {
            _connectionStringProvider = connectionStringProvider;
            _providerInvariantName = providerInvariantName;
        }

        public IDbConnection GetConnection(string databaseKey)
        {
            var connectionString = _connectionStringProvider.GetConnectionString(databaseKey);

            var factory = DbProviderFactories.GetFactory(_providerInvariantName);
            var connection = factory.CreateConnection()
                ?? throw new Exception($"Não foi possível criar conexão para provider '{_providerInvariantName}'.");

            connection.ConnectionString = connectionString;
            connection.Open();
            return connection;
        }

        public void ReleaseConnection(IDbConnection connection)
        {
            if (connection.State != ConnectionState.Closed)
                connection.Close();
            connection.Dispose();
        }
    }
}
