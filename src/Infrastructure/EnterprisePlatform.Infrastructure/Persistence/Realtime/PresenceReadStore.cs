using EnterprisePlatform.Application.Abstractions.Realtime;
using EnterprisePlatform.Application.Models.Realtime;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Realtime;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class PresenceReadStore : IPresenceReadStore
{
    private readonly IRepositoryQuery _query;

    public PresenceReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<PresenceSummary?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        _ = (_query, userId, cancellationToken);
        return Task.FromResult<PresenceSummary?>(null);
    }
}
