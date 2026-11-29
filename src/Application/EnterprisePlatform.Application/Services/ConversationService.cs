using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class ConversationService : IConversationService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly ILogger<ConversationService> _logger;

    public ConversationService(IConversationRepository repository, ILogger<ConversationService> logger)
    {
        _conversationRepository = repository;
        _logger = logger;
    }

    public Conversation? GetById(long id)
    {
        _logger.LogDebug("[Conversation.GetById] id={Id}", id);
        return _conversationRepository.GetById(id);
    }
}
