using EnterprisePlatform.Application.Models.Organization;

namespace EnterprisePlatform.Application.Abstractions.Organization;

public interface IOrganizationReadStore
{
    Task<OrganizationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
