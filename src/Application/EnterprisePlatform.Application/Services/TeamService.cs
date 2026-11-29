using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _teamRepository;
    private readonly ILogger<TeamService> _logger;

    public TeamService(ITeamRepository repository, ILogger<TeamService> logger)
    {
        _teamRepository = repository;
        _logger = logger;
    }

    public Team? GetById(long id)
    {
        _logger.LogDebug("[Team.GetById] id={Id}", id);
        return _teamRepository.GetById(id);
    }
}
