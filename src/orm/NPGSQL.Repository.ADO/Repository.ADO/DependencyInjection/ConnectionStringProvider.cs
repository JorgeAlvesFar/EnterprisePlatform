using Repository.ADO.Interfaces;

namespace Repository.ADO.DependencyInjection
{
    internal sealed class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly IReadOnlyDictionary<string, string> _connectionStrings;

        public ConnectionStringProvider(IReadOnlyDictionary<string, string> connectionStrings)
        {
            ArgumentNullException.ThrowIfNull(connectionStrings);
            _connectionStrings = connectionStrings;
        }

        public string GetConnectionString(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Connection key nao pode ser nula ou vazia.", nameof(key));

            if (_connectionStrings.TryGetValue(key, out var connectionString)
                && !string.IsNullOrWhiteSpace(connectionString))
            {
                return connectionString;
            }

            throw new InvalidOperationException($"Connection string nao configurada para '{key}'.");
        }
    }
}
