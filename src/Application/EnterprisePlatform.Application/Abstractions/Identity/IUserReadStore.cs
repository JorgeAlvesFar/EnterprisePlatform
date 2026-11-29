using EnterprisePlatform.Application.Models.Identity;

namespace EnterprisePlatform.Application.Abstractions.Identity;

public interface IUserReadStore
{
    Task<UserSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
