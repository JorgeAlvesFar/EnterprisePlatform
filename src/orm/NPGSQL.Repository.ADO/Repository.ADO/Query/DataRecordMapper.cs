using System.Data;
using Repository.ADO.Interfaces;

namespace Repository.ADO.Query;

internal static class DataRecordMapper
{
    public static Dictionary<string, object?> ToDictionary(IDataRecord record)
    {
        var data = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < record.FieldCount; i++)
        {
            var value = record.IsDBNull(i) ? null : record.GetValue(i);
            data[record.GetName(i)] = value;
        }

        return data;
    }

    public static T? MapSingle<T>(IEntityMapper mapper, IDataRecord record)
        where T : class, new()
    {
        var data = ToDictionary(record);
        return mapper.MapFromData<T>(data);
    }

    public static List<T> MapList<T>(IEntityMapper mapper, IEnumerable<IDataRecord> records)
        where T : class, new()
    {
        var list = new List<T>();
        foreach (var record in records)
            list.Add(mapper.MapFromData<T>(ToDictionary(record)));
        return list;
    }
}
