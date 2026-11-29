using NpgsqlTypes;
using Repository.ADO.Metadata;
using System.Reflection;

namespace Repository.ADO.Query;

internal static class QueryParameterBinder
{
    private static readonly HashSet<string> PaginationPropertyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        nameof(PaginationProperties.Page),
        nameof(PaginationProperties.PageSize),
        nameof(PaginationProperties.Offset),
    };

    public static Dictionary<string, object?> Bind(object? source, bool includePagination = false)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        if (source is null) return parameters;

        foreach (var property in source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!property.CanRead) continue;

            if (PaginationPropertyNames.Contains(property.Name))
            {
                if (includePagination)
                    AddPaginationParameter(parameters, property, source);
                continue;
            }

            var value = property.GetValue(source);
            var parameterName = "@" + property.Name;
            parameters[parameterName] = ToFilterParameter(property, value);
        }

        return parameters;
    }

    public static Dictionary<string, object?> Merge(
        object? filters,
        IReadOnlyDictionary<string, object?>? additional,
        bool includePagination = false)
    {
        var parameters = Bind(filters, includePagination);
        if (additional is null)
            return parameters;

        foreach (var (key, value) in additional)
        {
            var name = key.StartsWith('@') ? key : "@" + key;
            parameters[name] = value;
        }

        return parameters;
    }

    private static void AddPaginationParameter(Dictionary<string, object?> parameters, PropertyInfo property, object source)
    {
        var value = property.GetValue(source);
        if (value is null)
            return;

        if (string.Equals(property.Name, nameof(PaginationProperties.PageSize), StringComparison.OrdinalIgnoreCase))
            parameters["@Limit"] = Convert.ToInt32(value);

        if (string.Equals(property.Name, nameof(PaginationProperties.Offset), StringComparison.OrdinalIgnoreCase))
            parameters["@Offset"] = Convert.ToInt32(value);
    }

    private static object? ToFilterParameter(PropertyInfo property, object? value)
    {
        if (value is null)
            return null;

        var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

        if (propertyType == typeof(bool))
            return new DbParameterInfo { Value = value, DataType = NpgsqlDbType.Boolean };

        if (propertyType == typeof(long) || propertyType == typeof(int))
            return new DbParameterInfo { Value = value, DataType = NpgsqlDbType.Bigint };

        if (propertyType == typeof(string))
        {
            var text = value.ToString();
            if (string.IsNullOrWhiteSpace(text))
                return null;

            var useLike = property.Name.Contains("Search", StringComparison.OrdinalIgnoreCase);
            return new DbParameterInfo
            {
                Value = useLike ? $"%{text.Trim()}%" : text.Trim(),
                DataType = NpgsqlDbType.Text,
            };
        }

        return value;
    }

    private static class PaginationProperties
    {
        public const string Page = "Page";
        public const string PageSize = "PageSize";
        public const string Offset = "Offset";
    }
}
