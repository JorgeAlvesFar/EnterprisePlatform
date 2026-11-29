using EnterprisePlatform.Application.Abstractions.Identity;
using EnterprisePlatform.Application.Models.Identity;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Identity;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class UserReadStore : IUserReadStore
{
    private readonly IRepositoryQuery _query;

    public UserReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<UserSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<UserSummary?>(null);
    }
}
