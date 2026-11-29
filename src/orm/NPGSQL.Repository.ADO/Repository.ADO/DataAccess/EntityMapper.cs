using NpgsqlTypes;
using Repository.ADO.Interfaces;
using Repository.ADO.Metadata;
using System.Reflection;

namespace Repository.ADO.DataAccess
{
    public class EntityMapper : IEntityMapper
    {
        public TModel MapFromData<TModel>(IDictionary<string, object?> data)
            where TModel : class, new()
        {
            var model = new TModel();
            MapDataIntoModel(model, data);
            return model;
        }

        public IDictionary<string, object?> BuildParameters<TModel>(TModel model, bool omitNullValues = false)
            where TModel : class
        {
            return BuildParametersFromModel(model, omitNullValues);
        }

        private static void MapDataIntoModel<TModel>(TModel model, IDictionary<string, object?> data)
           where TModel : class
        {
            var metadata = EntityMetadataCache.GetMetadata(typeof(TModel));

            foreach (var meta in metadata)
            {
                if (!meta.Property.CanWrite)
                    continue;

                if (meta.IsRelation)
                {
                    if (!TryGetValueIgnoreCase(data, meta.RelationColumnName, out var rawRelationId))
                    {
                        continue;
                    }

                    var relationId = ToNullableInt64(rawRelationId);

                    if (!relationId.HasValue || relationId.Value <= 0)
                    {
                        meta.Property.SetValue(model, null);

                        continue;
                    }

                    var reference = Activator.CreateInstance(meta.Property.PropertyType);

                    if (reference is not null && meta.RelationIdProperty is not null && TrySetEntityIdDirect(reference, meta.RelationIdProperty, relationId.Value))
                    {
                        meta.Property.SetValue(model, reference);
                    }

                    continue;
                }

                if (!TryGetValueIgnoreCase(data, meta.ColumnName, out var rawValue))
                {
                    continue;
                }

                var isJsonType = meta.DbType is NpgsqlDbType.Jsonb or NpgsqlDbType.Json;

                var converted = isJsonType && rawValue is string json ? System.Text.Json.JsonSerializer
                            .Deserialize(json, meta.Property.PropertyType)
                            : ConvertValue(rawValue, meta.Property.PropertyType);

                meta.Property.SetValue(model, converted);
            }
        }

        private static IDictionary<string, object?> BuildParametersFromModel<TModel>(TModel model, bool omitNullValues) where TModel : class
        {
            var parameters = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            var metadata = EntityMetadataCache.GetMetadata(model!.GetType());

            foreach (var meta in metadata)
            {
                if (!meta.Property.CanRead)
                    continue;

                if (!meta.IsUpdatable)
                    continue;

                var value = meta.Property.GetValue(model);

                if (omitNullValues && value is null)
                    continue;

                if (value is not null && TryGetEntityIdDirect(value, meta.RelationIdProperty, out var entityId))
                {
                    parameters[meta.RelationColumnName] = entityId;
                    continue;
                }

                if (value is not null && !IsSimpleType(value.GetType()))
                {
                    if (meta.DbType is NpgsqlDbType.Jsonb or NpgsqlDbType.Json)
                    {
                        value = System.Text.Json.JsonSerializer.Serialize(value);
                    }
                    else if (value is System.Collections.IEnumerable && value is not string)
                    {
                        // Permite arrays e listas nativas do PG (ex: int[], List<string>)
                    }
                    else
                    {
                        continue;
                    }
                }

                var columnName = meta.ColumnName;

                if (meta.DbType.HasValue)
                {
                    parameters[columnName] = new DbParameterInfo
                    {
                        Name = columnName,
                        Value = value,
                        DataType = meta.DbType == NpgsqlDbType.Unknown ? null : meta.DbType,
                    };
                }
                else
                {
                    parameters[columnName] = value;
                }
            }

            return parameters;
        }

        private static bool TryGetValueIgnoreCase(IDictionary<string, object?> data, string key, out object? value)
        {
            if (data.TryGetValue(key, out value))
            {
                return true;
            }

            if (data is Dictionary<string, object?> dict && dict.Comparer == StringComparer.OrdinalIgnoreCase)
            {
                value = null;
                return false;
            }

            foreach (var kvp in data)
            {
                if (string.Equals(kvp.Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    value = kvp.Value;
                    return true;
                }
            }

            value = null;

            return false;
        }

        private static long? ToNullableInt64(object? rawValue)
        {
            if (rawValue is null || rawValue is DBNull)
                return null;

            if (rawValue is long value)
                return value;

            return Convert.ToInt64(rawValue);
        }

        private static object? ConvertValue(object? value, Type targetType)
        {
            if (value is null || value is DBNull)
                return null;

            var nonNullableType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (nonNullableType.IsAssignableFrom(value.GetType()))
                return value;

            if (nonNullableType.IsEnum)
            {
                if (value is string strValue)
                    return Enum.Parse(nonNullableType, strValue, true);
                return Enum.ToObject(nonNullableType, value);
            }

            if (nonNullableType == typeof(Guid))
            {
                if (value is string strGuid)
                    return Guid.Parse(strGuid);
                if (value is byte[] bytes)
                    return new Guid(bytes);
            }

            // Converte arrays do PostgreSQL para listas genéricas C# (ex: List<T>, IList<T>)
            if (nonNullableType.IsGenericType && (
                nonNullableType.GetGenericTypeDefinition() == typeof(List<>) ||
                nonNullableType.GetGenericTypeDefinition() == typeof(IList<>) ||
                nonNullableType.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                nonNullableType.GetGenericTypeDefinition() == typeof(IEnumerable<>)))
            {
                var elementType = nonNullableType.GetGenericArguments()[0];
                if (value is System.Array array)
                {
                    var listType = typeof(List<>).MakeGenericType(elementType);
                    var list = Activator.CreateInstance(listType);
                    var addMethod = listType.GetMethod("Add");
                    if (addMethod != null)
                    {
                        foreach (var item in array)
                        {
                            addMethod.Invoke(list, new[] { ConvertValue(item, elementType) });
                        }
                        return list;
                    }
                }
            }

            return Convert.ChangeType(value, nonNullableType);
        }

        private static bool TrySetEntityIdDirect(object entity, PropertyInfo idProperty, long id)
        {
            if (!idProperty.CanWrite)
                return false;

            var propertyType = Nullable.GetUnderlyingType(idProperty.PropertyType) ?? idProperty.PropertyType;
            idProperty.SetValue(entity, propertyType == typeof(int) ? Convert.ToInt32(id) : id);
            return true;
        }

        private static bool TryGetEntityIdDirect(object entity, PropertyInfo? idProperty, out long id)
        {
            id = 0;
            if (idProperty is null)
                return false;

            var raw = idProperty.GetValue(entity);
            if (raw is null)
                return false;

            if (raw is long longId)
            {
                id = longId;
                return true;
            }

            if (raw is int intId)
            {
                id = intId;
                return true;
            }

            return long.TryParse(raw.ToString(), out id);
        }

        private static bool IsSimpleType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;

            return type.IsPrimitive
                || type.IsEnum
                || type == typeof(string)
                || type == typeof(decimal)
                || type == typeof(DateTime)
                || type == typeof(DateTimeOffset)
                || type == typeof(TimeSpan)
                || type == typeof(Guid);
        }
    }
}
