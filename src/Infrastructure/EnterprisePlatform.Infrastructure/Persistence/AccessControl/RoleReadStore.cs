using EnterprisePlatform.Application.Abstractions.AccessControl;
using EnterprisePlatform.Application.Models.AccessControl;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.AccessControl;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class RoleReadStore : IRoleReadStore
{
    private readonly IRepositoryQuery _query;

    public RoleReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<RoleSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<RoleSummary?>(null);
    }
}
