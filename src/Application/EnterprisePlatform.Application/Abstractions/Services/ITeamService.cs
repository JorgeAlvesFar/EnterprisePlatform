using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface ITeamService
{
    Team? GetById(long id);
}
