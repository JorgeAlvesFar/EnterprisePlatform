using Repository.ADO.Interfaces;

namespace Repository.ADO.DataAccess;

public static class EntityMapperExtensions
{
    public static IDictionary<string, object?> BuildUpdateParameters<TEntity>(
        this IEntityMapper mapper,
        TEntity entity)
        where TEntity : class =>
        mapper.BuildParameters(entity, omitNullValues: true);
}
