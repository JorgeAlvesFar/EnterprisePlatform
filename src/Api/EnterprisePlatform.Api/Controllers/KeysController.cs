using EnterprisePlatform.Application.Abstractions.Cryptography;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/keys")]
public sealed class KeysController : ControllerBase
{
    private readonly IKeyMaterialReadStore _keys;

    public KeysController(IKeyMaterialReadStore store)
    {
        _keys = store;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _keys.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        return Ok(item);
    }
}
