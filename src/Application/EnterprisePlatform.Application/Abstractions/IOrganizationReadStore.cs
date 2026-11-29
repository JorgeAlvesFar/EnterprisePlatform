using EnterprisePlatform.Application.Models;

namespace EnterprisePlatform.Application.Abstractions;

/// <summary>
/// Porta de leitura de organizações. Application nunca referencia o ORM.
/// </summary>
public interface IOrganizationReadStore
{
    Task<OrganizationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
