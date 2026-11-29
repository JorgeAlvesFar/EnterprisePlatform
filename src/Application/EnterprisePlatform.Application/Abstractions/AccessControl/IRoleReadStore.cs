using EnterprisePlatform.Application.Models.AccessControl;

namespace EnterprisePlatform.Application.Abstractions.AccessControl;

public interface IRoleReadStore
{
    Task<RoleSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
