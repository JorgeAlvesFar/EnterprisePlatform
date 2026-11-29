using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence;

/// <summary>
/// Obtém a connection string exclusivamente de variável de ambiente.
/// Nunca lê ConnectionStrings de appsettings / arquivos commitados.
/// </summary>
public sealed class EnvConnectionStringProvider : IConnectionStringProvider
{
    public const string EnvironmentVariableName = "ENTERPRISEPLATFORM_CONNECTION_STRING";

    private readonly string _connectionString;

    public EnvConnectionStringProvider()
    {
        var value = Environment.GetEnvironmentVariable(EnvironmentVariableName);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Connection string ausente. Defina a variável de ambiente '{EnvironmentVariableName}' " +
                "no formato Npgsql com Pooling=true. Não use appsettings para segredos.");
        }

        if (!HasPoolingEnabled(value))
        {
            throw new InvalidOperationException(
                $"A connection string em '{EnvironmentVariableName}' deve incluir Pooling=true (formato Npgsql).");
        }

        _connectionString = value;
    }

    public string GetConnectionString(string key) => _connectionString;

    private static bool HasPoolingEnabled(string connectionString)
    {
        foreach (var part in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var eq = part.IndexOf('=');
            if (eq <= 0)
                continue;

            var name = part[..eq].Trim();
            var val = part[(eq + 1)..].Trim();

            if (name.Equals("Pooling", StringComparison.OrdinalIgnoreCase))
                return val.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
}
