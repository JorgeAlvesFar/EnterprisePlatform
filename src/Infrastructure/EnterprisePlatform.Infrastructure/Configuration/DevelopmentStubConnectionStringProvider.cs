using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Configuration;

/// <summary>Stub local — nunca usar em Production. Não contém credenciais reais.</summary>
public sealed class DevelopmentStubConnectionStringProvider : IConnectionStringProvider
{
    public string GetConnectionString(string key)
        => "Host=127.0.0.1;Database=enterpriseplatform;Username=dev;Password=dev;Pooling=true";
}
