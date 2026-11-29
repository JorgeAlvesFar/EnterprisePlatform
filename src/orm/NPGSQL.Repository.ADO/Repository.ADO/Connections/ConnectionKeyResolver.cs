using Repository.ADO.Interfaces;

namespace Repository.ADO.Connections
{
    internal sealed class ConnectionKeyResolver : IConnectionKeyResolver
    {
        private readonly IConnectionStringProvider _connectionStringProvider;

        public ConnectionKeyResolver(IConnectionStringProvider connectionStringProvider)
        {
            _connectionStringProvider = connectionStringProvider;
        }

        public string ResolveConnectionKey(string logicalName)
        {
            _ = _connectionStringProvider.GetConnectionString(logicalName);
            return logicalName;
        }
    }
}
