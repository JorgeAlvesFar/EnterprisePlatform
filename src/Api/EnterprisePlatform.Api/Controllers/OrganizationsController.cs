using EnterprisePlatform.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrganizationsController : ControllerBase
{
    private readonly IOrganizationReadStore _organizations;

    public OrganizationsController(IOrganizationReadStore organizations)
    {
        _organizations = organizations;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var organization = await _organizations.GetByIdAsync(id, cancellationToken);
        if (organization is null)
            return NotFound();

        return Ok(organization);
    }
}
