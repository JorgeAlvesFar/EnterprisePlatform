using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface ITeamRepository
{
    Team? GetById(long id);
}
