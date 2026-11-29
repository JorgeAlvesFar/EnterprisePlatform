using Microsoft.Extensions.DependencyInjection;

namespace EnterprisePlatform.Application.DependencyInjection;

/// <summary>
/// Registro de serviços da Application (regras / handlers).
/// Implementações de persistência ficam na Infrastructure.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Handlers e casos de uso serão registrados aqui (ou via SourceGenerator).
        return services;
    }
}
