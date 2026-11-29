using Repository.ADO.Interfaces;
using Repository.ADO.Models;
using System.Data;

namespace Repository.ADO.Query;

public sealed class RepositoryQuery : IRepositoryQuery
{
    private readonly IGenericRepository _repository;
    private readonly IEntityMapper _entityMapper;

    public RepositoryQuery(IGenericRepository repository, IEntityMapper entityMapper)
    {
        _repository = repository;
        _entityMapper = entityMapper;
    }

    public QueryDefinition<T> Read<T>(string connectionConfigName)
        where T : class, new() =>
        new QueryDefinition<T>(this, connectionConfigName);

    public PaginatedData<T> QueryPaginated<T>(
        string connectionConfigName,
        string sqlBase,
        object? filters,
        int limit,
        int offset,
        IReadOnlyDictionary<string, object?>? additionalParameters = null)
        where T : class, new()
    {
        var parameters = QueryParameterBinder.Merge(filters, additionalParameters, includePagination: false);
        parameters["@Limit"] = limit;
        parameters["@Offset"] = offset;

        var sqlCount = "SELECT COUNT(1) FROM (" + sqlBase + ") AS countQuery";
        var sqlData = sqlBase + " LIMIT @Limit OFFSET @Offset";

        var result = new PaginatedData<T>();

        foreach (var countRecord in _repository.ExecuteQuery(connectionConfigName, sqlCount, parameters))
        {
            result.TotalCount = Convert.ToInt32(countRecord.GetValue(0));
            break;
        }

        foreach (var record in _repository.ExecuteQuery(connectionConfigName, sqlData, parameters))
            result.Items.Add(DataRecordMapper.MapSingle<T>(_entityMapper, record)!);

        return result;
    }

    public T? QuerySingle<T>(
        string connectionConfigName,
        string sql,
        object? filters = null,
        IReadOnlyDictionary<string, object?>? additionalParameters = null)
        where T : class, new()
    {
        var parameters = QueryParameterBinder.Merge(filters, additionalParameters);
        foreach (var record in _repository.ExecuteQuery(connectionConfigName, sql, parameters))
            return DataRecordMapper.MapSingle<T>(_entityMapper, record);
        return null;
    }

    public IReadOnlyList<T> QueryList<T>(
        string connectionConfigName,
        string sql,
        object? filters = null,
        IReadOnlyDictionary<string, object?>? additionalParameters = null)
        where T : class, new()
    {
        var parameters = QueryParameterBinder.Merge(filters, additionalParameters);
        return DataRecordMapper.MapList<T>(
            _entityMapper,
            _repository.ExecuteQuery(connectionConfigName, sql, parameters));
    }

    public T? QueryScalar<T>(
        string connectionConfigName,
        string sql,
        object? filters = null,
        IReadOnlyDictionary<string, object?>? additionalParameters = null)
    {
        var parameters = QueryParameterBinder.Merge(filters, additionalParameters);
        foreach (var record in _repository.ExecuteQuery(connectionConfigName, sql, parameters))
        {
            var raw = record.GetValue(0);
            return ScalarValueConverter.Convert<T>(raw);
        }

        return default;
    }

    public int ExecuteSave(string connectionConfigName, string sql, object? entityOrParameters) =>
        _repository.ExecuteSave(connectionConfigName, sql, entityOrParameters);
}
