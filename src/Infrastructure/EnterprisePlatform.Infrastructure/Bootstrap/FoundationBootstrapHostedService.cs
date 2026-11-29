using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Infrastructure.Bootstrap;

/// <summary>Garante schema mínimo e usuário inicial de validação.</summary>
public sealed class FoundationBootstrapHostedService : IHostedService
{
    public const string SeedEmail = "admin@enterprise.local";
    public const string SeedPassword = "ChangeMe!123";
    public const string SeedDisplayName = "Admin Inicial";
    public const string SeedJobTitle = "Administração";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<FoundationBootstrapHostedService> _logger;

    public FoundationBootstrapHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<FoundationBootstrapHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        try
        {
            users.EnsureFoundationSchema();
            var hash = hasher.HashPassword(new User { Email = SeedEmail }, SeedPassword);
            users.EnsureSeedUser(SeedEmail, SeedDisplayName, SeedJobTitle, hash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[FoundationBootstrap] falha ao preparar schema/usuário inicial.");
            throw;
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
