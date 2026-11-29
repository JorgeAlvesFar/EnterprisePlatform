using EnterprisePlatform.Application.Abstractions.Realtime;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/presence")]
public sealed class PresenceController : ControllerBase
{
    private readonly IPresenceReadStore _presence;

    public PresenceController(IPresenceReadStore store)
    {
        _presence = store;
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetById(Guid userId, CancellationToken cancellationToken)
    {
        var item = await _presence.GetByUserIdAsync(userId, cancellationToken);
        if (item is null)
            return NotFound();

        return Ok(item);
    }
}
