using EnterprisePlatform.Application.Abstractions.Audit;
using EnterprisePlatform.Application.Models.Audit;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Audit;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class AuditEventReadStore : IAuditEventReadStore
{
    private readonly IRepositoryQuery _query;

    public AuditEventReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<AuditEventSummary?>(null);
    }
}
