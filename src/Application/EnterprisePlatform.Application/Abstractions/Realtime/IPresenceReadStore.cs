using EnterprisePlatform.Application.Models.Realtime;

namespace EnterprisePlatform.Application.Abstractions.Realtime;

public interface IPresenceReadStore
{
    Task<PresenceSummary?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
