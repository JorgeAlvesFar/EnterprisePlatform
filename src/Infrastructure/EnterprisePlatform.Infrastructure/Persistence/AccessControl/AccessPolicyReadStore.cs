using EnterprisePlatform.Application.Abstractions.AccessControl;
using EnterprisePlatform.Application.Models.AccessControl;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.AccessControl;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class AccessPolicyReadStore : IAccessPolicyReadStore
{
    private readonly IRepositoryQuery _query;

    public AccessPolicyReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<AccessPolicySummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<AccessPolicySummary?>(null);
    }
}
