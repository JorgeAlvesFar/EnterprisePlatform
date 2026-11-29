using NpgsqlTypes;
using Repository.ADO.Attributes;
using System.Collections.Concurrent;
using System.Reflection;

namespace Repository.ADO.Metadata
{
    internal static class EntityMetadataCache
    {
        private static readonly ConcurrentDictionary<Type, PropertyMetadata[]> _cache = new();

        public static PropertyMetadata[] GetMetadata(Type type)
        {
            return _cache.GetOrAdd(type, BuildMetadata);
        }

        private static PropertyMetadata[] BuildMetadata(Type modelType)
        {
            var properties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var list = new List<PropertyMetadata>(properties.Length);

            foreach (var property in properties)
            {
                var column = property.GetCustomAttribute<ColumnAttribute>();
                var isRelation = TryGetEntityIdProperty(property.PropertyType, out var relationIdProperty);

                list.Add(new PropertyMetadata
                {
                    Property = property,
                    Column = column,
                    ColumnName = GetColumnName(modelType, property, column, isRelation),
                    IsRelation = isRelation,
                    RelationColumnName = GetRelationColumnName(property, column, isRelation),
                    RelationIdProperty = isRelation ? relationIdProperty : null,
                    DbType = column?.DbType
                });
            }

            return list.ToArray();
        }

        private static bool TryGetEntityIdProperty(Type type, out PropertyInfo? idProperty)
        {
            idProperty = null;
            if (!type.IsClass || type == typeof(string))
                return false;

            idProperty = type.GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
            if (idProperty is null || !idProperty.CanRead)
                return false;

            var propertyType = Nullable.GetUnderlyingType(idProperty.PropertyType) ?? idProperty.PropertyType;
            return propertyType == typeof(long) || propertyType == typeof(int);
        }

        private static string GetRelationColumnName(PropertyInfo property, ColumnAttribute? column, bool isRelation)
        {
            if (!isRelation)
                return string.Empty;

            if (!string.IsNullOrWhiteSpace(column?.Name))
                return column.Name;

            return property.Name + "Id";
        }

        private static string GetColumnName(Type modelType, PropertyInfo property, ColumnAttribute? column, bool isRelation)
        {
            if (isRelation)
                return GetRelationColumnName(property, column, isRelation);

            var mappedName = string.IsNullOrWhiteSpace(column?.Name) ? property.Name : column.Name;

            if (!string.Equals(property.Name, "Id", StringComparison.OrdinalIgnoreCase))
                return mappedName;

            if (!string.Equals(mappedName, property.Name, StringComparison.OrdinalIgnoreCase))
                return mappedName;

            return modelType.Name + "Id";
        }
    }
}
