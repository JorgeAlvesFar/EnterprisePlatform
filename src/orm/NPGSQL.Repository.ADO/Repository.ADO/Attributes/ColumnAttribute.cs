using NpgsqlTypes;

namespace Repository.ADO.Attributes;

/// <summary>
/// Mapeamento entre propriedade e coluna do banco.
/// <see cref="DbType"/> usa valores de <see cref="NpgsqlDbType"/> (ex.: Jsonb para colunas jsonb).
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ColumnAttribute : Attribute
{
    public ColumnAttribute()
    {
    }

    public ColumnAttribute(string name)
    {
        Name = name;
    }

    public string? Name { get; set; }
    public bool IsUpdatable { get; set; } = true;
    public NpgsqlDbType DbType { get; init; } = NpgsqlDbType.Unknown;
}
