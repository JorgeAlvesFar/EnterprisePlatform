using Repository.ADO.Interfaces;
using Repository.ADO.Metadata;
using System.Collections.Generic;
using System.Data;
using Npgsql;

namespace Repository.ADO.DataAccess
{
    public class GenericRepository : IGenericRepository
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEntityMapper _entityMapper;

        public GenericRepository(IUnitOfWork unitOfWork, IEntityMapper entityMapper)
        {
            _unitOfWork = unitOfWork;
            _entityMapper = entityMapper;
        }

        public IEnumerable<IDataRecord> ExecuteQuery(string connectionConfigName, string sql, IReadOnlyDictionary<string, object?>? parameters = null, bool isIsolated = false)
        {
            IDbConnection? isoConnection = null;
            try
            {
                IDbConnection connection;
                IDbTransaction? transaction = null;

                if (isIsolated)
                {
                    isoConnection = _unitOfWork.GetConnection(connectionConfigName, isIsolated: true);
                    connection = isoConnection;
                }
                else
                {
                    connection = _unitOfWork.GetConnection(connectionConfigName, isIsolated: false);
                    transaction = _unitOfWork.GetTransaction(connectionConfigName);
                }

                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                if (transaction != null)
                    cmd.Transaction = transaction;

                if (parameters != null) AddParameters(cmd, parameters);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    yield return reader;
                }
            }
            finally
            {
                isoConnection?.Dispose();
            }
        }

        public int ExecuteSave(string connectionConfigName, string sql, object? param = null)
        {
            var connection = _unitOfWork.GetConnection(connectionConfigName, isIsolated: false);
            var transaction = _unitOfWork.GetTransaction(connectionConfigName);

            using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            if (transaction != null) cmd.Transaction = transaction;
                
            if (param != null)
            {
                var dict = param as IEnumerable<KeyValuePair<string, object?>>;

                if (dict == null || !dict.Any())
                {
                    dict = _entityMapper.BuildParameters(param);
                }

                AddParameters(cmd, dict);
            }

            var idProp = param != null && param is not IEnumerable<KeyValuePair<string, object?>>
                ? param.GetType().GetProperty("Id", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase)
                : null;
            var val = idProp?.GetValue(param);
            var isInsert = idProp != null && (val == null || (long.TryParse(val.ToString(), out var id) && id <= 0));

            var isScalarQuery = isInsert || sql.TrimStart().StartsWith("SELECT", System.StringComparison.OrdinalIgnoreCase);

            var result = isScalarQuery 
                ? System.Convert.ToInt32(cmd.ExecuteScalar() is { } s && s != System.DBNull.Value ? s : 0) 
                : cmd.ExecuteNonQuery();

            if (result > 0 && isInsert && idProp?.CanWrite == true)
            {
                var propType = System.Nullable.GetUnderlyingType(idProp.PropertyType) ?? idProp.PropertyType;
                idProp.SetValue(param, propType == typeof(int) ? result : (long)result);
            }

            return result;
        }

        private static void AddParameters(IDbCommand cmd, IEnumerable<KeyValuePair<string, object?>> parameters)
        {
            foreach (var kvp in parameters)
            {
                var parameter = cmd.CreateParameter();
                parameter.ParameterName = kvp.Key.StartsWith("@") ? kvp.Key : "@" + kvp.Key;

                if (kvp.Value is DbParameterInfo paramVal)
                {
                    parameter.Value = paramVal.Value ?? System.DBNull.Value;
                    if (paramVal.DataType.HasValue && parameter is NpgsqlParameter npgsqlParam)
                    {
                        npgsqlParam.NpgsqlDbType = paramVal.DataType.Value;
                    }
                }
                else
                {
                    parameter.Value = kvp.Value ?? System.DBNull.Value;
                }

                cmd.Parameters.Add(parameter);
            }
        }
    }
}