using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IUserRepository
{
    User? GetById(long id);
}
