using System;
using System.Data;

namespace Repository.ADO.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IDbConnection GetConnection(string connectionConfigName, bool isIsolated = false);
        IDbTransaction? GetTransaction(string connectionConfigName);
        void BeginTransaction(string? connectionConfigName = null);
        void Commit(string? connectionConfigName = null);
        void Rollback(string? connectionConfigName = null);
    }
}
