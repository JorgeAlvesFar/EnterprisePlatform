using EnterprisePlatform.Application.Models.Messaging;

namespace EnterprisePlatform.Application.Abstractions.Messaging;

public interface IConversationReadStore
{
    Task<ConversationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
