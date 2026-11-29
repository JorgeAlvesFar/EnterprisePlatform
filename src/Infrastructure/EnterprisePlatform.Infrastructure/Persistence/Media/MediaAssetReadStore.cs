using EnterprisePlatform.Application.Abstractions.Media;
using EnterprisePlatform.Application.Models.Media;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Media;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class MediaAssetReadStore : IMediaAssetReadStore
{
    private readonly IRepositoryQuery _query;

    public MediaAssetReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<MediaAssetSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<MediaAssetSummary?>(null);
    }
}
