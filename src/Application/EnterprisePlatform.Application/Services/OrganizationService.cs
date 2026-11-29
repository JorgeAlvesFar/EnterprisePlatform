using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class OrganizationService : IOrganizationService
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly ILogger<OrganizationService> _logger;

    public OrganizationService(IOrganizationRepository repository, ILogger<OrganizationService> logger)
    {
        _organizationRepository = repository;
        _logger = logger;
    }

    public Organization? GetById(long id)
    {
        _logger.LogDebug("[Organization.GetById] id={Id}", id);
        return _organizationRepository.GetById(id);
    }
}
