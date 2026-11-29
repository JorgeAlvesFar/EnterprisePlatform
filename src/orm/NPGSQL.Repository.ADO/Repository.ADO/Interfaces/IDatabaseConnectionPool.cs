using System.Data;

namespace Repository.ADO.Interfaces
{
    public interface IDatabaseConnectionPool
    {
        IDbConnection GetConnection(string databaseKey);
        void ReleaseConnection(IDbConnection connection);
    }
}


