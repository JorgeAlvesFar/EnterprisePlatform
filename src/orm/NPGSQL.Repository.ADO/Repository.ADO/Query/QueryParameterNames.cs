namespace Repository.ADO.Query;

internal static class QueryParameterNames
{
    public static string Normalize(string name) =>
        string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("Nome do parâmetro não pode ser nulo ou vazio.", nameof(name))
            : name.StartsWith('@') ? name : "@" + name;
}
