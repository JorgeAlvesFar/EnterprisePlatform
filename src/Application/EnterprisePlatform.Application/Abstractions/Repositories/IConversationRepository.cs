using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IConversationRepository
{
    Conversation? GetById(long id);
}
