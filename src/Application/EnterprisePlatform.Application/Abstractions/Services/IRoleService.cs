using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IRoleService
{
    Role? GetById(long id);
}
