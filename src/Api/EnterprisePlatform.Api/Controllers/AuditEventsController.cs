using EnterprisePlatform.Api.Contracts.Response;
using EnterprisePlatform.Api.Validators;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Api.Controllers;

[ApiController]
[Route("api/audit-events")]
public class AuditEventsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditEventService _auditEventService;
    private readonly IAuditEventValidator _validator;

    public AuditEventsController(IUnitOfWork unitOfWork, IAuditEventService service, IAuditEventValidator validator)
    {
        _unitOfWork = unitOfWork;
        _auditEventService = service;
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
        var item = _auditEventService.GetById(id);
        if (item is null)
            return NotFound(ApiResponse<object?>.Fail("AuditEvent não encontrado."));

        return Ok(ApiResponse<AuditEvent>.Ok(item));
    }
}
