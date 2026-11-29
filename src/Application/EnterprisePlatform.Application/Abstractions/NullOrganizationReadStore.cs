using EnterprisePlatform.Application.Models;

namespace EnterprisePlatform.Application.Abstractions;

/// <summary>
/// Stub para ambientes sem connection string (ex.: shell local sem banco).
/// </summary>
public sealed class NullOrganizationReadStore : IOrganizationReadStore
{
    public Task<OrganizationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult<OrganizationSummary?>(null);
}
