using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Domain.Entities;
using EnterprisePlatform.Infrastructure.Configuration;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Repositories;

/// <summary>Integração com o DB (SQL). Sem Commit/Rollback — UoW na API.</summary>
public class MessageRepository : IMessageRepository
{
    private readonly IRepositoryQuery _repositoryQuery;
    private readonly string _connection = ConnectionConfigNames.Default;

    public MessageRepository(IRepositoryQuery repositoryQuery)
    {
        _repositoryQuery = repositoryQuery;
    }

    public Message? GetById(long id)
    {
        // Placeholder até o schema de fundação existir.
        _ = (_repositoryQuery, _connection, id);
        return null;
    }
}
