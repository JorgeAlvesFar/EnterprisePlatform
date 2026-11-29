using EnterprisePlatform.Application.Abstractions.Organization;
using EnterprisePlatform.Application.Models.Organization;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Organization;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class DepartmentReadStore : IDepartmentReadStore
{
    private readonly IRepositoryQuery _query;

    public DepartmentReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<DepartmentSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<DepartmentSummary?>(null);
    }
}
