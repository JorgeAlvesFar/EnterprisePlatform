using EnterprisePlatform.Application.Models.Organization;

namespace EnterprisePlatform.Application.Abstractions.Organization;

public interface ITeamReadStore
{
    Task<TeamSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
