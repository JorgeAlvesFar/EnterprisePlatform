using EnterprisePlatform.Application.Abstractions.AccessControl;
using Microsoft.AspNetCore.Mvc;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/access-policies")]
public sealed class AccessPoliciesController : ControllerBase
{
    private readonly IAccessPolicyReadStore _policies;

    public AccessPoliciesController(IAccessPolicyReadStore store)
    {
        _policies = store;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _policies.GetByIdAsync(id, cancellationToken);
        if (item is null)
            return NotFound();

        return Ok(item);
    }
}
