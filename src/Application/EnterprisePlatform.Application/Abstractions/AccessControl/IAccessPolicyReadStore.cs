using EnterprisePlatform.Application.Models.AccessControl;

namespace EnterprisePlatform.Application.Abstractions.AccessControl;

public interface IAccessPolicyReadStore
{
    Task<AccessPolicySummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
