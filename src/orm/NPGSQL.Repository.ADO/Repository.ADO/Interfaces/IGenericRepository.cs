using System.Collections.Generic;
using System.Data;

namespace Repository.ADO.Interfaces
{
    public interface IGenericRepository
    {
        IEnumerable<IDataRecord> ExecuteQuery(string connectionConfigName, string sql, IReadOnlyDictionary<string, object?>? parameters = null, bool isIsolated = false);
        int ExecuteSave(string connectionConfigName, string sql, object? param = null);
    }
}
