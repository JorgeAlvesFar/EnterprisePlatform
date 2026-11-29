using EnterprisePlatform.Application.Abstractions.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/messages")]
public sealed class MessagesController : ControllerBase
{
    private readonly IMessageReadStore _messages;

    public MessagesController(IMessageReadStore store)
    {
        _messages = store;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _messages.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        return Ok(item);
    }
}
