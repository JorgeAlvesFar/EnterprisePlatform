using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;
    private readonly ILogger<RoleService> _logger;

    public RoleService(IRoleRepository repository, ILogger<RoleService> logger)
    {
        _roleRepository = repository;
        _logger = logger;
    }

    public Role? GetById(long id)
    {
        _logger.LogDebug("[Role.GetById] id={Id}", id);
        return _roleRepository.GetById(id);
    }
}
