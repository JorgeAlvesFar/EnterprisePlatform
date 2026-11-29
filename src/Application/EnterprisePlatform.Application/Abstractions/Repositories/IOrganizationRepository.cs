using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IOrganizationRepository
{
    Organization? GetById(long id);
}
