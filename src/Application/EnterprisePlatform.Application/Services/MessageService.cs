using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly ILogger<MessageService> _logger;

    public MessageService(IMessageRepository repository, ILogger<MessageService> logger)
    {
        _messageRepository = repository;
        _logger = logger;
    }

    public Message? GetById(long id)
    {
        _logger.LogDebug("[Message.GetById] id={Id}", id);
        return _messageRepository.GetById(id);
    }
}
