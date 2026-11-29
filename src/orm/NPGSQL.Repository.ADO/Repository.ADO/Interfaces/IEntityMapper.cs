namespace Repository.ADO.Interfaces
{
    public interface IEntityMapper
    {
        TModel MapFromData<TModel>(IDictionary<string, object?> data)
            where TModel : class, new();

        IDictionary<string, object?> BuildParameters<TModel>(TModel model, bool omitNullValues = false)
            where TModel : class;
    }
}


