using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Configuration;

/// <summary>
/// Connection string somente via ENTERPRISEPLATFORM_CONNECTION_STRING (Npgsql, Pooling=true).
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
                $"Defina '{EnvironmentVariableName}' (Npgsql, Pooling=true). Sem secrets em appsettings.");
        }

        if (!HasPoolingEnabled(value))
        {
            throw new InvalidOperationException(
                $"'{EnvironmentVariableName}' deve incluir Pooling=true.");
        }

        _connectionString = value;
    }

    public string GetConnectionString(string key) => _connectionString;

    private static bool HasPoolingEnabled(string cs)
    {
        foreach (var part in cs.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var eq = part.IndexOf('=');
            if (eq <= 0) continue;
            if (part[..eq].Trim().Equals("Pooling", StringComparison.OrdinalIgnoreCase)
                && part[(eq + 1)..].Trim().Equals("true", StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
