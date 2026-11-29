using Repository.ADO.Models;
using Repository.ADO.Query;

namespace Repository.ADO.Interfaces;

/// <summary>
/// Fachada de execução sobre o núcleo ADO: materialização, paginação e parâmetros a partir de modelos de consulta.
/// </summary>
public interface IRepositoryQuery
{
    PaginatedData<T> QueryPaginated<T>(
        string connectionConfigName,
        string sqlBase,
        object? filters,
        int limit,
        int offset,
        IReadOnlyDictionary<string, object?>? additionalParameters = null)
        where T : class, new();

    T? QuerySingle<T>(
        string connectionConfigName,
        string sql,
        object? filters = null,
        IReadOnlyDictionary<string, object?>? additionalParameters = null)
        where T : class, new();

    IReadOnlyList<T> QueryList<T>(
        string connectionConfigName,
        string sql,
        object? filters = null,
        IReadOnlyDictionary<string, object?>? additionalParameters = null)
        where T : class, new();

    T? QueryScalar<T>(
        string connectionConfigName,
        string sql,
        object? filters = null,
        IReadOnlyDictionary<string, object?>? additionalParameters = null);

    int ExecuteSave(
        string connectionConfigName,
        string sql,
        object? entityOrParameters);

    QueryDefinition<T> Read<T>(string connectionConfigName)
        where T : class, new();
}
