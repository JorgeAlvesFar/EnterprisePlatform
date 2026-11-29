using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IMessageService
{
    Message? GetById(long id);
}
