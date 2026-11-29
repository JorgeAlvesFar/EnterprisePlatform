using EnterprisePlatform.Api.Contracts.Response;
using EnterprisePlatform.Api.Validators;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrganizationService _organizationService;
    private readonly IOrganizationValidator _validator;

    public OrganizationsController(
        IUnitOfWork unitOfWork,
        IOrganizationService organizationService,
        IOrganizationValidator validator)
    {
        _unitOfWork = unitOfWork;
        _organizationService = organizationService;
        _validator = validator;
    }

    [HttpGet("{id:long}")]
    public IActionResult GetById(long id)
    {
        var errors = _validator.ValidateGetById(id);
        if (errors.Count > 0)
            return BadRequest(ApiResponse<object?>.Fail("Erros de validação.", errors));

        var item = _organizationService.GetById(id);
        if (item is null)
            return NotFound(ApiResponse<object?>.Fail("Organization não encontrado."));

        return Ok(ApiResponse<Organization>.Ok(item));
    }
}
