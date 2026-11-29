using EnterprisePlatform.Application.Abstractions.Media;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/media-assets")]
public sealed class MediaAssetsController : ControllerBase
{
    private readonly IMediaAssetReadStore _media;

    public MediaAssetsController(IMediaAssetReadStore store)
    {
        _media = store;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _media.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        return Ok(item);
    }
}
