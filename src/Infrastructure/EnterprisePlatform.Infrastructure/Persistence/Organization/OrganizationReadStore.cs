using EnterprisePlatform.Application.Abstractions.Organization;
using EnterprisePlatform.Application.Models.Organization;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Organization;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class OrganizationReadStore : IOrganizationReadStore
{
    private readonly IRepositoryQuery _query;

    public OrganizationReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<OrganizationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<OrganizationSummary?>(null);
    }
}
