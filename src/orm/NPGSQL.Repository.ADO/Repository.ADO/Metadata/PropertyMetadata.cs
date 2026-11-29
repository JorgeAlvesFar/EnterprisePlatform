using NpgsqlTypes;
using Repository.ADO.Attributes;
using System.Reflection;

namespace Repository.ADO.Metadata
{
    internal class PropertyMetadata
    {
        public PropertyInfo Property { get; init; } = null!;
        public ColumnAttribute? Column { get; init; }
        public string ColumnName { get; init; } = null!;
        public bool IsRelation { get; init; }
        public string RelationColumnName { get; init; } = null!;
        public PropertyInfo? RelationIdProperty { get; init; }
        public NpgsqlDbType? DbType { get; init; }
        public bool IsUpdatable => Column?.IsUpdatable ?? true;
    }
}
