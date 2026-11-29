using EnterprisePlatform.Application.Abstractions.Cryptography;
using EnterprisePlatform.Application.Models.Cryptography;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Cryptography;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class KeyMaterialReadStore : IKeyMaterialReadStore
{
    private readonly IRepositoryQuery _query;

    public KeyMaterialReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<KeyMaterialSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<KeyMaterialSummary?>(null);
    }
}
