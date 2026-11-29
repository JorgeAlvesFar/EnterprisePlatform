using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IOrganizationService
{
    Organization? GetById(long id);
}
