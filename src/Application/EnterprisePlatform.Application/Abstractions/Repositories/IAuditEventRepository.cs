using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Repositories;

public interface IAuditEventRepository
{
    AuditEvent? GetById(long id);
}
