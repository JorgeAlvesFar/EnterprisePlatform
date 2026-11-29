using EnterprisePlatform.Application.Models.Organization;

namespace EnterprisePlatform.Application.Abstractions.Organization;

public interface IDepartmentReadStore
{
    Task<DepartmentSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
