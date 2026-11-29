using EnterprisePlatform.Domain.Entities;

namespace EnterprisePlatform.Application.Abstractions.Services;

public interface IAuditEventService
{
    AuditEvent? GetById(long id);
}
