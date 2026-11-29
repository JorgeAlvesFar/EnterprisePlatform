using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class AuditEventService : IAuditEventService
{
    private readonly IAuditEventRepository _auditEventRepository;
    private readonly ILogger<AuditEventService> _logger;

    public AuditEventService(IAuditEventRepository repository, ILogger<AuditEventService> logger)
    {
        _auditEventRepository = repository;
        _logger = logger;
    }

    public AuditEvent? GetById(long id)
    {
        _logger.LogDebug("[AuditEvent.GetById] id={Id}", id);
        return _auditEventRepository.GetById(id);
    }
}
