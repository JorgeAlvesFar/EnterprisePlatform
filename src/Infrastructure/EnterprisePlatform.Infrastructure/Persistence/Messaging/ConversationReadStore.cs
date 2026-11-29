using EnterprisePlatform.Application.Abstractions.Messaging;
using EnterprisePlatform.Application.Models.Messaging;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence.Messaging;

/// <summary>
/// Adaptador Infrastructure → ORM. Placeholder até o schema de fundação.
/// </summary>
public sealed class ConversationReadStore : IConversationReadStore
{
    private readonly IRepositoryQuery _query;

    public ConversationReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<ConversationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _ = (_query, id, cancellationToken);
        return Task.FromResult<ConversationSummary?>(null);
    }
}
