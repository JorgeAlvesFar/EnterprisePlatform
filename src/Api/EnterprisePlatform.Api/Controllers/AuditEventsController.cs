using EnterprisePlatform.Application.Abstractions.Audit;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/audit-events")]
public sealed class AuditEventsController : ControllerBase
{
    private readonly IAuditEventReadStore _audit;

    public AuditEventsController(IAuditEventReadStore store)
    {
        _audit = store;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _audit.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        return Ok(item);
    }
}
