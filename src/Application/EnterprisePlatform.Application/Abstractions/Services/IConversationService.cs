using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IConversationService
{
    Conversation? GetById(long id);
}
