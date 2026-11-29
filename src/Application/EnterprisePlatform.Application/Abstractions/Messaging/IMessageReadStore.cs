using EnterprisePlatform.Application.Models.Messaging;

namespace EnterprisePlatform.Application.Abstractions.Messaging;

public interface IMessageReadStore
{
    Task<MessageSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
