using Repository.ADO.Interfaces;
using System.Data;

namespace Repository.ADO.Transactions
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly IConnectionKeyResolver _keyResolver;
        private readonly IDatabaseConnectionPool _connectionPool;

        private readonly Dictionary<string, IDbConnection> _connections = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, IDbTransaction> _transactions = new(StringComparer.OrdinalIgnoreCase);

        private bool _globalTransactionActive = false;

        public UnitOfWork(IConnectionKeyResolver keyResolver, IDatabaseConnectionPool connectionPool)
        {
            _keyResolver = keyResolver;
            _connectionPool = connectionPool;
        }

        public IDbConnection GetConnection(string connectionConfigName, bool isIsolated = false)
        {
            var dbKey = _keyResolver.ResolveConnectionKey(connectionConfigName);

            // Conexão isolada (nova do pool, não cacheada, quem chama deve fechar)
            if (isIsolated)
            {
                return _connectionPool.GetConnection(dbKey);
            }

            // Conexão compartilhada
            if (_connections.TryGetValue(dbKey, out var connection))
                return connection;

            var newConn = _connectionPool.GetConnection(dbKey);
            _connections[dbKey] = newConn;

            if (_globalTransactionActive)
                _transactions[dbKey] = newConn.BeginTransaction();

            return newConn;
        }

        public IDbTransaction? GetTransaction(string connectionConfigName)
        {
            var dbKey = _keyResolver.ResolveConnectionKey(connectionConfigName);
            return _transactions.TryGetValue(dbKey, out var transaction) ? transaction : null;
        }

        public void BeginTransaction(string? connectionConfigName = null)
        {
            if (connectionConfigName == null)
            {
                _globalTransactionActive = true;
                foreach (var conn in _connections)
                {
                    if (!_transactions.ContainsKey(conn.Key))
                        _transactions[conn.Key] = conn.Value.BeginTransaction();
                }
            }
            else
            {
                var dbKey = _keyResolver.ResolveConnectionKey(connectionConfigName);
                if (!_connections.ContainsKey(dbKey))
                {
                    var newConn = _connectionPool.GetConnection(dbKey);
                    _connections[dbKey] = newConn;
                }
                
                if (!_transactions.ContainsKey(dbKey))
                    _transactions[dbKey] = _connections[dbKey].BeginTransaction();
            }
        }

        public void Commit(string? connectionConfigName = null)
        {
            if (connectionConfigName == null)
            {
                foreach (var transaction in _transactions.Values)
                {
                    transaction.Commit();
                    transaction.Dispose();
                }
                _transactions.Clear();
                _globalTransactionActive = false;
            }
            else
            {
                var dbKey = _keyResolver.ResolveConnectionKey(connectionConfigName);
                if (_transactions.TryGetValue(dbKey, out var transaction))
                {
                    transaction.Commit();
                    transaction.Dispose();
                    _transactions.Remove(dbKey);
                }
            }
        }

        public void Rollback(string? connectionConfigName = null)
        {
            if (connectionConfigName == null)
            {
                foreach (var transaction in _transactions.Values)
                {
                    transaction.Rollback();
                    transaction.Dispose();
                }
                _transactions.Clear();
                _globalTransactionActive = false;
            }
            else
            {
                var dbKey = _keyResolver.ResolveConnectionKey(connectionConfigName);
                if (_transactions.TryGetValue(dbKey, out var transaction))
                {
                    transaction.Rollback();
                    transaction.Dispose();
                    _transactions.Remove(dbKey);
                }
            }
        }

        public void Dispose()
        {
            try { Rollback(); } catch { }

            foreach (var transaction in _transactions.Values) transaction.Dispose();
            foreach (var connection in _connections.Values) _connectionPool.ReleaseConnection(connection);

            _transactions.Clear();
            _connections.Clear();
        }
    }
}
