using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IRoleRepository
{
    Role? GetById(long id);
}
