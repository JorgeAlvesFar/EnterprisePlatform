using EnterprisePlatform.Api.Contracts.Response;
using EnterprisePlatform.Api.Validators;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/teams")]
public class TeamsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITeamService _teamService;
    private readonly ITeamValidator _validator;

    public TeamsController(IUnitOfWork unitOfWork, ITeamService service, ITeamValidator validator)
    {
        _unitOfWork = unitOfWork;
        _teamService = service;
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
        var item = _teamService.GetById(id);
        if (item is null)
            return NotFound(ApiResponse<object?>.Fail("Team não encontrado."));

        return Ok(ApiResponse<Team>.Ok(item));
    }
}
