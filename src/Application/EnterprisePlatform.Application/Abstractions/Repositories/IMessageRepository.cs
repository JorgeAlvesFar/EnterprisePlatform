using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IMessageRepository
{
    Message? GetById(long id);
}
