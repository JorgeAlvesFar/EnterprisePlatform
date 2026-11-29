using EnterprisePlatform.Application.Models.Media;

namespace EnterprisePlatform.Application.Abstractions.Media;

public interface IMediaAssetReadStore
{
    Task<MediaAssetSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
