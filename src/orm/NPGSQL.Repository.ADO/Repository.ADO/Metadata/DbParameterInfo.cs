using NpgsqlTypes;

namespace Repository.ADO.Metadata
{
    public class DbParameterInfo
    {
        public string Name { get; set; } = string.Empty;
        public object? Value { get; set; }
        public NpgsqlDbType? DataType { get; set; }
    }
}
