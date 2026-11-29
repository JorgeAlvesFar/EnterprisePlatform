using EnterprisePlatform.Application.Abstractions;
using EnterprisePlatform.Application.Models;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Persistence;

/// <summary>
/// Adaptador Infrastructure → ORM. SQL explícito; Application só vê a porta.
/// </summary>
public sealed class OrganizationReadStore : IOrganizationReadStore
{
    // Mantido para composição futura com IRepositoryQuery; sem queries reais nesta fundação.
    private readonly IRepositoryQuery _query;

    public OrganizationReadStore(IRepositoryQuery query)
    {
        _query = query;
    }

    public Task<OrganizationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Placeholder: sem schema ainda. Retorna null até a fase de fundação persistir dados.
        _ = (_query, id, cancellationToken);
        return Task.FromResult<OrganizationSummary?>(null);
    }
}
