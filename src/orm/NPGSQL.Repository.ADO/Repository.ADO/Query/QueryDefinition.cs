using Repository.ADO.Interfaces;
using Repository.ADO.Models;

namespace Repository.ADO.Query;

/// <summary>
/// Representa a intenção de uma consulta antes da execução pelo ORM.
/// </summary>
public sealed class QueryDefinition<T>
    where T : class, new()
{
    private readonly IRepositoryQuery _executor;
    private readonly string _connectionConfigName;
    private string? _sql;
    private object? _filters;
    private readonly Dictionary<string, object?> _parameters = new(StringComparer.OrdinalIgnoreCase);

    internal QueryDefinition(IRepositoryQuery executor, string connectionConfigName)
    {
        _executor = executor;
        _connectionConfigName = connectionConfigName;
    }

    public QueryDefinition<T> Query(string sql)
    {
        _sql = sql;
        return this;
    }

    public QueryDefinition<T> Filters(object? filters)
    {
        _filters = filters;
        return this;
    }

    public QueryDefinition<T> Parameter(string name, object? value)
    {
        _parameters[QueryParameterNames.Normalize(name)] = value;
        return this;
    }

    public PaginatedData<T> Paginated(int limit, int offset) =>
        _executor.QueryPaginated<T>(
            _connectionConfigName,
            RequireSql(),
            _filters,
            limit,
            offset,
            _parameters);

    public PaginatedData<T> Paginated(object paginatedQuery) =>
        Paginated(
            GetPageSize(paginatedQuery),
            GetOffset(paginatedQuery));

    public T? Single() =>
        _executor.QuerySingle<T>(_connectionConfigName, RequireSql(), _filters, _parameters);

    public IReadOnlyList<T> List() =>
        _executor.QueryList<T>(_connectionConfigName, RequireSql(), _filters, _parameters);

    public TScalar? Scalar<TScalar>() =>
        _executor.QueryScalar<TScalar>(_connectionConfigName, RequireSql(), _filters, _parameters);

    private string RequireSql() =>
        string.IsNullOrWhiteSpace(_sql)
            ? throw new InvalidOperationException("SQL não definido. Use Query(...) antes de executar.")
            : _sql;

    private static int GetPageSize(object query)
    {
        var property = query.GetType().GetProperty("PageSize");
        return property?.GetValue(query) is int pageSize ? pageSize : 10;
    }

    private static int GetOffset(object query)
    {
        var offsetProperty = query.GetType().GetProperty("Offset");
        if (offsetProperty?.GetValue(query) is int offset)
            return offset;

        var pageProperty = query.GetType().GetProperty("Page");
        var pageSizeProperty = query.GetType().GetProperty("PageSize");
        var page = pageProperty?.GetValue(query) is int p ? p : 1;
        var pageSize = pageSizeProperty?.GetValue(query) is int ps ? ps : 10;
        return (page - 1) * pageSize;
    }
}
