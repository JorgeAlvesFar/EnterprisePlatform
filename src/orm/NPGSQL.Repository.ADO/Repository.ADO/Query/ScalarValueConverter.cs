namespace Repository.ADO.Query;

internal static class ScalarValueConverter
{
    public static T? Convert<T>(object? value)
    {
        if (value is null or DBNull)
            return default;

        var targetType = typeof(T);
        var nonNullableType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (nonNullableType.IsInstanceOfType(value))
            return (T)value;

        if (nonNullableType.IsEnum)
        {
            if (value is string enumText)
                return (T)Enum.Parse(nonNullableType, enumText, true);
            return (T)Enum.ToObject(nonNullableType, value);
        }

        if (nonNullableType == typeof(Guid))
        {
            if (value is string guidText)
                return (T)(object)Guid.Parse(guidText);
            if (value is byte[] bytes)
                return (T)(object)new Guid(bytes);
        }

        return (T)System.Convert.ChangeType(value, nonNullableType);
    }
}
