using EnterprisePlatform.Api.Contracts.Response;
using EnterprisePlatform.Api.Validators;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/roles")]
public class RolesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRoleService _roleService;
    private readonly IRoleValidator _validator;

    public RolesController(IUnitOfWork unitOfWork, IRoleService service, IRoleValidator validator)
    {
        _unitOfWork = unitOfWork;
        _roleService = service;
        _validator = validator;
    }

    [HttpGet("{id:long}")]
    public IActionResult GetById(long id)
    {
        var errors = _validator.ValidateGetById(id);
        if (errors.Count > 0)
            return BadRequest(ApiResponse<object?>.Fail("Erros de validação.", errors));

        // Leitura: sem BeginTransaction (padrão Hub).
        _ = _unitOfWork;
        var item = _roleService.GetById(id);
        if (item is null)
            return NotFound(ApiResponse<object?>.Fail("Role não encontrado."));

        return Ok(ApiResponse<Role>.Ok(item));
    }
}
