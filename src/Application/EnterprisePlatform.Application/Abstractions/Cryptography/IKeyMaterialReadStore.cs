using EnterprisePlatform.Application.Models.Cryptography;

namespace EnterprisePlatform.Application.Abstractions.Cryptography;

public interface IKeyMaterialReadStore
{
    Task<KeyMaterialSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
