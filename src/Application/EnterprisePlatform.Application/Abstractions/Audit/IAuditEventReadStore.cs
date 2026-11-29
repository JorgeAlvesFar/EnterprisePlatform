using EnterprisePlatform.Application.Models.Audit;

namespace EnterprisePlatform.Application.Abstractions.Audit;

public interface IAuditEventReadStore
{
    Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
